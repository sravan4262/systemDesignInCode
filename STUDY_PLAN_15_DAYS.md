# Study plan: 15 days of practice, then 5 days of revision (2026-12-02 → 2026-12-21)

**Changed 2026-12-04 (learner):** revision moved after day 15 and cut to 5 days; a walkthrough of the agents code and building the vulnerability-triage agent added to days 8–15. Concurrency (M4) removed from this plan: learned in other sessions.

**Changed 2026-12-11 (learner):** the AI block is now days 8–12 walking through all three Phase 4 projects (`Phase4.Agents`, `Phase4.Rag`, `Phase4.ProductionAi`), one group of controllers a day, then day 13 as a buffer and days 14–15 for the vulnerability-triage agent (cut from 5 days to 2). Revision (days 16–19) covers Phases 1–3 concepts only; Phase 4 is covered by the walkthrough.

**Changed 2026-12-11 (learner, later):** day 8 is a rest day. The Notification system and Top-K HLDs are merged into day 9. The AI buffer is removed, so the walkthrough is now days 9–13 and the vulnerability-triage agent stays on days 14–15.

**Progress 2026-12-25 (learner):** day 16 revision skipped (learner felt good on Phase 1; no checkpoint). Day 17: M6 revised in depth → `m06-databases-sharding/replication-and-sharding.md` (9 sections) + `hash-sharding-guide.md` (naive / buckets / consistent hashing; `ConsistentHashRing` added to `HashShardRouting.cs`, 4→5 shards moved 79.8% / 19.8% / 20.5%); M7 skipped; M8 → `m08-redis-caching/redis-caching-guide.md`. **M9–M12 skipped by the learner. Next session starts at M13** (then M14, M15 → Designed to Scale lessons for days 17–18 → one Phase 2 checkpoint), then day 19 = Phase 3.

**Changed 2026-12-23 (learner):** days 16–20 revise Phases 1–4, one phase a day (Phase 2 gets two): day 16 = Phase 1, days 17–18 = Phase 2, day 19 = Phase 3, day 20 = Phase 4. Each day: revise → Designed to Scale lessons → checkpoint. Phase 5 (behavioral) moves to after day 20. Days 16–20 now run Dec 23–27.
- **Days 1–15 (Dec 2–16):** practice. Days 1–2 also had revision. From day 3: LLD (35 min, days 2–7) → **AI block (60 min, days 9–15)** → HLD (55 min) → wrap up (10 min). About 1.5–3 hours.
- **Days 16–20 (Dec 23–27):** revision of Phases 1–4. Claude lists the day's topics, the learner picks detailed or high level for each → the matching Designed to Scale lessons, for visuals → one checkpoint (10 questions, 20 min). About 3+ hours; can go over when a day needs it.

After this plan (learner, 2026-12-10): behavioral questions (Phase 5, moved out of day 20 on 2026-12-23) first, then Phase 6 (AI coding), then Phase 7 (mocks) at the very end; see "After day 20" below.

## How each block works
- **1. Revision:** first Claude lists the day's topics (by module); the learner picks, per topic, **detailed** or **high level**; then go through them one topic at a time, using each README and its files.
- **2. Checkpoint (20 min):** one round after all the day's modules are revised. 10 short questions, notes closed, mixed across those modules ("done when" + open questions in PROGRESS.md + CP2 weak list). Graded /10 per module on overall reasoning, like a human interviewer, not on small details; fix the README for anything wrong. Under 6/10 = a 5-minute retry the next day.
- **3. LLD (35 min):** problem statement only → clarify → requirements → entities → service signatures → main flow and concurrency. Then compare with the M3 README. Design only.
- **AI block (60 min):** walk through the Phase 4 code one controller group at a time: each endpoint, then the classes behind it (read the code, explain each piece back, 2–3 questions). Then build the vulnerability-triage agent (below).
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
| 8 | Wed 12-09 | — | — | — | **Rest day** | **Rest day** |
| 9 | Thu 12-10 | — | — | — | A1 Agents: Support + Tickets (agent vs. workflow) | Notification system (case 8) + Top-K / ad clicks (case 9, new) |
| 10 | Fri 12-11 | — | — | — | A2 Agents: MultiAgent + Case + Memory | Dropbox (case 10, new) |
| 11 | Sat 12-12 | — | — | — | A3 Agents: Traces + Evals + MCP | Google Docs (case 11) |
| 12 | Sun 12-13 | — | — | — | R1 Rag: Documents + Ask | AI chat over company docs (case 12) |
| 13 | Mon 12-14 | — | — | — | P1 ProductionAi: Guardrails + Security + Cost | Tenant rollouts (new, M19 S8–S9) |
| 14 | Tue 12-15 | — | — | — | V1 vuln agent: design + tagged path + Jira | Job scheduler (M20) |
| 15 | Wed 12-16 | — | — | — | V2 vuln agent: untagged AI path + daily run | ~~Hybrid router (M25)~~ (skipped, learner 2026-12-21) |

