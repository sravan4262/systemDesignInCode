# Study plan: 15 days of practice, then 5 days of revision (2026-12-02 → 2026-12-21)

**Changed 2026-12-04 (learner):** revision moved after day 15 and cut to 5 days; a walkthrough of the agents code and building the vulnerability-triage agent added to days 8–15. Concurrency (M4) removed from this plan: learned in other sessions.
- **Days 1–15 (Dec 2–16):** practice. Days 1–2 also had revision. From day 3: LLD (35 min, days 2–7) → **AI block (60 min, days 8–15)** → HLD (55 min) → wrap up (10 min). About 1.5–3 hours.
- **Days 16–20 (Dec 17–21):** revision. Claude lists the day's topics, the learner picks detailed or high level for each, then one checkpoint (10 questions, 20 min). About 2–3 hours; can go over when a day needs it.

After this plan (learner, 2026-12-10): behavioral questions (Phase 5) first, then Phase 6 (AI coding), then Phase 7 (mocks) at the very end; see "After day 20" below.

## How each block works
- **1. Revision:** first Claude lists the day's topics (by module); the learner picks, per topic, **detailed** or **high level**; then go through them one topic at a time, using each README and its files.
- **2. Checkpoint (20 min):** one round after all the day's modules are revised. 10 short questions, notes closed, mixed across those modules ("done when" + open questions in PROGRESS.md + CP2 weak list). Graded /10 per module on overall reasoning, like a human interviewer, not on small details; fix the README for anything wrong. Under 6/10 = a 5-minute retry the next day.
- **3. LLD (35 min):** problem statement only → clarify → requirements → entities → service signatures → main flow and concurrency. Then compare with the M3 README. Design only.
- **AI block (60 min):** walk through `Phase4.Agents` (read the code, explain each piece back, 2–3 questions), then build the vulnerability-triage agent (below).
- **4. HLD (45 min design + 10 min review):** prompt only, you drive: FRs → NFRs → short capacity table → API → high-level design → deep dives → failures. Redo = from memory, then compare with the saved doc and diagram. New = save in `m20-hld-cases-2/designs/`.

## Schedule
### Days 1–15: LLD + AI + HLD
HLDs go in case order. Days 1–2 also had revision (done).

| Day | Date | Revise | Checkpoint | LLD | AI | HLD |
|---|---|---|---|---|---|---|
| 1 | Wed 12-02 | M1 (25), M2 (50) | 10 questions | — | — | URL shortener (case 1) |
| 2 | Thu 12-03 | M5 (45) | 10 questions | **Parking Lot** | — | WhatsApp (case 2) |
| 3 | Fri 12-04 | — | — | **Movie Ticket Booking** | — | (Twitter moved to day 4) |
| 4 | Sat 12-05 (holiday) | — | — | **Notification Service** | — | Twitter / news feed (case 3) + YouTube / Netflix (case 4) |
| 5 | Sun 12-06 | — | — | ~~Expense Sharing~~ (on hold, learner 2026-12-07) | — | Uber (case 5) |
| 6 | Mon 12-07 | — | — | **ATM** | — | Ticketmaster (case 6) |
| 7 | Tue 12-08 | — | — | **Hotel Room Booking** | — | Payment system (case 7) |
| 8 | Wed 12-09 | — | — | — | A1 agents code: support loop + workflow | Notification system (case 8) |
| 9 | Thu 12-10 | — | — | — | A2 agents code: multi-agent + memory | Top-K / ad clicks (case 9, new) |
| 10 | Fri 12-11 | — | — | — | A3 agents code: traces, eval, MCP | Dropbox (case 10, new) |
| 11 | Sat 12-12 | — | — | — | V1 vuln agent: design | Google Docs (case 11) |
| 12 | Sun 12-13 | — | — | — | V2 vuln agent: tagged path + Jira | AI chat over company docs (case 12) |
| 13 | Mon 12-14 | — | — | — | V3 vuln agent: AI for untagged + review queue | Tenant rollouts (new, M19 S8–S9) |
| 14 | Tue 12-15 | — | — | — | V4 vuln agent: daily run, traces, failures | Job scheduler (M20) |
| 15 | Wed 12-16 | — | — | — | V5 vuln agent: eval + security | Hybrid router (M25) |

