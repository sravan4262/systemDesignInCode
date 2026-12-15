# MultiAgentSupportController: orchestrator + specialist workers

**Code:**
- [MultiAgentSupportController.cs](MultiAgentSupportController.cs): setup and endpoint.
- [Orchestrator.cs](../../MultiAgent/Orchestrator.cs): plan → workers → combine.
- [Workers.cs](../../MultiAgent/Workers.cs): the 3 workers and their tools.
- [PolicyTools.cs](../../MultiAgent/PolicyTools.cs): the policy worker's only tool.
- [AgentLoop.cs](../../Support/AgentLoop.cs): the same loop as day 9; each worker is one run of it.

**Endpoint:**
- `POST /multi-agent/chat` (header `X-User-Id`) `{ conversationId, message }` → `{ answer, tokens, workers: [{ worker, task, stopReason, answer, approvalId, steps }] }`

**In one line:** one LLM splits the message, small agents each do one part in parallel with only their tools, one LLM writes the reply.

## Setup (per request)

- `Workers.For(store, userId, conversationId)`: the 3 workers, with tools built for **this user**.

| Worker | Tools | Can write? |
|---|---|---|
| Orders | `GetOrder`, `ListMyOrders` | no |
| Refunds | `GetOrder`, `RefundOrder` | **yes, the only one** |
| Policy | `GetReturnPolicy` | no, and no customer data at all |

- Each worker gets its own `ApprovalGate` (they run in parallel, so they can't share one).
- Worker budget: 4 steps, 6K tokens, 30 s (smaller job, smaller budget).

## The flow: `Orchestrator.RunAsync`

```
1. PLAN     GetResponseAsync<Plan>(planner prompt + message)      ← structured output, no tools
            code checks: one subtask per worker (DistinctBy); empty plan → hand-off message
2. WORKERS  Task.WhenAll: each = AgentLoop.RunAsync(fresh messages: its instructions + its task, its tools)
3. COMBINE  GetResponseAsync(combine prompt + "- Worker (StopReason): answer" lines)   ← no tools
            → one reply; tokens = plan + all workers + combine
```

## Example: "Where's order 123? Refund order 124, it arrived broken. What's the return window for electronics?"

```
Plan:    Orders  → "status of order 123"
         Refunds → "refund order 124, damaged"
         Policy  → "return window for electronics"

Orders  (Answered):  "Order 123 (shoes) was delivered."
Refunds (Answered):  "Refunded 40 USD on order 124."          (80 USD → AwaitingApproval + approvalId)
Policy  (Answered):  "Electronics: returns within 15 days."

Combine: "Your shoes (123) were delivered. I've refunded 40 USD for the headphones (124).
          Electronics can be returned within 15 days."
```

About 3 + 2–3 per worker = ~8 model calls, vs. ~4 for the single agent of day 9.

## Key ideas

1. **Why split:** each worker has a short prompt and 1–2 tools, so it picks tools more reliably; the parts run at the same time.
2. **Least privilege per worker:** only Refunds can write; Policy can't even see orders.
3. **Code checks the plan:** the model's plan is input, not orders: dedupe, empty → hand off.
4. **Fresh context per worker:** a worker sees only its task, not the whole message or the other workers.
5. **Combine sees only reports,** not raw tool results: smaller, and "don't add facts not in a report".
6. **Cost:** more LLM calls and tokens. Worth it only when the tasks really are separate.

**Interview line:**
> "Orchestrator–worker. A planner call with structured output splits the request; code validates the plan. Each worker is the same agent loop with its own short prompt, only the tools it needs and its own budget, running in parallel. A final call with no tools combines the short reports. Better tool choice and least privilege, at the cost of more calls."

**Known gaps:**
- `DistinctBy(Worker)` silently **drops** a second subtask for the same worker (e.g., two Refunds subtasks for 2 orders). Fix: merge them into one task, or reject the plan.
- One worker throwing fails `Task.WhenAll`, and so the whole request. Fix: catch per worker → a "couldn't finish" report.

## Test cases

- Only a policy question: the plan has just Policy; Orders/Refunds never run.
- Refund 80 USD: the Refunds report is `AwaitingApproval` with an `approvalId`; the reply must not say "refunded".
- Alice asks about Bob's order: "not found", in the Orders worker and in the reply.
- Gibberish message: empty plan → hand-off message, no workers run.
- A worker hits its budget: the reply says a team member will follow up on that part.

## Quick check

1. Why does each worker get its own `ApprovalGate`?
2. Why give the combine step only the reports and no tools?
3. When is one agent with all the tools better than this?