### Days 16–20: revision of Phases 1–4
**3+ hours a day**, going over when a day needs it. Order each day: **revise** (topic list first; you choose detailed or high level per topic) → **website** lessons, for a visual take on what you just revised → **checkpoint**. Weak spots from PROGRESS.md are folded into the revision.

| Day | Date | Revise | Weak spots | Then on the website | Checkpoint |
|---|---|---|---|---|---|
| 16 | Wed 12-23 | **Phase 1:** M1, M2, M3, M5 (SOLID, patterns, LLD approach, async, DI, GC, EF) | M2 open items Q3, Q5, Q10 | 09 Whole Systems: HLD & LLD | 10 questions |
| 17 | Thu 12-24 | **Phase 2:** M6, M7, M8, M9, M10 | CP2 retry list | 03 Data: SQL vs NoSQL, Indexes, Storage Engines, Replication, Sharding · 02 Scaling: Caching, Content Delivery · 04 Communication: Message Queues, Pub/Sub & Events · 06 Architecture: Batch & Stream Processing | 10 questions |
| 18 | Fri 12-25 | **Phase 2:** M11, M12, M13, M14, M15 | CP2 retry list; job scheduler gaps (lease, poller dies between publish and update) | 06 Architecture: Sagas & Distributed Tx · 03 Data: Transactions & Isolation · 05 Reliability: Timeouts & Retries, Rate Limiting, Observability · 07 Security: Authentication, Authorization, Encryption & Secrets · 04 Communication: REST, RPC & GraphQL · 08 Shipping: Testing | 10 questions |
| 19 | Sat 12-26 | **Phase 3:** M16, M17, M18, M19 patterns, M20, M21 | M17's 4 unanswered done-when questions | 01 Foundations: How a Request Travels, Latency & Throughput, Napkin Math · 02 Scaling: Vertical vs Horizontal, Load Balancing, Stateless Services · 03 Data: Consistent Hashing, Unique IDs at Scale, CAP & Consistency, Consensus & Leaders, Files & Media · 06 Architecture: Monolith vs Microservices, Service Discovery · 04 Communication: Real-time Updates · 05 Reliability: Redundancy & Failover · 08 Shipping: CI/CD & Deployments · 09 Whole Systems: URL Shortener, News Feed, Chat System | 10 questions |
| 20 | Sun 12-27 | **Phase 4:** M22, M23, M24, M25 + the triage design | Triage quick checks; M22 retry Q1–Q3; TTFT vs. total time; precision/recall | — (none mapped) | 10 questions |

Day 19 is the heaviest: if it runs long, finish its website lessons on day 20.

**Website (learner, 2026-12-15):** after each day's revision, go through the matching lessons of [Designed to Scale](https://designed-to-scale.vercel.app/#/request-lifecycle/1), an interactive course with animated diagrams. Lesson URLs are `#/<lesson-id>/1`.

## AI block (days 9–15)
### Walkthrough of the Phase 4 code, one controller group a day (days 9–13)
For each endpoint: the controller, then the classes behind it. Explain each piece back, then 2–3 questions.
- [ ] **A1 (day 9) `Phase4.Agents`, single agent vs. workflow (M24):** `SupportController` → `Support/` (AgentLoop, SupportTools, ApprovalGate, RefundPolicy) + `Domain/OrderStore`; `TicketsController` → `Workflow/TicketWorkflow`; `Program.cs` wiring. When an agent, when a workflow
- [ ] **A2 (day 10) `Phase4.Agents`, multi-agent + memory (M24):** `MultiAgentSupportController` and `CaseAgentController` → `MultiAgent/` (Orchestrator, Workers, CaseTools, PolicyTools) + `Domain/CaseStore`; `MemorySupportController` → `Memory/` (ContextBuilder, ConversationStore, MemoryStore, MemoryTools)
- [ ] **A3 (day 11) `Phase4.Agents`, traces, evals, MCP (M24):** `TracesController` → `Traces/` (AgentTrace, AgentTraceStore); `EvalsController` → `Evals/` (GoldenCases, EvalRunner, InMemoryOrderStore); `McpClientController` + `Mcp/McpOrderTools`; the unanswered build 2 quick checks
- [ ] **R1 (day 12) `Phase4.Rag` (M22–M23):** `DocumentsController` → `Ingestion/` (Chunker, ChunkStore, EmbeddingVersions, EmbeddingBackfill); `AskController` → `Query/` (HybridSearch, Reranker, PromptBuilder, CitationChecker, RagTrace, TraceStore); M22 retry Q1–Q3; TTFT vs. total time, precision/recall
- [ ] **P1 (day 13) `Phase4.ProductionAi` (M25):** `GuardrailsController` → `Guardrails/` (GuardrailPipeline, Moderation, PiiRedaction, GuardResult); `SecurityController` → `Security/` (ExfiltrationGuard, SecurityTools, SecurityData); `CostController` → `CostLatency/` (ModelRouter, SemanticCache, Embedders); `guardrails-checklist`, `security-checklist`

