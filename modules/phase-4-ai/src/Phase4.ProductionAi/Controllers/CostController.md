# CostController: reduce cost and latency, cheapest exit first

**Code:**
- [CostController.cs](CostController.cs): route → cache → trimmed context → model (streamed) → store.
- [ModelRouter.cs](../CostLatency/ModelRouter.cs): Canned / Small / Large + "cacheable?" (rules in code).
- [SemanticCache.cs](../CostLatency/SemanticCache.cs): answers by meaning, inside a scope.
- [Embedders.cs](../CostLatency/Embedders.cs): `LocalHashEmbedder` (in code) or `OpenAiEmbedder` (service).
- [Program.cs](../Program.cs): keyed chat clients `"small"` / `"large"`, embedder choice, cache threshold/TTL.

**Endpoints** (headers `X-Tenant-Id`, `X-Groups`):
- `POST /cost/ask?dryRun=true` `{ question }` → `{ answer, tier, model, routeReason, cache, scope, ttftMs, totalMs, inputTokens, outputTokens, costUsd }`. `dryRun` fakes the model call (no key needed).
- `POST /cost/documents-changed` → bumps the knowledge-base version, which invalidates the cache.

**In one line:** traces (day 11) **measure** cost; this controller **reduces** it, skipping the model when possible and making the call cheaper when not.

## Flow

```
question
  │
  1. ROUTE     "hi" / "thanks" ─────────────────────► canned reply      (no model, $0, ~0 ms)
  │
  2. CACHE     similar question already answered
  │            in THIS scope (tenant|groups|kb version)? ─► cached answer (no model, $0, ~ms)
  │
  3. TRIM      only the top 3 permitted docs          (fewer input tokens = cheaper + faster)
  │
  4. MODEL     simple → SMALL model (~4× cheaper)
  │            long / "compare" / "why" / several ? → LARGE model
  │            streamed: time to first token (TTFT) measured separately from the total
  │
  5. STORE     cache the answer, unless it's personal ("my order")
```

## Model routing

A **classifier** takes input and puts it into one of a fixed set of labels, here `Canned / Small / Large`. It must be **cheap and fast**, because it runs on every request.

| Kind | How | Cost |
|---|---|---|
| **Rules in code** (here) | regex, length > 200, "compare/why/explain", more than one `?` | free, microseconds, crude |
| **Small trained model** | labelled examples, or embeddings + nearest label | fast, understands meaning |
| **Small LLM** | "simple or complex? one word" | flexible, ~50–100 ms |

Prove with **evals** that the small model still passes the golden cases before moving traffic to it.

## Semantic cache

A cache of **answers** looked up by **meaning**: "what's your refund policy?" ≈ "how does the refund policy work" (cosine ≥ 0.8). An exact cache misses every rephrasing; many teams run exact first, then semantic.

**We store:** the question's vector + question text + answer, under a **scope**:

```
scope = tenant | groups (sorted) | kb version        e.g. "acme|support|kb3"
  ▼  exact match on scope (other scopes are never searched)
  ▼  cosine similarity ≥ threshold within that bucket → hit
```

Same tenant + same groups = the same docs were visible, so the cached answer is safe. No document check is needed at lookup, because it's built into the key.

**After a doc changes:**
1. `DocumentsChanged()` bumps the version: kb3 → kb4.
2. The scope key changes, so new lookups go to an empty bucket, miss, and fresh answers get stored.
3. Old kb3 entries aren't deleted. Nobody asks for them, and they age out by TTL.
4. This is cheap and instant, but it clears everything, so keep one version per tenant.

**Cache:**
1. General FAQ-style questions: "refund policy?", "shipping times?"
2. Answers that passed the guards and citations.
3. Standalone questions, where the same words mean the same thing for everyone in the scope.

**Don't cache:**
1. Personal questions: "my order", "my account".
2. Refusals, errors, "I don't know", or anything that failed a guard.
3. Follow-ups that depend on the conversation: "what about the second one?"
4. Time-sensitive data: stock, prices, live status.

### Traps

| Trap | What goes wrong | Fix |
|---|---|---|
| **Personal questions** | Bob gets Alice's order status | never cache (`Cacheable = false`) |
| **No permission scope** | HR's "salary bands" served to support | scope: `tenant \| groups` matched exactly first |
| **Stale after doc change** | policy is now 14 days; cache says 30 | kb version in the key + TTL |
| **Threshold too low** | "refund policy?" ≈ "refund **my** order" → a wrong answer | tune per embedder with eval pairs |
| **Threshold too high** | almost no hits; you pay for embeddings for nothing | measure the hit rate |
| **Caching bad answers** | one hallucination served to everyone | cache only guarded answers |
| **Follow-ups** | "the second one" means different things per chat | cache standalone (or rewritten) questions only |
| **Cache poisoning** | a crafted question stores a bad answer for others | tenant scope, guarded answers only, short TTL |
| **Unbounded growth** | memory grows forever | cap + evict (here 1,000 per scope; real: Redis TTL/LRU) |
| **Prompt/model changed** | answer from prompt v1 served under v2 | prompt/model version in the scope |

