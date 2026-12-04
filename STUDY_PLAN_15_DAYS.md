# 15-day revision plan: one HLD a day + Phases 1–5 (2026-12-02 → 2026-12-16)

About 2½–3 hours a day. **Order, every day:** 1. revision of all the day's modules → 2. one checkpoint (10 questions, 20 min) → 3. LLD, if the day has one (35 min) → 4. HLD (55 min) → wrap up (10 min).
Phase 6 (AI coding) and Phase 7 (mocks) start once this plan is finished; see "After day 15" below.

## How each block works
- **1. Revision:** finish all the day's modules, going through each README and its files one topic at a time.
- **2. Checkpoint (20 min):** one round after all the day's modules are revised. 10 short questions, notes closed, mixed across those modules ("done when" + open questions in PROGRESS.md + CP2 weak list). Graded /10 per module on overall reasoning, like a human interviewer, not on small details; fix the README for anything wrong. Under 6/10 = a 5-minute retry the next day.
- **3. LLD (35 min):** problem statement only → clarify → requirements → entities → service signatures → main flow and concurrency. Then compare with the M3 README. Design only.
- **4. HLD (45 min design + 10 min review):** prompt only, you drive: FRs → NFRs → short capacity table → API → high-level design → deep dives → failures. Redo = from memory, then compare with the saved doc and diagram. New = save in `m20-hld-cases-2/designs/`.

## Schedule
Revision minutes include 10 of the checkpoint's 20 minutes; the other 10 are extra. Work left to right. HLDs go in case order.

| Day | Date | 1. Revise (minutes) | 2. Checkpoint | 3. LLD | 4. HLD |
|---|---|---|---|---|---|
| 1 | Wed 12-02 | M1 (25), M2 (50) | 10 questions | — | URL shortener (case 1) |
| 2 | Thu 12-03 | M5 (45) | 10 questions | **Parking Lot** | WhatsApp (case 2) |
| 3 | Fri 12-04 | M6 (60) | 10 questions | **Movie Ticket Booking** | Twitter / news feed (case 3) |
| 4 | Sat 12-05 | M4 coding problems (45), M7 (40) | 10 questions | — | YouTube / Netflix (case 4) |
| 5 | Sun 12-06 | M8 (40), M9 (20) | 10 questions | **Expense Sharing** | Uber (case 5) |
| 6 | Mon 12-07 | M10 (25), M11 (35) | 10 questions | **ATM** | Ticketmaster (case 6) |
| 7 | Tue 12-08 | M12 (20), M13 (40) | 10 questions | **Hotel Room Booking** | Payment system (case 7) |
| 8 | Wed 12-09 | M14 (45), M15 (40) | 10 questions | — | Notification system (case 8) |
| 9 | Thu 12-10 | M16 (55) | 10 questions | **Notification Service** | Top-K / ad clicks (case 9, new) |
| 10 | Fri 12-11 | M17 (45), M18 (40) | 10 questions | — | Dropbox (case 10, new) |
| 11 | Sat 12-12 | M19 patterns (35), M20 (10), M21 (45) | 10 questions | — | Google Docs (case 11) |
| 12 | Sun 12-13 | M22 (40), `Phase4.Rag` (25), M23 (25) | 10 questions | — | AI chat over company docs (case 12) |
| 13 | Mon 12-14 | M24 + `Phase4.Agents` (50), M25 + `Phase4.ProductionAi` (45) | 10 questions | — | Tenant rollouts (new, M19 S8–S9) |
| 14 | Tue 12-15 | Phase 5: 001–009 (90) | 10 questions | — | Job scheduler (M20) |
| 15 | Wed 12-16 | Phase 5: 010–018 (90) | 10 questions | — | Hybrid router (M25) |

## What to revise, by folder
### Phase 1
- [x] **M1** (day 1): README; `SolidPrinciples/`: encapsulation, SRP, OCP, LSP, ISP, DIP
- [x] **M2** (day 1; checkpoint dropped by choice): README; `DesignPatterns/`: Strategy, Factory, Builder, Singleton, Adapter, Observer, Command, Chain of Responsibility, State, Repository/UoW. Open items: Q3, Q5, Q10
- [ ] **M3**, one problem per session:
  - [x] Parking Lot (day 2): `ParkingLotDesign.cs`; allocation race, double exit
  - [ ] Movie Ticket (day 3): ShowSeat, atomic hold (Ticketmaster HLD is day 6)
  - [ ] Expense Sharing (day 5): split strategies, pair balances, rounding
  - [ ] ATM (day 6): State pattern (revisit from M2, with its quick check), authorize → dispense → confirm; finish the skipped services
  - [ ] Hotel Booking (day 7): RoomInventory per night, all nights or none
  - [ ] Notification Service (day 9): only clarified so far; finish the design; compare with the notification HLD (day 8)
- [ ] **M4** (day 4): README; `LruCache`, `TokenBucketRateLimiter`, `SlidingWindowRateLimiter`, `KeyValueStore`, `Primitives/`; Channels and logger concepts
- [x] **M5** (day 2): README; `M05.Api`, `M05.Runtime`. The 6 hot topics, then a first pass on GC, ValueTask, Options, EF tracking