### Days 16–20: revision
**2–3 hours a day**, going over when a day needs it. Each day starts with the topic list; you choose detailed or high level per topic (pick high level where you're already strong).

| Day | Date | Revise | Checkpoint |
|---|---|---|---|
| 16 | Thu 12-17 | M6, M7, M8, M9, M10 | 10 questions |
| 17 | Fri 12-18 | M11, M12, M13, M14, M15 | 10 questions |
| 18 | Sat 12-19 | M16, M17, M18, M19 patterns, M20 | 10 questions |
| 19 | Sun 12-20 | M21, M22 + `Phase4.Rag`, M23, M25 + `Phase4.ProductionAi` (M24 is covered by A1–A3) | 10 questions |
| 20 | Mon 12-21 | Phase 5: `behavioral.md` 001–018 | 10 questions |

## AI agents (days 8–15)
### Walkthrough of `Phase4.Agents` (days 8–10)
- [ ] **A1 (day 8):** `Support/` (agent loop, tools, approval gate, refund policy) and `Workflow/`; agent vs. workflow
- [ ] **A2 (day 9):** `MultiAgent/` (orchestrator, workers, case tools) and `Memory/` (context builder, stores)
- [ ] **A3 (day 10):** `Traces/`, `Evals/` (golden cases, trials, gate), `Mcp/`; the unanswered build 2 quick checks

### Build: vulnerability-triage agent (days 11–15)
The agent from my resume (ST6 / I7 in `behavioral.md` section 009), rebuilt with **made-up sample data**, no real employer data. New project `modules/phase-4-ai/src/Phase4.VulnTriage`: code only, simple, with test cases discussed after each piece.
- [ ] **V1 Design (day 11):** requirements; why it's mostly a workflow with one AI step; data model (vulnerabilities, resources, tags, team mappings, tickets, review queue); the daily flow
- [ ] **V2 Tagged path + Jira (day 12):** vulnerabilities past their due date → tag gives the team → Jira ticket through an `IJiraClient` (fake by default) → never two tickets for one vulnerability
- [ ] **V3 Untagged path (day 13):** the model gets the resource, subscription and naming mappings → structured output (team, confidence, reason) → code rules + threshold → ticket, or the human review queue
- [ ] **V4 Daily run + failures (day 14):** scheduled run, traces (tokens, cost, decisions), Jira down, model timeout, safe re-runs
- [ ] **V5 Eval + security (day 15):** labelled sample → agreement rate and a pass/fail gate; prompt injection through resource names; least-privilege Jira token. Gives you real numbers for the I7 answer.

## What to revise, by folder
### Phase 1
- [x] **M1** (day 1): README; `SolidPrinciples/`: encapsulation, SRP, OCP, LSP, ISP, DIP
- [x] **M2** (day 1; checkpoint dropped by choice): README; `DesignPatterns/`: Strategy, Factory, Builder, Singleton, Adapter, Observer, Command, Chain of Responsibility, State, Repository/UoW. Open items: Q3, Q5, Q10
- [ ] **M3**, one problem per session:
  - [x] Parking Lot (day 2): `ParkingLotDesign.cs`; allocation race, double exit
  - [ ] Movie Ticket (day 3): ShowSeat, atomic hold (Ticketmaster HLD is day 6)
  - [ ] ~~Expense Sharing (day 5)~~: on hold for this plan (learner, 2026-12-07)
  - [x] ATM (day 6, 6.5/10): State pattern (revisit from M2, with its quick check), authorize → dispense → confirm; finish the skipped services
  - [x] Hotel Booking (day 7, 6/10): RoomInventory per night, all nights or none
  - [ ] Notification Service (day 4): only clarified so far; finish the design; compare with the notification HLD (day 8)
- **M4** concurrency: not in this plan (learned in other sessions)
- [x] **M5** (day 2): README; `M05.Api`, `M05.Runtime`. The 6 hot topics, then a first pass on GC, ValueTask, Options, EF tracking

### Phase 2 (also use `phase-7-mocks/checkpoints/CP2-mock.md` as the weak list)
- [ ] **M6** (day 16): README; `sharding-request-flow.md`; `HashShardRouting`, `ReadWriteRouting`, `ShardRouting`, `ShardedApi`, `TenantMove`
- [ ] **M7** (day 16): storage engines, document modelling, Cosmos, Cassandra, search sync
- [ ] **M8** (day 16): caching patterns, invalidation, stampede, hot keys, Redis down
- [ ] **M9** (day 16): queue vs. pub/sub, exchanges, acks, ordering, DLQ
- [ ] **M10** (day 16): partitions, groups, offsets, acks/ISR, exactly-once scope
- [ ] **M11** (day 17): `Outbox.cs`, `Inbox.cs`, failure catalog
- [ ] **M12** (day 17): Saga vs. 2PC, choreography vs. orchestration, compensation
- [ ] **M13** (day 17): `BucketedInventory.cs`, `Resilience.cs`; deadlocks, fencing, retries, breaker order
- [ ] **M14** (day 17): `Bola.cs`, `IdempotencyMiddleware.cs`; OAuth/PKCE, JWT, BFF, pagination
- [ ] **M15** (day 17): `Tracing.cs`; logs, metrics, testing

### Phase 3
- [ ] **M16** (day 18): README; `amazon-request-flow`, `capacity-per-layer-azure`, `request-path-azure`, `snapshare-sizing`
- [ ] **M17** (day 18): `ConsistentHashing.cs`; consistency, quorums, Raft, Bloom; the 4 unanswered done-when questions
- [ ] **M18** (day 18): contexts, aggregates, architecture styles, migrations; skipped checks
- [ ] **M19** (day 18): patterns 1–7; its 9 saved cases are the daily HLDs
- [ ] **M20** (day 18): the 4 done-when questions; `job-scheduler` is the day 14 HLD
- [ ] **M21** (day 19): multi-region, multi-tenancy, containers, K8s gaps, compute, delivery, trade-offs

### Phase 4
- [ ] **M22** (day 19): README, `OrderChatController`; retry Q1–Q3; `Phase4.Rag`: Ingestion, Query, Controllers
- [ ] **M23** (day 19): TTFT vs. total time, precision/recall
- [ ] **M24** (walkthrough A1–A3, days 8–10): `Phase4.Agents`: Support, Workflow, MultiAgent, Memory, Domain, Traces, Evals, Mcp; unanswered build 2 checks
- [ ] **M25** (day 19): `Phase4.ProductionAi`: Guardrails, Security, CostLatency; `guardrails-checklist`, `security-checklist`; `ai-chat-company-docs` is the day 12 HLD and `hybrid-router` the day 15 HLD

### Phase 5 (`modules/phase-5-behavioral-resume/behavioral.md`; numbers are its sections)
- [ ] **001–004** (day 20): start here, growth, conflict, ownership: say each saved answer aloud; B1 under 3 min
- [ ] **005–009** (day 20): execution, influence, ambiguity, customer, AI: saved answers aloud; outline the untold ⭐ stories G1, E1, C1; fix I2 (specific miss)
- [ ] **010–011** (day 20): process and openers; A7, then draft A1, A2, A3
- [ ] **012–014** (day 20): weakest resume lines, then outline both deep dives; list what is still ❓
- [ ] **015–018** (day 20): read leveling, resume rewrite, job search, negotiation; list the to-dos

## If you run short
Days 1–15: never drop the HLD. Days 16–20: never drop the checkpoint; shorten the re-reading instead (take the checkpoint first, then read only what you missed).

## After day 20: Phases 5, 6 and 7
I start these once the revision days are finished, in this order (learner, 2026-12-10):
1. **Phase 5, behavioral questions** (remaining docs, same question loop)
   - [ ] **012** resume deep dive (UPMC → Accenture → Projects → Skills), **013** + **014** deep dives
   - [ ] **015** leveling, **016** resume rewrite, **017** job search, **018** negotiation (reference)
   - [ ] **A1** "tell me about yourself" last
   - [ ] **Technical questions** (`technical.md`): rehearse "The 15 to rehearse first", then the ⭐ questions per area
2. **Phase 6, AI coding**
   - [ ] **M26:** AI-assisted coding, code review (three timed drills), code comprehension
   - [ ] **M27:** agentic tickets, two live-debugging drills
3. **Phase 7, mocks** (at the very end)
   - [ ] **CP1** LLD & .NET
   - [ ] **CP2** distributed systems: retry round
   - [ ] **CP3** HLD
   - [ ] **CP4** AI design
   - [ ] **CP5** AI coding
   - [ ] **CP6** behavioral
   - [ ] **CP7** recruiter screen
   - [ ] **M32** final mock interviews

**Other leftovers:** the unstudied M3 plan problems (Elevator and the additional classics).

`capstone/` and `notes/` contain only a README and `tools/` holds diagram scripts, so there is nothing to revise there.

## Scores (fill in as you go)
| Day | Checkpoint /10 per module | LLD /10 | HLD /10 | Retry next day |
|---|---|---|---|---|
| 1 | M1: 8 · M2: not answered | — | URL shortener: 7 (trade-offs only; design self-practiced) | regions: 6.5, redo data loss vs. failed write, sync replication |
| 2 | M5: 6.5 | Parking Lot: 7 | WhatsApp: self-assessed as good, not scored | DbContext in singletons/parallel; EF concurrent edits |
| 3 | — | Movie Ticket: 6 | Twitter moved to day 4 | check + act in one lock; caller's payment key |
| 4 | — | Notification Service: 6.5 (batch fan-out, per-delivery dedup key, outbox; batch handler flow not written) | Twitter: 7 · YouTube: 7 | API: user from token, client never sends counters/amounts; feed holds IDs only |
| 5 | — | Expense Sharing: on hold | Uber: 7.5 (stadium pickup open) | Redis hash tag per split region; push needs an active sender, not a cache |
| 6 | — | ATM: 6.5 | Ticketmaster: 7 (waiting room, outbox payment; multi-seat atomic op + late payment open) | hold → dispense → confirm, reverse on jam; Guid from the caller; machine picks the notes |
| 7 | — | Hotel Booking: 6 (reserve marks without checking; no dates in search) | Payment system: 6.5 (key to provider, InProgress first, async payout; unknown/timeout, outbox, ledger, batch payout open) | check + act in one lock; caller key; server computes amount; seen key → return saved result |
| 8 | | | | |
| 9 | | | | |
| 10 | | | | |
| 11 | | | | |
| 12 | | | | |
| 13 | | | | |
| 14 | | | | |
| 15 | | | | |
| 16 | | — | — | |
| 17 | | — | — | |
| 18 | | — | — | |
| 19 | | — | — | |
| 20 | | — | — | |