A semantic "hit" can be the **wrong** answer, unlike a normal cache, so the threshold and what you let in matter as much as the lookup.

### In Redis

**Exact cache:** one string key per normalised question.
```
key:   qa:exact:acme|support|kb4:sha256("what is your refund policy")
value: "Delivered orders can be refunded within 30 days."      TTL 3600
```

**Semantic cache:** one hash per cached question + a vector index (Redis Stack / Redis 8 Query Engine).
```
key:   qa:sem:acme|support|kb4:7f3a9c
  scope     "acme|support|kb4"     ← TAG, exact filter
  question  "what is your refund policy?"
  answer    "Delivered orders can be refunded within 30 days."
  vector    <1536 float32 bytes>   ← VECTOR
  model "gpt-4.1-nano"  promptVersion "v3"                     TTL 3600

FT.CREATE qa_idx ON HASH PREFIX 1 qa:sem:
  SCHEMA scope TAG  vector VECTOR HNSW 6 TYPE FLOAT32 DIM 1536 DISTANCE_METRIC COSINE

FT.SEARCH qa_idx "(@scope:{acme\|support\|kb4})=>[KNN 1 @vector $q AS dist]"
  PARAMS 2 q <vector bytes> RETURN 2 answer dist DIALECT 2
→ dist 0.09 → similarity 0.91 ≥ 0.8 → HIT
```

Flow: exact GET → miss → embed → `FT.SEARCH` in the scope → miss → model → `SET` + `HSET`, both with a TTL.

## Measure first

Before cutting, look at traces to see **where** the money goes, then pick the lever.

| Traces show | Lever |
|---|---|
| 30% of questions are "hi/thanks" | canned replies |
| the same 50 questions all day | semantic cache |
| simple questions hitting the large model | routing |
| input tokens dominate (many sources, long history) | fewer sources, summaries, prompt caching |
| output tokens dominate | cap output |
| agents take 8 steps per task | step budget, better tool descriptions |

**The number to track: cost per resolved task.** All spend (failed runs too) ÷ tasks resolved. A cheaper call that resolves fewer tasks isn't a saving.

## All the levers, cheapest exit first

```
1. user limits / quotas        (gateway: reject before doing any work)
2. "hi / thanks" → canned       (no model)
3. semantic cache               (no model)
4. model routing                (small vs. large: the call we can't skip, made cheaper)
5. fewer sources                (fewer input tokens; also a faster first token)
6. capped output                (MaxOutputTokens + "answer briefly"; output ≈ 4× input price)
7. agents: step budget, only the needed tools, rolling summary
```

Cache comes **before** routing: a hit skips the model, while routing only makes the call cheaper. (In code the router runs first only to decide "canned?" and "cacheable?".)

**Other levers:**

| Lever | Saves | How |
|---|---|---|
| **Prompt caching** (provider) | ~50–90% on repeated input | system prompt + tools at the start, unchanged (`cached` tokens in traces) |
| **Batch API** | ~50% | non-urgent work: nightly summaries, evals, re-embedding |
| **Fewer agent steps** | every step resends the history | step budget, small tool results |
| **Shorter history** | input on long chats | rolling summary (day 10) |
| **Fine-tuned/distilled small model** | large → small | one narrow, high-volume task |
| **Streaming** | not cost: **perceived** latency | first word in ~300 ms instead of 3 s |

**Interview line:**
> "Measure cost per resolved task first, so I know whether the tokens go to input, output, repeats or extra steps. Then, in the order a request hits them: quotas at the gateway, canned replies for greetings, a semantic cache scoped by tenant, groups and knowledge-base version, then routing to the smallest model that passes evals, fewer sources and capped output. For agents, step budgets and fewer tools. Batch anything not urgent, and keep prompts stable for prompt caching."

## Known gaps

- **`_kbVersion` is global,** so a Globex doc change invalidates Acme's cache. Keep one version per tenant.
- **The routing rules are crude:** "why is my order late?" goes to the large model because of "why".
- **The in-memory cache is per instance;** with 3 instances, each has its own cache. Use Redis.
- **The cache stores answers without checking them;** add "only cache guarded/cited answers".
- **The prompt/model version isn't in the scope,** so a prompt change serves old answers until the TTL expires.
- **`dryRun` token counts are estimates** (~4 chars per token).

## Test cases

- "hi" → Canned, cost 0, no cache lookup.
- "what is your refund policy?" twice → MISS (stored), then HIT, with cost 0 the second time.
- The same question from `X-Groups: hr` → MISS (a different scope).
- The same question from tenant globex → MISS.
- `POST /cost/documents-changed`, then ask again → MISS (kb version bumped).
- "what's my order status?" → Small, `skipped (personal)`; asking again is still not a hit.
- "compare refunds and returns, and why?" → Large.
- Real model: `ttftMs` < `totalMs`, and the cost uses that tier's prices.

## Quick check

1. Why can't the semantic cache key be just the question's vector?
2. A document changes. What happens to cached answers, and why is nothing deleted?
3. Why does the cache come before routing in the "cheapest exit" order?
4. Name two things you should never cache.