### Phase 2 (also use `phase-7-mocks/checkpoints/CP2-mock.md` as the weak list)
- [ ] **M6** (day 3): README; `sharding-request-flow.md`; `HashShardRouting`, `ReadWriteRouting`, `ShardRouting`, `ShardedApi`, `TenantMove`
- [ ] **M7** (day 4): storage engines, document modelling, Cosmos, Cassandra, search sync
- [ ] **M8** (day 5): caching patterns, invalidation, stampede, hot keys, Redis down
- [ ] **M9** (day 5): queue vs. pub/sub, exchanges, acks, ordering, DLQ
- [ ] **M10** (day 6): partitions, groups, offsets, acks/ISR, exactly-once scope
- [ ] **M11** (day 6): `Outbox.cs`, `Inbox.cs`, failure catalog
- [ ] **M12** (day 7): Saga vs. 2PC, choreography vs. orchestration, compensation
- [ ] **M13** (day 7): `BucketedInventory.cs`, `Resilience.cs`; deadlocks, fencing, retries, breaker order
- [ ] **M14** (day 8): `Bola.cs`, `IdempotencyMiddleware.cs`; OAuth/PKCE, JWT, BFF, pagination
- [ ] **M15** (day 8): `Tracing.cs`; logs, metrics, testing

### Phase 3
- [ ] **M16** (day 9): README; `amazon-request-flow`, `capacity-per-layer-azure`, `request-path-azure`, `snapshare-sizing`
- [ ] **M17** (day 10): `ConsistentHashing.cs`; consistency, quorums, Raft, Bloom; the 4 unanswered done-when questions
- [ ] **M18** (day 10): contexts, aggregates, architecture styles, migrations; skipped checks
- [ ] **M19** (day 11): patterns 1–7; its 9 saved cases are the daily HLDs
- [ ] **M20** (day 11): the 4 done-when questions; `job-scheduler` is the day 14 HLD
- [ ] **M21** (day 11): multi-region, multi-tenancy, containers, K8s gaps, compute, delivery, trade-offs

### Phase 4
- [ ] **M22** (day 12): README, `OrderChatController`; retry Q1–Q3; `Phase4.Rag`: Ingestion, Query, Controllers
- [ ] **M23** (day 12): TTFT vs. total time, precision/recall
- [ ] **M24** (day 13): `Phase4.Agents`: Support, Workflow, MultiAgent, Memory, Domain, Traces, Evals, Mcp; unanswered build 2 checks
- [ ] **M25** (day 13): `Phase4.ProductionAi`: Guardrails, Security, CostLatency; `guardrails-checklist`, `security-checklist`; `ai-chat-company-docs` is the day 12 HLD and `hybrid-router` the day 15 HLD

### Phase 5
- [ ] **001–004** (day 14): start here, growth, conflict, ownership: say each saved answer aloud; B1 under 3 min
- [ ] **005–009** (day 14): execution, influence, ambiguity, customer, AI: saved answers aloud; outline the untold ⭐ stories G1, E1, C1; fix I2 (specific miss)
- [ ] **010–011** (day 15): process and openers; A7, then draft A1, A2, A3
- [ ] **012–014** (day 15): weakest resume lines, then outline both deep dives; list what is still ❓
- [ ] **015–018** (day 15): read leveling, resume rewrite, job search, negotiation; list the to-dos

## If you run short
Never drop the HLD or the checkpoint. Shorten the re-reading: take the checkpoint first, then read only what you missed. Stop revision at its time limit so the HLD still gets its full 55 minutes.

## After day 15: Phases 6 and 7
I start these once the 15-day plan is finished, in this order:
1. **Phase 6, AI coding**
   - [ ] **M26:** AI-assisted coding, code review (three timed drills), code comprehension
   - [ ] **M27:** agentic tickets, two live-debugging drills
2. **Phase 7, mocks**
   - [ ] **CP1** LLD & .NET
   - [ ] **CP2** distributed systems: retry round
   - [ ] **CP3** HLD
   - [ ] **CP4** AI design
   - [ ] **CP5** AI coding
   - [ ] **CP6** behavioral
   - [ ] **CP7** recruiter screen
   - [ ] **M32** final mock interviews

**Other leftovers:** the 012–014 write-ups, the resume rewrite, and the unstudied M3 plan problems (Elevator and the additional classics).

`capstone/` and `notes/` contain only a README and `tools/` holds diagram scripts, so there is nothing to revise there.

## Scores (fill in as you go)
| Day | Checkpoint /10 per module | LLD /10 | HLD /10 | Retry next day |
|---|---|---|---|---|
| 1 | M1: 8 · M2: not answered | — | URL shortener: 7 (trade-offs only; design self-practiced) | regions: 6.5, redo data loss vs. failed write, sync replication |
| 2 | M5: 6.5 | Parking Lot: 7 | WhatsApp: self-assessed as good, not scored | DbContext in singletons/parallel; EF concurrent edits |
| 3 | | | | |
| 4 | | | | |
| 5 | | | | |
| 6 | | | | |
| 7 | | | | |
| 8 | | | | |
| 9 | | | | |
| 10 | | | | |
| 11 | | | | |
| 12 | | | | |
| 13 | | | | |
| 14 | | | | |
| 15 | | | | |
