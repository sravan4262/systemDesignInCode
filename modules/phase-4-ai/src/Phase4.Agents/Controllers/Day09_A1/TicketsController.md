# TicketsController: a workflow (not an agent)

**Code:** [TicketsController.cs](TicketsController.cs) → [Workflow/TicketWorkflow.cs](../../Workflow/TicketWorkflow.cs)
**Endpoint:** `POST /tickets { subject, body }` → `{ summary, classification, queue }`

## What it is

A customer sends a support ticket. The system summarises it, labels it, and puts it in the right queue.
**The steps are fixed in code.** The LLM fills in two of them, but it never decides what happens next.

```
POST /tickets { subject, body }
        │
        ▼
┌──────────────────────────┐
│ 1. Summarise   (LLM)     │  long ticket → 1–2 sentences
└──────────────────────────┘
        │ summary
        ▼
┌──────────────────────────┐
│ 2. Classify    (LLM)     │  structured output → { Category, Urgency, Reason }
└──────────────────────────┘  (enums, not free text)
        │ classification
        ▼
┌──────────────────────────┐
│ 3. Route   (plain C#)    │  switch on (Category, Urgency)
└──────────────────────────┘
        │
        ▼
{ summary, classification, queue }
   e.g. Refund          → "support-agent"
        Technical+High  → "engineering-oncall"
        Delivery+High   → "delivery-priority"
        Other           → "human-triage"
```

**Failure path, at step 2:** if the model's JSON doesn't match the schema, the code doesn't guess.
It falls back to `Other + High`, which routes to `human-triage`, so a person decides.

## What you're learning

1. **Workflow vs. agent.**
   - In a workflow, *code* picks the steps: always the same 3, in this order.
   - In an agent ([SupportController](SupportController.md)), the *model* picks the next step in a loop.
   - A workflow is cheaper, faster, predictable and easy to test. Use it when you know the steps in advance.
2. **The model writes but can't act.**
   - No tools are passed and `Temperature = 0`, so the model can only produce text.
   - It can't refund anyone or change anything.
3. **Structured output.**
   - `GetResponseAsync<Classification>` returns typed enums instead of text you'd have to parse.
   - `TryGetResult` handles the case where the model's JSON doesn't fit.
4. **Business rules go in code, not prompts.**
   - Routing (step 3) is a plain `switch`: exact, testable, and auditable.
   - The LLM does only the fuzzy parts: summarising and judging the category.
5. **Fail safe toward a human.** When the model can't classify a ticket, the ticket goes to a person instead of the code guessing.

**Link to the next controller:** Refund tickets go to the `support-agent` queue, which is what [SupportController](SupportController.md) handles.

## Test cases to think about

- "My parcel never arrived, I need it for a wedding tomorrow" → Delivery + High → `delivery-priority`.
- Gibberish or an empty body → Other → `human-triage`.
- The model returns JSON that doesn't fit the schema → fallback `Other + High` → `human-triage`.
- `Route` is pure code, so unit-test every (Category, Urgency) pair with no LLM involved.

## Quick check

1. Why is step 3 plain code and not a third LLM call?
2. Give one kind of support request where this fixed workflow breaks down and you'd need an agent instead.