### Build: vulnerability-triage agent (days 14–15)
The agent from my resume (ST6 / I7 in `behavioral.md` section 009), rebuilt with **made-up sample data**, no real employer data. New project `modules/phase-4-ai/src/Phase4.VulnTriage`: code only, simple, with test cases discussed after each piece.
- [ ] **V1 Design + tagged path (day 14):** requirements; why it's mostly a workflow with one AI step; data model (vulnerabilities, resources, tags, team mappings, tickets, review queue); the daily flow. Then vulnerabilities past their due date → tag gives the team → Jira ticket through an `IJiraClient` (fake by default) → never two tickets for one vulnerability
- [ ] **V2 Untagged path + daily run (day 15):** the model gets the resource, subscription and naming mappings → structured output (team, confidence, reason) → code rules + threshold → ticket, or the human review queue. Scheduled run with traces (tokens, cost, decisions); Jira down, model timeout, safe re-runs
- **If time is left (otherwise after day 20):** eval on a labelled sample (agreement rate, pass/fail gate), prompt injection through resource names, a least-privilege Jira token. Gives real numbers for the I7 answer.

## What to revise, by folder
### Phase 1
- [ ] **M1** (day 1, again day 16): README; `SolidPrinciples/`: encapsulation, SRP, OCP, LSP, ISP, DIP
- [ ] **M2** (day 1, again day 16; checkpoint dropped by choice): README; `DesignPatterns/`: Strategy, Factory, Builder, Singleton, Adapter, Observer, Command, Chain of Responsibility, State, Repository/UoW. Open items: Q3, Q5, Q10
- [ ] **M3** (day 16: the LLD approach + the problems below), one problem per session:
  - [x] Parking Lot (day 2): `ParkingLotDesign.cs`; allocation race, double exit
  - [ ] Movie Ticket (day 3): ShowSeat, atomic hold (Ticketmaster HLD is day 6)
  - [ ] ~~Expense Sharing (day 5)~~: on hold for this plan (learner, 2026-12-07)
  - [x] ATM (day 6, 6.5/10): State pattern (revisit from M2, with its quick check), authorize → dispense → confirm; finish the skipped services
  - [x] Hotel Booking (day 7, 6/10): RoomInventory per night, all nights or none
  - [ ] Notification Service (day 4): only clarified so far; finish the design; compare with the notification HLD (day 9)
- **M4** concurrency: not in this plan (learned in other sessions)
- [ ] **M5** (day 2, again day 16): README; `M05.Api`, `M05.Runtime`. The 6 hot topics, then a first pass on GC, ValueTask, Options, EF tracking

### Phase 2 (also use `phase-7-mocks/checkpoints/CP2-mock.md` as the weak list)
- [x] **M6** (day 17, done 12-25: replication + hash sharding guides): README; `sharding-request-flow.md`; `HashShardRouting`, `ReadWriteRouting`, `ShardRouting`, `ShardedApi`, `TenantMove`
- [ ] **M7** (day 17, skipped by the learner): storage engines, document modelling, Cosmos, Cassandra, search sync
- [x] **M8** (day 17, done 12-25: `redis-caching-guide.md`): caching patterns, invalidation, stampede, hot keys, Redis down
- [ ] **M9** (day 17, skipped by the learner): queue vs. pub/sub, exchanges, acks, ordering, DLQ
- [ ] **M10** (day 17, skipped by the learner): partitions, groups, offsets, acks/ISR, exactly-once scope
- [ ] **M11** (day 18, skipped by the learner): `Outbox.cs`, `Inbox.cs`, failure catalog
- [ ] **M12** (day 18, skipped by the learner): Saga vs. 2PC, choreography vs. orchestration, compensation
- [ ] **M13** (day 18, **next: start here**): `BucketedInventory.cs`, `Resilience.cs`; deadlocks, fencing, retries, breaker order
- [ ] **M14** (day 18): `Bola.cs`, `IdempotencyMiddleware.cs`; OAuth/PKCE, JWT, BFF, pagination
- [ ] **M15** (day 18): `Tracing.cs`; logs, metrics, testing

