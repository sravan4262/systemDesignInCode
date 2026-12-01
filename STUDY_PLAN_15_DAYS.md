# 15-day plan: one HLD case + top-down revision (2026-12-01 → 2026-12-15)

About 2.5 hours a day:
1. **One HLD case (≈60 min).**
2. **Revision (≈90 min)**, top-down through the repo: M1 → M25, then the Phase 5 behavioral answers.

## Every day
- **Start (5 min):** `git pull`, then "continue from PROGRESS.md".
- **End (10 min):** "wrap up" (PROGRESS.md + the score tables below), then commit and push.

## How the HLD case works
- **45 min timed, 15 min review.** I give the prompt only; you drive: clarify → FRs/NFRs → short capacity table → API → high-level design → deep dives → failure modes. I push back like an interviewer.
- **Redo (a case you've done):** design it from memory first, then compare with your case doc + Excalidraw in `modules/phase-3-hld/m19-hld-patterns-cases-1/designs/` and note what you missed.
- **New case:** save it as `modules/phase-3-hld/m20-hld-cases-2/designs/case-NN-<name>/` (same format as M19).
- Score 1–4 per column in the HLD table below.

## How revision works (per module)
1. **Skim (≈10–15 min):** README Concepts / journal + the code files or designs.
2. **Recall (≈15–20 min):** I ask 4–6 questions from the module's "done when" list + its open questions in PROGRESS.md. You answer in your own words without looking.
3. **Grade + fix (≈5 min):** I grade; you fix wrong answers in the README; log the score below. Anything under 6 gets one more recall round at the start of the next day.

---

## Overview
| Day | Date | HLD case | Revision (top-down) |
|---|---|---|---|
| 1 | Tue 12-01 | URL shortener (redo) | M1 OOP/SOLID, M2 design patterns |
| 2 | Wed 12-02 | **Rate limiter** (new) | M3 LLD problems, M4 concurrent LLD, M5 .NET internals |
| 3 | Thu 12-03 | Twitter / news feed (redo) | M6 databases & sharding |
| 4 | Fri 12-04 | **Distributed KV store / cache** (new) | M7 NoSQL & search, M8 Redis & caching |
| 5 | Sat 12-05 | Payment system (redo) | M9–M10 messaging & Kafka, M11 outbox/inbox, M12 Saga |
| 6 | Sun 12-06 | Ticketmaster (redo) | M13 concurrency & resilience |
| 7 | Mon 12-07 | Notification system (redo) | M14 security & API, M15 observability |
| 8 | Tue 12-08 | WhatsApp (redo) | M16 HLD fundamentals & real-time |
| 9 | Wed 12-09 | Google Docs (redo) | M17 distributed theory, M18 architecture |
| 10 | Thu 12-10 | **Tenant rollouts** (new, M19 S8–S9) | M19 patterns 1–7 + M20 done-when, M21 cloud ops |
| 11 | Fri 12-11 | **Top-K / ad-click aggregation** (new) | M22 LLM & RAG, M23 LLM internals |
| 12 | Sat 12-12 | YouTube / Netflix (redo) | M24 agents & evals, M25 production AI + the 3 builds |
| 13 | Sun 12-13 | Uber (redo) | Phase 5: 002 growth & mistakes, 003 conflict, 004 ownership |
| 14 | Mon 12-14 | **Dropbox** (new) | Phase 5: ⭐ questions in 005–009 |
| 15 | Tue 12-15 | **Job scheduler** (new) | Phase 5: 011 openers + 012 resume lines |

All 9 done cases are redone and 6 are new. Each case pairs with that day's revision where it can: rate limiter with M4, KV store with M8, Payments with outbox/Saga, Ticketmaster with contention, WhatsApp with real-time, Google Docs with consistency, tenant rollouts with multi-tenancy.

---

## Day by day

### Day 1
- **HLD** [ ] URL shortener, redo (first attempt 6.5/10: fix per-month estimates, draw the redirect lookup)
- **Revise** [ ] M1 encapsulation, polymorphism, SOLID (`M01.Payments/SolidPrinciples/`) · [ ] M2 the 8 patterns + Repository/UoW; the 3 M2 open items

### Day 2
- **HLD** [ ] **Rate limiter**: token bucket vs. sliding window, Redis counters, multi-region limits, fail open vs. closed
- **Revise** [ ] M3 Parking Lot, Movie Ticket, Expense Sharing, ATM (redo one class diagram from memory) · [ ] M4 LRU, limiters, KV store with transactions · [ ] M5 the 6 hot topics + GC, Task vs. ValueTask, Options, EF tracking

### Day 3
- **HLD** [ ] Twitter / news feed, redo: fan-out on write vs. read, celebrities
- **Revise** [ ] M6 indexes, execution plans, isolation levels, replication, sharding, global IDs, tenant move; the M6 open items

### Day 4
- **HLD** [ ] **Distributed KV store / cache**: partitioning, replication, quorums, eviction
- **Revise** [ ] M7 storage engines, document modelling, Cosmos, search sync · [ ] M8 caching patterns, invalidation, stampede/hot keys, Redis down; the M8 open items

### Day 5
- **HLD** [ ] Payment system, redo: never charged twice end to end, ledger, reconciliation
- **Revise** [ ] M9–M10 queue vs. log, Kafka partitions/groups/offsets · [ ] M11 outbox + inbox + failure catalog · [ ] M12 Saga vs. 2PC; the messaging-track open items

### Day 6
- **HLD** [ ] Ticketmaster, redo: seat holds with TTL, waiting room, flash sale
- **Revise** [ ] M13 contention, deadlocks, blocking, distributed locks + fencing, timeouts/retries, breaker; the M13 open items

### Day 7
- **HLD** [ ] Notification system, redo: channels, preferences, retries, dedup, priority
- **Revise** [ ] M14 OAuth/PKCE, JWT, BFF, BOLA, API design, idempotency keys, pagination · [ ] M15 tracing, logs, metrics, testing; the M14–M15 open items

### Day 8
- **HLD** [ ] WhatsApp, redo: gateways + backplane, delivery receipts, offline catch-up
- **Revise** [ ] M16 framework, request path, building blocks, estimates, CAP/PACELC, SSE vs. WebSockets, SignalR at scale

### Day 9
- **HLD** [ ] Google Docs, redo: OT vs. CRDT, sessions, snapshots
- **Revise** [ ] M17 consistency models, quorums, consistent hashing, Raft, Bloom; the 4 skipped done-when questions · [ ] M18 contexts, aggregates, monolith vs. microservices, migrations; the skipped quick checks

### Day 10
- **HLD** [ ] **Tenant rollouts**: one change to 100k users on Azure; one schema change across 10k tenant DBs (expand/contract, waves, rollback)
- **Revise** [ ] M19 patterns 1–7 · [ ] M20 done-when questions · [ ] M21 multi-region, multi-tenancy, containers, K8s, Azure compute, delivery; the K8s gaps

### Day 11
- **HLD** [ ] **Top-K / ad-click aggregation**: stream windows, Count-Min Sketch, hot keys, late events
- **Revise** [ ] M22 RAG pipeline; retry Q1–Q3 · [ ] M23 tokens, context, TTFT vs. total, precision/recall

### Day 12
- **HLD** [ ] YouTube / Netflix, redo: upload with staged blocks, transcoding, CDN
- **Revise** [ ] M24 agents, workflows, memory, traces, eval example, MCP; the build 2 quick checks · [ ] M25 guardrails, security, router + semantic cache (walk `Phase4.Rag`, `Phase4.Agents`, `Phase4.ProductionAi`)

### Day 13
- **HLD** [ ] Uber, redo: location updates, geo index, matching
- **Revise** [ ] Spoken run of your saved answers in 002 (F1–F8) and 003 (D1–D8), timed · [ ] 004: B1 ⭐ trimmed, B3 ⭐ (new answer)

### Day 14
- **HLD** [ ] **Dropbox**: chunking, dedup, sync conflicts, metadata vs. blobs
- **Revise** [ ] The ⭐ questions not answered yet, Phase 5 loop: G1, G2 (005) · E1 (006) · C1 (007) · I1, I2 (009)

### Day 15
- **HLD** [ ] **Job scheduler**: scheduling, leases, at-least-once runs, retries, sharding the queue
- **Revise** [ ] 011: A1 ⭐ tell me about yourself (90 s, timed) · A2 ⭐ · A3 ⭐ · A7 ⭐ · [ ] 012: I pick 5 resume bullets and push with "why"

---

## Not in this plan (after day 15)
Not started yet, so there is nothing to revise: the non-⭐ behavioral questions in 004–011, docs 013–018, Phase 6 (M26, M27), and the Phase 7 mocks (CP1–CP7, M32).

---

## HLD scores
Rubric 1–4 per column. Redo cases: compare with the earlier attempt.

| Day | Case | Req. | Estimates | API | Architecture | Deep dives | Trade-offs | Notes |
|---|---|---|---|---|---|---|---|---|
| 1 | URL shortener (redo; was 6.5/10) | | | | | | | |
| 2 | Rate limiter | | | | | | | |
| 3 | Twitter (redo) | | | | | | | |
| 4 | Distributed KV / cache | | | | | | | |
| 5 | Payments (redo) | | | | | | | |
| 6 | Ticketmaster (redo) | | | | | | | |
| 7 | Notifications (redo) | | | | | | | |
| 8 | WhatsApp (redo) | | | | | | | |
| 9 | Google Docs (redo) | | | | | | | |
| 10 | Tenant rollouts | | | | | | | |
| 11 | Top-K | | | | | | | |
| 12 | YouTube (redo) | | | | | | | |
| 13 | Uber (redo) | | | | | | | |
| 14 | Dropbox | | | | | | | |
| 15 | Job scheduler | | | | | | | |

## Revision scores
Score 0–10 per module. Under 6 → one more recall round the next morning.

| Module | Day | Score | Notes |
|---|---|---|---|
| M1 | 1 | | |
| M2 | 1 | | |
| M3 | 2 | | |
| M4 | 2 | | |
| M5 | 2 | | |
| M6 | 3 | | |
| M7 | 4 | | |
| M8 | 4 | | |
| M9–M10 | 5 | | |
| M11 | 5 | | |
| M12 | 5 | | |
| M13 | 6 | | |
| M14 | 7 | | |
| M15 | 7 | | |
| M16 | 8 | | |
| M17 | 9 | | |
| M18 | 9 | | |
| M19 + M20 | 10 | | |
| M21 | 10 | | |
| M22 | 11 | | |
| M23 | 11 | | |
| M24 | 12 | | |
| M25 | 12 | | |
| Phase 5 (002–004) | 13 | | |
| Phase 5 (⭐ 005–009) | 14 | | |
| Phase 5 (011–012) | 15 | | |
