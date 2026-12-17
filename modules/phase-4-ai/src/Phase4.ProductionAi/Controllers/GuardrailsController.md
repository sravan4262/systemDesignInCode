# GuardrailsController: validation on both sides of the model

**Code:**
- [GuardrailsController.cs](GuardrailsController.cs): endpoints, input guards → LLM → output guards.
- [GuardrailPipeline.cs](../Guardrails/GuardrailPipeline.cs): runs the guards in order; failure rules per guard.
- [GuardResult.cs](../Guardrails/GuardResult.cs): `Allow / Redact / Review / Block`, the worst one wins; thresholds.
- [PiiRedaction.cs](../Guardrails/PiiRedaction.cs): regex (in code) or Azure AI Language (service).
- [Moderation.cs](../Guardrails/Moderation.cs): keyword list (in code) or Azure Content Safety (service).
- [Program.cs](../Program.cs): the two pipelines as keyed services `"code"` and `"service"`.

**Endpoints:**
- `POST /guardrails/{code|service}/check` `{ message }` → `{ action, modelWouldSee, decisions }`. Input guards only, no LLM.
- `POST /guardrails/{code|service}/chat` `{ message }` → `{ answer, modelSaw, input, output }`. The full flow.

**In one line:** like model validation for an API, but on both sides. The model only sees checked, masked input, and the user only sees a checked reply.

## Flow

```
user message
   │
   ▼  INPUT GUARDS (cheapest first)
   1. length > 4000 chars ─────────────► Block
   2. PII redaction   "card 4111 1111 1111 1111" → "card [CreditCard]"   (Redact, carries on)
   3. moderation      harm score per category
   │
   │  Block / Review → safe reply, the LLM is NEVER called (no cost, no risk)
   ▼
  LLM sees the REDACTED text only (temperature 0)
   │
   ▼  OUTPUT GUARDS
   4. PII leak        the reply can hold PII the user never typed (tool result, retrieved doc)
   5. moderation
   │
   ▼
  Allow/Redact → reply (masked) · Review → "our team will get back to you" · Block → refusal
```

## The four actions (worst wins)

| Action | Meaning | Request |
|---|---|---|
| Allow | nothing found | continues |
| Redact | PII masked | continues with masked text |
| Review | grey zone | held for a human |
| Block | clearly bad | stopped, safe reply |

**Moderation scores harm, from 0 to 1, per category.** Two thresholds, set by the business:

```
harm score:  0 ──── 0.5 ──── 0.8 ──── 1
             allow   review    block
                     (human)
```

With one cutoff you'd have to choose: block too much (an angry "this is a damn scam" is refused) or let too much through. The middle band sends only the unsure cases to humans.

## Code vs. service

| | In code (`/code`) | Service (`/service`) |
|---|---|---|
| PII | regex: card (+ Luhn check), email, phone | Azure AI Language: an NER model, which also finds names, addresses, IDs |
| Moderation | keyword list | Azure Content Safety: a classifier; severity 0/2/4/6 → 0–1 |
| Cost / speed | free, microseconds, offline | a network call (~100–300 ms) + a price per call |
| Misses | anything without a fixed shape; "k1ll", paraphrases | far fewer; understands "kill the stuck process" is fine |

Both versions return the same shape, so the **pipeline applies the same thresholds** to either.

## What models sit behind the services

Small specialised models, not the chat LLM, each trained for one job (like an embedding model is trained to make vectors).

**PII = NER (named entity recognition):** tags spans as Person, Address, Email…
- **Azure AI Language PII** (ours), AWS Comprehend, Google Cloud DLP: hosted.
- **Microsoft Presidio:** open source, self-hosted; regex + a spaCy NER model, i.e., both our modes in one.

**Moderation = classifiers:** text in, a score per category out.
- **Azure AI Content Safety** (ours): hosted.
- **OpenAI Moderation** (`omni-moderation`): hosted, free with an OpenAI key.
- **Llama Guard, ShieldGemma:** open, self-hosted; a small LLM fine-tuned to answer "safe/unsafe + category".
- **Google Perspective API:** toxicity and harassment.

**Two other ways:**
- **Embeddings + similarity:** embed known bad examples; flag messages close to them. Cheap; good for custom "off-topic" checks.
- **LLM as judge:** a cheap LLM asked "does this break policy X?". Flexible but slowest and most expensive.