### Phase 3
- [ ] **M16** (day 19): README; `amazon-request-flow`, `capacity-per-layer-azure`, `request-path-azure`, `snapshare-sizing`
- [ ] **M17** (day 19): `ConsistentHashing.cs`; consistency, quorums, Raft, Bloom; the 4 unanswered done-when questions
- [ ] **M18** (day 19): contexts, aggregates, architecture styles, migrations; skipped checks
- [ ] **M19** (day 19): patterns 1–7; its 9 saved cases are the daily HLDs
- [ ] **M20** (day 19): the 4 done-when questions; `job-scheduler` is the day 14 HLD
- [ ] **M21** (day 19): multi-region, multi-tenancy, containers, K8s gaps, compute, delivery, trade-offs

### Phase 4
- [ ] **M22–M25** (day 20): revise the concepts, using the walkthrough on days 9–13 (A1–A3 = M24, R1 = M22–M23, P1 = M25) and the triage build (days 14–15). `ai-chat-company-docs` is the day 12 HLD and ~~`hybrid-router` the day 15 HLD~~ (skipped).

### Phase 5 (`modules/phase-5-behavioral-resume/behavioral.md`; numbers are its sections): after day 20 (moved 2026-12-23)
- [ ] **001–004** (after day 20): start here, growth, conflict, ownership: say each saved answer aloud; B1 under 3 min
- [ ] **005–009** (after day 20): execution, influence, ambiguity, customer, AI: saved answers aloud; outline the untold ⭐ stories G1, E1, C1; fix I2 (specific miss)
- [ ] **010–011** (after day 20): process and openers; A7, then draft A1, A2, A3
- [ ] **012–014** (after day 20): weakest resume lines, then outline both deep dives; list what is still ❓
- [ ] **015–018** (after day 20): read leveling, resume rewrite, job search, negotiation; list the to-dos

## If you run short
Days 1–15: never drop the HLD. Days 16–20: never drop the checkpoint; shorten the re-reading and the website first (or take the checkpoint first, then read only what you missed).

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
| 8 | rest | — | — | |
| 9 | A1 summary: 8 (agent loop; quick checks open) | — | Notification: 7 (API: idempotency key, audience, status; campaign burst math, storage ×10 slip, provider-timeout dupes, local time) · Top-K: 6.5 (final design ~7.5–8; Redis = approximate, regional per-ad totals not top-100s, grace period, billing from raw clicks) | estimation slips; add durability before being pushed |
| 10 | A2 walkthrough (multi-agent, case, memory): not scored | — | Dropbox: 6.5 | |
| 11 | A3: evals summary 8 (traces, MCP walked through) | — | Google Docs: 6 (collaborative) | |
| 12 | R1: upload flow 7.5 · ask flow 7 | — | AI chat over company docs: 6.5 (docs 50 TB not 200, LLM cost, webhooks, perms on docs not chunks, tenant tiers) | correctness/scale only after a push |
| 13 | P1: guardrails 7 · security 6 (instructions ≠ fix; code enforces) · cost levers 8 · one-line summary 8 | — | Tenant rollouts: 6.5 (canary + stop publishing, pause flag, version table in tenant DB, scheduler for windows; user updates over-fanned, not merged into one pipeline) | ask "fails halfway / wrong but succeeds?" before drawing |
| 14 | V1 triage built, walked through in discussion: not scored | — | Job scheduler: 6.5 (outbox, Redis sorted set by next run, one poller per shard with a lease; spike design came step by step) | who updates state, and what if it dies right there? |
| 15 | V2 triage built and redesigned (mapping + teams tables, one lookup tool, triage queue): not scored | — | Hybrid router: skipped | triage guide quick checks |
| 16 | Revision skipped (learner felt good on Phase 1); no checkpoint | — | — | |
| 17 | M6 + M8 revised into guides (not scored); M7, M9, M10 skipped; checkpoint after M15 | — | — | |
| 18 | | — | — | |
| 19 | | — | — | |
| 20 | | — | — | |
