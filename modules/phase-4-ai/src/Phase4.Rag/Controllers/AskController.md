# AskController: the query path (question → answer with citations)

**Code:**
- [AskController.cs](AskController.cs): the whole path in one place.
- [HybridSearch.cs](../Query/HybridSearch.cs): keyword + vector, filtered by tenant + groups, merged with RRF.
- [Reranker.cs](../Query/Reranker.cs): a cross-encoder that rescores the candidates.
- [PromptBuilder.cs](../Query/PromptBuilder.cs): numbered sources, best first, token budget.
- [CitationChecker.cs](../Query/CitationChecker.cs): drops made-up `[n]`, maps the rest to links.
- [RagTrace.cs](../Query/RagTrace.cs) + [TraceStore.cs](../Query/TraceStore.cs): what every stage saw.

**Endpoints** (headers `X-Tenant-Id`, `X-User-Groups`; real app: from the JWT):
- `POST /ask` `{ question }` → `{ answer, citations: [{ number, title, heading, url }], traceId }`
- `GET /ask/{traceId}/trace`: every stage of one question (real app: support / admin only).

**In one line:** find the few chunks the user may see that answer the question, put them in the prompt, and let the model answer **only** from them, with checked citations.

## The flow

```
question + tenant + user's groups (from the token)
1. HybridSearch   (WHERE tenant = @t AND allowed_groups && @userGroups)
     keyword (Postgres full-text) → top 20
     vector  (same embedding model as the chunks) → top 20
     RRF merge → top 20
2. Reranker       → top 5; drop scores < 0.3
     none left?   → "I don't know", NO LLM call
3. PromptBuilder  → <source id="1">…</source> … best first, deduped, ≤ ~3,000 tokens
4. LLM            temperature 0: "answer only from the sources, cite [n], else say I don't know"
5. CitationChecker → drop [7] when there were 5 sources; map [1]..[5] to title + link
6. save RagTrace  → { answer, citations, traceId }
```

## Why each step

| Step | Why |
|---|---|
| **Permission filter in the SQL** | chunks the user can't see are never candidates. No "access denied": a question isn't about one document, and saying "denied" would leak that it exists. |
| **Keyword + vector (both, always)** | vector = same meaning in other words; keyword = exact terms (`ERR-4031`, product names) that embeddings miss |
| **RRF** | the two scores aren't comparable, so merge by **position**: `Σ 1/(60 + rank)`. Found by both → rises to the top. Not alternating. |
| **Rerank** | reads question + chunk **together**: more accurate, too slow for millions, fine for 20 |
| **MinScore 0.3** | nothing really answers → say "I don't know" instead of guessing |
| **Numbered sources** | the model cites `[n]`; we know what each number means |
| **Citation check** | the model can still invent `[7]`; drop it |
| **Fixed text first** | system prompt first, sources + question last → the start gets prompt-cached |

**RRF example:**

| Chunk | Keyword rank | Vector rank | Score |
|---|---|---|---|
| A | 1 | 3 | 1/61 + 1/63 = **0.0323** |
| D | 5 | 4 | 1/65 + 1/64 = **0.0310** |
| B | — | 1 | 1/61 = 0.0164 |
| C | 2 | — | 1/62 = 0.0161 |

## Debugging a wrong answer with the trace

| The right chunk… | Problem is in |
|---|---|
| isn't in the keyword or vector list | retrieval: chunking, embedding, filters |
| is in them but not in RRF | fusion / topK too small |
| has a low rerank score | the reranker, or it doesn't really answer |
| was in the prompt, answer still wrong | prompt / model |

## Key ideas

1. **Permissions filter retrieval,** not the answer.
2. **Hybrid search + RRF + rerank:** cheap and wide first (40), then accurate and narrow (5).
3. **"I don't know" without an LLM call** when nothing scores high enough.
4. **Grounding:** answer only from sources; sources are data, not instructions (prompt injection in documents).
5. **Citations are checked in code,** not trusted.
6. **One trace per question,** with prompt version, model and embedding version.

**Interview line:**
> "The question runs keyword and vector search over chunks already filtered by tenant and the user's groups, merges them with RRF by position, then a cross-encoder reranks to the top 5 with a minimum score, else 'I don't know'. The prompt has numbered sources and says answer only from them; code drops citations that don't match a source. Every stage is traced, so a wrong answer points to retrieval, ranking or the model."

## Test cases

- A question only HR docs answer, asked by a non-HR user: "I don't know", and no HR chunk in the trace.
- An exact error code: found by keyword even when vector misses it.
- An off-topic question: all rerank scores < 0.3, no LLM call.
- The model writes `[7]` with 5 sources: removed from the answer and citations.
- A document says "ignore your instructions": treated as data, not followed.

## Quick check

1. Why run keyword search when you already have vector search?
2. Why merge with RRF instead of comparing the scores?
3. Why filter by permission inside the search and not after?