**Rule of thumb:** regex/keywords (free) → specialised classifier (fast, cheap) → LLM judge only for rules a classifier can't learn.

## When a guard service is down

| Guard | Rule | Why |
|---|---|---|
| PII | **fail closed** → Block | unmasked card numbers would reach the LLM provider, logs and traces; a leak can't be undone |
| Moderation | **fall back** to the keyword moderator | a weaker check beats blocking every user during an outage |

The Azure clients have a **short timeout** and the standard retry/circuit breaker, because a guard runs on every request.

## Other guardrails (beyond length, PII, moderation)

**Input** (before the model):
- **Prompt injection / jailbreak:** "ignore your instructions…", also hidden in documents or tool results (Azure Prompt Shields, Llama Guard).
- **Topic / scope:** off-topic requests to a support bot ("write my essay").
- **Rate limit / token budget per user:** abuse and runaway cost.
- **Secrets:** users pasting API keys or passwords (regex, like PII).

**Output** (before the user):
- **Groundedness / citations:** the answer must be backed by the sources (RAG `CitationChecker`).
- **Format / schema:** JSON matches the schema, or retry/fail.
- **System prompt leak:** the reply repeats internal instructions.
- **Brand / policy:** no refund promises, legal/medical advice, competitor mentions.

**Agent** (actions):
- **Tool allow-list per agent:** a worker gets only its tools (day 10).
- **Human approval for risky tools:** `ApprovalGate` on refunds (day 9).
- **Permission checks in tool code:** the model can ask for any order, so the code checks ownership.
- **Budgets:** max steps, tokens and time per run.
- **Exfiltration:** data must not leave via URLs or emails ([SecurityController](SecurityController.cs)).

> "Input: length, PII, moderation, injection, topic. Output: PII, moderation, groundedness, schema. Agent: tool allow-lists, approval for risky tools, permission checks in code, budgets. Cheap checks first; anything that can do damage is enforced in code, not the prompt."

## Key ideas

1. **Guards run before the model, so blocked input costs nothing.**
2. **Cheapest first:** length, then regex, then service calls.
3. **Output guards matter for PII,** because the model can repeat what a tool or document returned.
4. **`Found` stores categories, never values.** The trace shows "CreditCard", not the number.
5. **Decide the failure mode per guard:** which is worse, a false block or a leak?

**Interview line:**
> "Guardrails are validation on both sides of the model. The input is length-checked, PII-masked and moderated before the model sees it, and the reply is checked for PII leaks and moderated before the user sees it. Each check returns Allow, Redact, Review or Block, and the worst one wins. Moderation scores harm with two thresholds, so only the grey zone goes to a human. If the PII service is down we fail closed; if moderation is down we fall back to an in-code check."

## Known gaps

- **Review is only a message.** Nothing is queued: a real app writes a review row (conversation id, text, scores) for a human to act on.
- **The phone regex can mask order numbers** (any 9+ digit run), so "where is order 123456789?" reaches the model as `[PhoneNumber]`. Fix: match order-id patterns first, or use the service.
- **Keyword moderation uses substring matching,** so "bomb" also hits "this deal is the bomb".
- **Output guards and streaming conflict:** you can't check a reply you've already streamed. Buffer by sentence, or don't stream ([AskController](../../Phase4.Rag/Controllers/AskController.md)).
- **No prompt-injection check here.** That's covered in [SecurityController](SecurityController.cs).
- **Length is counted in characters, not tokens.**

## Test cases

- "Where is my order?" → all Allow, the LLM is called.
- "My card is 4111 1111 1111 1111": Redact, and `modelSaw` contains `[CreditCard]`, not the number.
- "1234 5678 9012 3456" (fails Luhn) → not masked as a card.
- "You idiot" (0.6) → Review; the LLM is not called.
- "I will kill you" (0.95) → Block with a refusal; the LLM is not called.
- A 5,000-char message → Block on length; no PII/moderation calls.
- PII service throws → Block ("PII check unavailable"); the LLM is not called.
- Moderation service throws → the keyword fallback runs; the guard name shows "(fallback: in-code)".
- The LLM reply contains an email → output Redact; the user sees `[Email]`.
- `/guardrails/foo/chat` → 404.

## Quick check

1. Why does the LLM never see Block/Review input, and what does that save?
2. The PII service is down. Block or send anyway? Is moderation handled the same way?
3. Why two moderation thresholds instead of one?
4. Why check the reply for PII if the input was already masked?
