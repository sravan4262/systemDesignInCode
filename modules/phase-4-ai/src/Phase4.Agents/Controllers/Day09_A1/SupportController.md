# SupportController: one agent, tools, human approval

**Code:**
- [SupportController.cs](SupportController.cs): setup and endpoints.
- [AgentLoop.cs](../../Support/AgentLoop.cs): the loop.
- [SupportTools.cs](../../Support/SupportTools.cs): the tools.
- [RefundPolicy.cs](../../Support/RefundPolicy.cs): the 50 USD auto-refund limit.
- [ApprovalGate.cs](../../Support/ApprovalGate.cs): stops actions once a human is needed.
- [OrderStore.cs](../../Domain/OrderStore.cs): SQL, idempotent refunds.

**Endpoints:**
- `POST /support/chat` (header `X-User-Id`) `{ conversationId, message }` → `{ answer, stopReason, approvalId, tokens, steps }`
- `POST /support/approvals/{id}/approve` (header `X-User-Role: support`): a human approves; the refund runs then.

**In one line:** the model decides *which* step comes next; your code decides what's *allowed* and when to *stop*.

## Setup (per request)

- **Messages:**
  - `System`: the rules, versioned `support-v1`.
  - `User`: the customer's message.
- **Tools, built for this `userId`:**
  - `ListOrders` and `GetOrder` are reads.
  - `RefundOrder` is the only write.
- **`ApprovalGate`:** one per request; the tools set it, the loop checks it.
- **Budget:**
  - 8 steps.
  - 20K tokens: input + output, summed over all calls.
  - 60 s: one clock for the whole run.

## The loop: `RunAsync`, called once per request

```
┌► 1. GetResponseAsync(messages, tools)   → tool calls OR text
│  2. add reply as Assistant; add tokens
│  3. no tool calls?            → return Answered
│  4. foreach call: run the C# method, add the result as Tool   (every call id needs a result)
│  5. gate ON?                  → skip remaining calls, one last call with NO tools → AwaitingApproval
└─ 6. otherwise loop, so the model reads the results and picks the next step
```

| Stop | When |
|---|---|
| `Answered` | the model replies with no tool calls |
| `AwaitingApproval` | a refund is waiting for a human |
| `MaxSteps` / `TokenBudget` / `Timeout` | over 8 steps / 20K tokens / 60 s |
| `RepeatedCall` | the same tool with the same arguments twice, so it's stuck |

Every stop other than `Answered` and `AwaitingApproval` returns a hand-off message, not a 500. Tool errors don't stop the loop; they go back to the model as text so it can correct itself.

## Example: "get me order details for 123 and 456"

```
System:    rules
User:      "get me order details for 123 and 456"
Assistant: [call_1 GetOrder(123), call_2 GetOrder(456)]     ← step 1
Tool:      call_1 → "order 123: Mug, 30 USD, delivered"
Tool:      call_2 → "order 456: Lamp, 15 USD, delivered"
Assistant: "Order 123: Mug… Order 456: Lamp…"              ← step 2, no calls → Answered
```

**Refunds:**
- **30 USD:** `GetOrder` → `RefundOrder` → 0 + 30 ≤ 50, so refunded now (one SQL transaction) → answer. 3 model calls.
- **80 USD:** `GetOrder` → `RefundOrder` → over 50:
  1. A pending row is created and the gate is set ON.
  2. One last model call with no tools.
  3. `AwaitingApproval` is returned with the `approvalId`.
  4. Later a human approves: one transaction deletes the pending row and runs the refund.

## Key ideas

1. **Agent vs. workflow:** use an agent when the steps differ per case; otherwise a [workflow](TicketsController.md).
2. **Guardrails in code, not in the prompt:**
   - Identity comes from the request.
   - "Not found" is returned for both a missing order and someone else's order.
   - Reasons are an enum.
   - Amounts are checked.
3. **Human in the loop:**
   - Up to 50 USD per order is automatic.
   - More needs approval.
   - The gate stops further actions.
4. **Idempotency:**
   - The key is `conversationId:orderId:amount`.
   - In SQL, the "enough left?" check and the update are one statement.
5. **Budgets and traces:** traces record each model call and each tool call, plus the stop reason and cost.
6. **Prompt vs. code:**
   - The prompt prevents made-up answers ("never guess").
   - The code prevents harmful actions.

**Interview line:**
> "A single agent. In a loop, the model either asks for tools or answers. My code runs the tools and feeds the results back. Reads are free; writes are limited in code, with big refunds going to a human and a gate that stops further actions. Budgets stop runaway loops, and traces show every call and its cost."

**Known gap:** `RefundPolicy` ignores *pending* approvals. While 80 USD is pending, a new request can still auto-refund 40 USD. Fix: count pending amounts, or send every refund to approval while one is pending.

## Test cases

- Refund 40 twice on one order: the 2nd needs approval (40 + 40 > 50).
- Refund over 50: `AwaitingApproval`, and the answer must not say "refunded".
- Alice asks about Bob's order: "order not found".
- The order isn't delivered yet: "can't refund".
- The same `RefundOrder` call twice: `RepeatedCall`, and only one refund thanks to the key.
- Approve with role ≠ support: 403.

## Quick check

1. Why not let the model refund any amount and trust the prompt?
2. Why does the last call after `MarkWaiting` have no tools?
3. When would you turn this agent into a workflow?
