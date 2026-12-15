# CaseAgentController: multi-agent + one shared case (optimistic concurrency)

**Code:**
- [CaseAgentController.cs](CaseAgentController.cs): setup and endpoint.
- [CaseTools.cs](../../MultiAgent/CaseTools.cs): `GetCase`, `AddCaseNote`, `SetCaseStatus`.
- [CaseStore.cs](../../Domain/CaseStore.cs): SQL, `UPDATE … WHERE version = @v`.
- [Orchestrator.cs](../../MultiAgent/Orchestrator.cs): the same orchestrator as [MultiAgentSupportController](MultiAgentSupportController.md).

**Endpoint:**
- `POST /case-agent/chat` (header `X-User-Id`) `{ caseId, message }` → `{ answer, case: { status, notes, version }, tokens }`

**In one line:** the same parallel workers, but they all write to **one shared record** at the same time, so writes need a version check.

## Setup (per request)

- `cases.EnsureAsync(caseId, userId)`: create the case if it's new.
- The usual workers, each with two changes:
  - instructions + "When you're done, record what you did with `AddCaseNote`";
  - tools + `CaseTools(…, workerName)`, so each note says who wrote it (`[Refunds] refunded 40 on 124`).
- After the run, read the final case and return it with the answer.

## The shared-state problem

```
Orders  reads case v3 ─┐                     ┌─ writes v4 ✅
Refunds reads case v3 ─┴── both append ─────┴─ writes "WHERE version = 3" → 0 rows ❌ (lost update avoided)
```

`TryUpdateAsync` = `UPDATE … SET version = version + 1 WHERE id = @c AND user_id = @u AND version = @v`. No locks while the model thinks; the write fails if someone wrote first.

## Two ways to handle a conflict

| Tool | On conflict | Why |
|---|---|---|
| `AddCaseNote` | **code retries** (up to 3): re-read, append again, write | appending a line is safe on any version: a merge |
| `SetCaseStatus` | **back to the model**: "conflict: now version 5, status Resolved. Call GetCase and decide again." | the status may have changed for a reason; overwriting blindly could undo it |

## Example: "Where's 123 and refund 124, it's broken"

```
Orders  → GetOrder(123) → AddCaseNote("123 delivered")      v1 → v2
Refunds → RefundOrder(124) → AddCaseNote("refunded 40")     tries v1 → conflict → re-read v2 → v3
Final case v3, notes:
  [Orders] 123 delivered
  [Refunds] refunded 40 on 124
```

## Key ideas

1. **Parallel agents + shared state = a concurrency problem,** like any parallel writers.
2. **Optimistic concurrency:** a version column; write "only if still the version I read".
3. **Mergeable change → retry in code; decision → back to the model.**
4. **Owner check on every query** (`user_id = @u`).
5. Notes are tagged by worker, so the case is an audit log of who did what.

**Interview line:**
> "Workers run in parallel against one case record, so I use optimistic concurrency: a version column and a conditional update. Appending a note is a merge, so code retries it. Changing the status is a decision, so a conflict goes back to the model to re-read and decide again instead of overwriting."

**Known gap:** a note can say "refunded" while the refund itself is a separate write; if the note fails after 3 retries the case misses it. Fix: write the note from code inside the refund, not via a model tool call.

## Test cases

- Two workers append at once: both notes are present, version + 2.
- `SetCaseStatus` with an old version: "conflict…" result, status unchanged.
- Another user's `caseId`: "case not found", no writes.
- Notes busy 3 times in a row: "error: the case is busy", the agent run still finishes.

## Quick check

1. Why retry `AddCaseNote` in code but not `SetCaseStatus`?
2. Why not just lock the case row for the whole run?
3. What would go wrong with no version check at all?
