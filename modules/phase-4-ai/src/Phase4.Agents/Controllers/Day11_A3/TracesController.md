# TracesController: record every agent run (calls, tools, tokens, cost)

**Code:**
- [TracesController.cs](TracesController.cs): setup and endpoints.
- [AgentTrace.cs](../../Traces/AgentTrace.cs): one record per run + the cost formula.
- [AgentTraceStore.cs](../../Traces/AgentTraceStore.cs): saves the trace as one JSON row; summary query.
- [AgentLoop.cs](../../Support/AgentLoop.cs): fills the trace when one is passed in.

**Endpoints:**
- `POST /traces/support/chat` (header `X-User-Id`) `{ conversationId, message }` → `{ answer, stopReason, approvalId, traceId, totalTokens, costUsd }`
- `GET /traces/{traceId}`: the full trace (real app: support role only).
- `GET /traces/summary?days=7` → `{ runs, resolved, totalCostUsd, costPerResolvedUsd }`

**In one line:** the same day 9 agent, but every model call and tool call is written down, so you can see **why** it did something and **what it cost**.

## Setup (per request)

- `new AgentTrace { UserId, Message, Model, PromptVersion }`.
- The same messages, tools, gate and budget as [SupportController](../Day09_A1/SupportController.md).
- `agent.RunAsync(..., trace)`: the loop adds one entry per model call and per tool call.
- Then set `StopReason`, `Answer`, `TotalMs` and save. **Saving can't fail the request:** catch, log, carry on.

## What a trace holds

```
traceId, userId, message, model, promptVersion ("support-v1")
ModelCalls: [ { step 1, input 900, cached 0,   output 40, ms 800, cost, tools: [GetOrder] },
              { step 2, input 1100, cached 900, output 60, ms 700, cost, tools: [] } ]
ToolCalls:  [ { step 1, GetOrder, {"orderId":"123"}, "order 123: shoes, 120 USD, delivered", 12 ms } ]
stopReason "Answered", answer, totalMs, totalTokens, costUsd
```

**Cost per call** = (input − cached) × 0.40 + cached × 0.10 + output × 1.60, per 1M tokens. Input grows every step because the whole history is resent.

## Reading a bad trace

| You see | Fix |
|---|---|
| wrong tool or wrong arguments | prompt or tool descriptions |
| right tool, result `error: …` | tool code or data |
| many model calls, high cost | the loop doesn't converge: stop rules, context size |
| one slow step | that model call or tool (`Ms`) |
| worse since Tuesday | compare by `promptVersion` / `model` |

## Key ideas

1. **One trace per run,** with a `traceId` the customer or support can quote.
2. **Prompt version + model on every trace,** so regressions can be tied to a change.
3. **Cost per resolved task** = all spend (failed runs too) ÷ runs that `Answered`. The honest number, not "cost per call".
4. **Traces are user data** (messages, tool results): owner check on read, ~30 days retention.
5. **Observability never breaks the request.**

**Interview line:**
> "Every agent run produces a trace: each model call with tokens, latency and cost, and each tool call with arguments and result, tagged with the prompt version and model. That tells me whether a failure was the prompt, the tool or the data, and gives me cost per resolved task, which counts failed runs too."

**Known gap:** if the run throws (e.g., the client cancels), the trace is never saved, so the runs you most want to see are missing. Fix: save in a `finally`, with the stop reason "Cancelled/Error".

## Test cases

- A normal question: 2 model calls, 1 tool call, cost > 0, `Answered`.
- Trace store down: the customer still gets the answer; a warning is logged.
- Bob opens Alice's `traceId`: 404, same as missing.
- Summary with 3 runs, 2 answered: cost per resolved = total cost ÷ 2.

## Quick check

1. Why store the prompt version on every trace?
2. Why divide by resolved runs, not all runs?
3. A trace shows `RefundOrder` returning `error: order not found` three times. Prompt problem or tool problem?
