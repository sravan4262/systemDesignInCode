# SupportController: an agent with tools and a human approval step

**Code:**
- [SupportController.cs](SupportController.cs): the 2 endpoints and the system prompt.
- [Support/AgentLoop.cs](../../Support/AgentLoop.cs): the loop itself (the core file).
- [Support/SupportTools.cs](../../Support/SupportTools.cs): what the model may call.
- [Support/RefundPolicy.cs](../../Support/RefundPolicy.cs): the 50 USD auto-refund limit.
- [Support/ApprovalGate.cs](../../Support/ApprovalGate.cs): stops the agent once a human is needed.
- [Domain/OrderStore.cs](../../Domain/OrderStore.cs): SQL, idempotent refunds.

**Endpoints:**
- `POST /support/chat` (header `X-User-Id`) `{ conversationId, message }` → `{ answer, stopReason, approvalId, tokens, steps }`
- `POST /support/approvals/{approvalId}/approve` (header `X-User-Role: support`): a human approves a big refund.

## What it is

A customer chats ("my mug arrived broken, refund me"). **The model decides which steps to take**: look up orders, refund, or just answer.
**Your code decides what's allowed:** which tools exist, whose orders they touch, how much can be refunded without a human, and when the loop must stop.

## The loop (happy path)

```
POST /support/chat "order 123 arrived broken"
        │
        ▼
┌─────────────────────────────────────────────┐
│ AgentLoop (max 8 steps, 20k tokens, 60 s)   │
│                                             │
│   ask model (with tools) ──► answer? ──yes──┼──► { answer, stopReason: Answered }
│        ▲                       │ no         │
│        │                       ▼            │
│        │            model asks for tool(s)  │
│        │                       │            │
│        │                       ▼            │
│        └──── result ◄── run tool (our code) │
└─────────────────────────────────────────────┘

   e.g. step 1: GetOrder(123)           → "mug, total 30, refunded 0, delivered"
        step 2: RefundOrder(123, 30, Damaged) → "refunded 30"   (≤ 50: automatic)
        step 3: no tool calls            → "Done, 30 USD refunded."
```

## The approval path (refund over the limit)

```
RefundOrder(456, 120, Damaged)
        │
        ▼
RefundPolicy: already refunded + 120 > 50 → NeedsApproval
        │
        ▼
store.RequestApprovalAsync → "apr-1a2b"     gate.MarkWaiting("apr-1a2b")
        │
        ▼
AgentLoop sees gate.IsWaiting:
  - skips any remaining tool calls
  - one last model call with NO tools (it can only write text)
        │
        ▼
{ answer: "A team member will review it within 24 hours", stopReason: AwaitingApproval, approvalId }

Later:  POST /support/approvals/apr-1a2b/approve  (role = support) → refund runs
```

## Other ways the loop stops

`AgentLoop` never runs forever. Each case below returns a hand-off message ("a support team member will follow up"):

| Stop reason | When |
|---|---|
| `MaxSteps` | 8 rounds without a final answer |
| `TokenBudget` | more than 20,000 tokens used |
| `Timeout` | 60 seconds passed |
| `RepeatedCall` | the same tool with the same arguments twice, so it's stuck |

A tool **error** doesn't stop the loop. It goes back to the model as text ("error: amount must be at most 30"), so the model can correct itself.

## What you're learning

1. **Agent vs. workflow.**
   - Here the *model* picks the next step from the results so far.
   - Use an agent when the steps differ per case. Otherwise use a [workflow](TicketsController.md).
2. **A hand-written agent loop.**
   - Ask → tool calls → run → send results back → repeat.
   - It's written by hand (not `UseFunctionInvocation`) so *your* code controls when it stops.
3. **Guardrails are in code, not in the prompt.** The prompt says "refund only delivered orders", but the code enforces it:
   - **Least privilege:** only 3 tools (2 reads, 1 write). No "update order" or "run SQL".
   - **Identity from the request, not the model:** tools are built per request with the real `userId`. The model can't act for another user.
     - "Not found" and "not yours" give the same answer, so it reveals nothing.
   - **Enums for inputs:** `RefundReason` is an enum, so the model can only pick a valid reason.
4. **Human in the loop.**
   - Up to 50 USD per *order* (counted across calls, Fix 1) is automatic. More needs a person.
   - Once a refund is waiting for a person, the agent takes no more actions (`ApprovalGate`, Fix 2).
5. **Idempotency.**
   - The key is `conversationId:orderId:amount`, so a repeated call refunds once.
   - In SQL, the "enough left?" check and the update are one statement, so there's no race.
6. **Budgets and stop reasons.** Every agent needs limits on steps, tokens and time, plus a clear reason why it stopped.

## Test cases to think about

- Refund 40 three times on the same order → the 1st is automatic, the 2nd needs approval (40 + 40 > 50). Fix 1.
- Refund over 50 → `AwaitingApproval`. The answer must not say "refunded". Fix 2.
- Alice asks about Bob's order → "order not found".
- Refund an order that isn't delivered yet → "can't refund: order is shipped".
- The model repeats the same `RefundOrder` call → `RepeatedCall` stop. The idempotency key also prevents a double refund.
- Approve with role ≠ support → 403.

## Quick check

1. Why not let the model call `RefundOrder` for any amount and rely on the prompt to be careful?
2. Why does the last model call after `MarkWaiting` have no tools?
3. When would you turn this agent into a workflow?
