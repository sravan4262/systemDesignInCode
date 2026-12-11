# Senior backend conceptual questions: databases, caching, messaging, distributed systems (.NET lens, 2025–2026)

How the frequency signal works: **Very common** means the question appears in 4 or more of the sources below (or a source explicitly calls it very common). **Common** means 2–3 sources. **Occasional** means 1 source, or a niche or vendor-specific topic. The sources are prep compilations dated 2026 (CodeWithMukesh Aug 2026, PracHub Aug 2026, TheLinuxCode Feb 2026, techinterview.org Apr 2026, OneUptime Mar 2026, DesignGurus Jun 2026), plus Microsoft Learn and Red Gate. I found no first-hand Reddit or Blind threads (see Gaps), so the frequency signal comes from compilations, not from candidate reports.

Key sources:
- [CodeWithMukesh: 30 .NET microservices questions (Aug 2026)](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)
- [CodeWithMukesh: senior .NET questions (Aug 2026)](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- [CodeWithMukesh: 30 EF Core questions (Aug 2026)](https://codewithmukesh.com/blog/efcore-interview-questions/)
- [TheLinuxCode: top 50 database questions, senior notes (Feb 2026)](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/)
- [PracHub: caching questions (Aug 2026)](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency)
- [OneUptime: Redis questions (Mar 2026)](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown)
- [techinterview.org: message queues (Apr 2026)](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)
- [Hello Interview: Kafka vs RabbitMQ](https://www.hellointerview.com/blog/kafka-vs-rabbitmq)
- [DesignGurus: distributed systems concepts (Jun 2026)](https://designgurus.substack.com/p/15-distributed-systems-concepts-interviewers)
- [Microsoft Learn: Cosmos DB data modeling](https://learn.microsoft.com/azure/cosmos-db/modeling-data)
- [Red Gate Simple Talk: SQL Server questions for experienced developers](https://www.red-gate.com/simple-talk/sql/sql-training/sql-server-interview-questions-for-experienced-developers/)

---

## Which questions recur most across compilations, candidate reports, and hiring guides?

### Takeaway
The same small core appears in almost every 2026 source:
- isolation levels and their anomalies
- indexing (covering, selectivity, clustered or not)
- slow-query diagnosis
- lost updates and optimistic concurrency
- cache-aside and stampede
- Kafka vs RabbitMQ, ordering, and DLQs
- at-least-once delivery plus idempotency (the "exactly-once myth")
- outbox
- saga vs 2PC
- retries with jitter and circuit breakers
- CAP/PACELC

Senior-level compilations increasingly use scenario-style questions ("customer charged twice, walk me through why") instead of definition questions.

### Cited Findings

#### A. Databases

| Question (as an interviewer asks it) | Frequency | Source(s) |
|---|---|---|
| "What are the isolation levels, and which anomalies does each prevent (dirty, non-repeatable, phantom reads)?" | Very common | [TheLinuxCode Q30–31](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [join.com senior guide](https://join.com/en/job-guides/backend-engineer-senior/interview-questions); [startup.jobs](https://startup.jobs/interview-questions/senior-database-engineer); [Red Gate](https://www.red-gate.com/simple-talk/sql/sql-training/sql-server-interview-questions-for-experienced-developers/). One guide calls isolation levels "a very common backend interview question at the mid/senior level" ([search summary of join.com / AWS Builder](https://builder.aws.com/content/3JdvJvVumXDhMWuNCpAE4bR3lpg/backend-engineering-interview-concepts-for-production-part-3-transactions-and-isolation-on-aws)) |
| "Repeatable Read vs Serializable: what's the difference?" | Common | [startup.jobs](https://startup.jobs/interview-questions/senior-database-engineer) |
| "Two users save edits to the same record at the same time. How do you stop one from silently overwriting the other?" (lost update; optimistic via RowVersion vs pessimistic) | Very common | [EF Core Q25](https://codewithmukesh.com/blog/efcore-interview-questions/); [TheLinuxCode Q35](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [C# Corner senior guide pt 4](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/); [join.com](https://join.com/en/job-guides/backend-engineer-senior/interview-questions) |
| "When would you use optimistic concurrency, transactions, or row-level locking?" | Common | [startup.jobs senior .NET](https://startup.jobs/interview-questions/senior-net-engineer) (from search snippet) |
| "What is a deadlock? How do you prevent it?" | Very common | [TheLinuxCode Q33](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [DEV senior C#](https://dev.to/iamcymentho/mastering-the-senior-c-engineer-interview-3dc2); [devgenius .NET checklist 2026](https://blog.devgenius.io/the-net-interview-checklist-for-2026-b346bfab2e35) |
| "A hot table causes lock contention. What concrete steps do you take?" / "A nightly batch job locks the Orders table and the API starts returning 500s. What do you change?" | Common | [TheLinuxCode Q49](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [senior .NET Q23](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "What is a covering index?" / "How do you decide which indexes to create, and avoid index sprawl?" | Very common | [TheLinuxCode Q12, Q40–42](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [join.com](https://join.com/en/job-guides/backend-engineer-senior/interview-questions); [startup.jobs](https://startup.jobs/interview-questions/senior-database-engineer) |
| "Clustered vs non-clustered index?" (SQL Server; follow-up: why a wide clustered key bloats every NCI; when a PK should be non-clustered) | Very common in SQL Server / .NET interviews | [Red Gate](https://www.red-gate.com/simple-talk/sql/sql-training/sql-server-interview-questions-for-experienced-developers/); [InterviewBit SQL Server](https://www.interviewbit.com/sql-server-interview-questions/); [TechRepublic](https://www.techrepublic.com/article/sql-server-database-developer-interview-questions-and-answers/) |
| "What is index selectivity / cardinality, and why does it matter?" | Common | [TheLinuxCode Q22, Q41](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/) |
| "A query is fast with test data but times out in production. How do you diagnose it?" (execution plan, estimated vs actual rows, stale statistics) | Very common | [EF Core Q16](https://codewithmukesh.com/blog/efcore-interview-questions/); [TheLinuxCode Q39](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [senior .NET Q17 (p50 vs p99)](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "Your logs show 1 query to load 50 invoices, then 50 more. What is this?" (N+1) | Very common (.NET) | [EF Core Q13](https://codewithmukesh.com/blog/efcore-interview-questions/); [devgenius checklist](https://blog.devgenius.io/the-net-interview-checklist-for-2026-b346bfab2e35) |
| "What are ACID properties?" (follow-up: how is durability implemented? WAL) | Common (seen as basic at senior level) | [TheLinuxCode Q7, Q36](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/) |
| "If SaveChanges modifies five entities and the third fails, what happens to the other four?" (transaction boundaries) | Common (.NET) | [EF Core Q26](https://codewithmukesh.com/blog/efcore-interview-questions/) |
| "Normalization vs denormalization: when do you denormalize?" | Common | [TheLinuxCode Q9–10](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/) |
| "When do you leave the relational database, and what do you actually gain?" (SQL vs NoSQL) | Very common (in some form) | [senior .NET Q25](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/); [hackajob 2025](https://hackajob.com/talent/technical-assessment/backend-developer-interview-questions-preparation-guide-for-2025?hsLang=en); [pitchnhire](https://www.pitchnhire.com/interview-questions/backend-developer) |
| "Sync vs async replication?" / "Your read replica is 4s behind and users see stale data right after saving. Fix it." | Common | [TheLinuxCode Q38](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [senior .NET Q22](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "What is partitioning, and when should you partition / shard?" / "How would you scale this to 10x traffic?" | Common | [TheLinuxCode Q43, Q47](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [senior .NET Q31](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "Add a NOT NULL column to a 200M-row table with zero downtime." (expand/contract) | Occasional | [senior .NET Q24](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "What is snapshot isolation / row versioning?" (SQL Server RCSI vs SNAPSHOT) | Occasional | [Red Gate / softwaretestinghelp lists](https://www.red-gate.com/simple-talk/sql/sql-training/sql-server-interview-questions-for-experienced-developers/) (question only; no answer found) |
| Cosmos DB: "How do you choose a partition key?", "Embed vs reference?", "Five consistency levels: which and why?" | Occasional (only Azure-heavy roles) | [Microsoft Learn modeling](https://learn.microsoft.com/azure/cosmos-db/modeling-data); [Whizlabs](https://www.whizlabs.com/blog/azure-cosmos-db-interview-questions/); [devinterview.io list](https://github.com/devinterview-io/cosmos-db-interview-questions) |

Facts from authoritative sources:
- The Cosmos DB partition key is immutable; changing it requires a data migration. Microsoft warns against reflexively "denormalize everything and embed all data into a single item". [MS Learn](https://learn.microsoft.com/azure/cosmos-db/modeling-data)
- Cosmos DB has five consistency levels: Strong, Bounded Staleness, Session, Consistent Prefix, Eventual. [Whizlabs](https://www.whizlabs.com/blog/azure-cosmos-db-interview-questions/), consistent with [MS Learn](https://learn.microsoft.com/azure/cosmos-db/modeling-data)

#### B. Caching

| Question | Frequency | Source(s) |
|---|---|---|
| "Cache-aside vs write-through (vs write-behind): which and why?" | Very common | [OneUptime Q5](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [KodeKloud](https://notes.kodekloud.com/docs/System-Design-For-Beginners/Data-Reads-and-Writes/Interview-ByteTwo-Caching-Questions/page); [C# Corner Redis](https://www.c-sharpcorner.com/article/redis-interview-questions-and-system-design-scenarios-explained/); [Hyring Redis 2026](https://hyring.com/jobseeker-toolkit/interview-questions/technical/redis) |
| "How do you handle cache stampede / thundering herd?" | Very common | [OneUptime Q8](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency); [spawn08 distributed cache](https://spawn08.github.io/system-design-interview/software_system_design/distributed_cache); [besthub](https://besthub.dev/articles/redis-interview-questions-caching-pitfalls-persistence-options-memory-optimization-and-eviction-policies-ce04f2ce083e) |
| "How do you keep a cache consistent with the database after a write?" (invalidation ordering) | Very common | [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency); [shayne007 consistency](https://shayne007.github.io/2025/06/10/Redis-Cache-Patterns-and-Consistency-Assurance) |
| "Which eviction policies does Redis support? LRU vs LFU?" | Very common | [OneUptime Q4](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency); [besthub](https://besthub.dev/articles/redis-interview-questions-caching-pitfalls-persistence-options-memory-optimization-and-eviction-policies-ce04f2ce083e) |
| "What Redis data types exist, and when would you use each (sorted set for leaderboard, hash for object, etc.)?" | Common | [OneUptime Q2](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [DEV FullStackCafe](https://dev.to/fullstackcafe/25-redis-interview-questions-answered-for-full-stack-devs-3b1g) |
| "RDB vs AOF: what happens to your data on restart?" | Common | [OneUptime Q6–7](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [besthub](https://besthub.dev/articles/redis-interview-questions-caching-pitfalls-persistence-options-memory-optimization-and-eviction-policies-ce04f2ce083e) |
| "When is 'just add a cache' the wrong answer?" | Common | [senior .NET Q21](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "Should the service fall back to the DB if the cache is down?" / "What happens if the cache is flushed during a deploy?" | Common | [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency) |
| "What happens when one key gets a huge share of traffic?" (hot key) | Common | [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency) |
| "`IMemoryCache.GetOrCreate` / `ConcurrentDictionary.GetOrAdd` ran the factory twice. Why?" (.NET single-flight) | Occasional (.NET) | [senior .NET Q10](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "Redis pipelining?", "Redis distributed lock (SET NX EX)?", "Redis vs Memcached?" | Occasional | [OneUptime Q8–9](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown); [techinterview.org distributed cache](https://www.techinterview.org/post/3233460434/system-design-distributed-cache/) |

Facts:
- Cache-aside is the usual default because it fails safe: reads fall through to the database if Redis is down. [search summary: KodeKloud / C# Corner](https://notes.kodekloud.com/docs/System-Design-For-Beginners/Data-Reads-and-Writes/Interview-ByteTwo-Caching-Questions/page)
- Stampede mitigations that sources list: single-flight/mutex, stale-while-revalidate, soft and hard TTL, refresh-ahead, TTL jitter, probabilistic early expiration. [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency); [OneUptime](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown)
- "Raising stampede and a mitigation unprompted signals you've considered operational failure modes." [search summary of caching guides](https://spawn08.github.io/system-design-interview/software_system_design/distributed_cache)

#### C. Messaging

| Question | Frequency | Source(s) |
|---|---|---|
| "Kafka vs RabbitMQ (vs Service Bus / SQS): how do you choose?" | Very common. One author reports being asked it in 9 system-design interviews | [levelup: "asked Kafka or RabbitMQ in 9 interviews"](https://levelup.gitconnected.com/i-was-asked-kafka-or-rabbitmq-in-9-system-design-interviews-07980ee1115c); [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq); [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [KodeKloud scenario](https://notes.kodekloud.com/docs/DevOps-Interview-Questions-and-Answers-Scenario-Based-Prep/System-Design/Kafka-or-RabbitMQ-for-Order-Processing/page) |
| "At-most-once vs at-least-once vs exactly-once: is exactly-once real?" | Very common | [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq); [microservices Q16](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [adhdecode](https://adhdecode.com/interviews/system-design/idempotency-and-exactly-once-delivery/) |
| "How do you preserve message ordering? What breaks it?" (partition key, competing consumers) | Very common | [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq); [vamsilabs Kafka](https://vamsilabs.netlify.app/interview/kafka-questions/) |
| "Messages keep failing and redelivering forever. How do you stop the loop?" (poison message, DLQ) | Very common | [microservices Q21](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/) |
| "Queue vs topic / pub-sub? How do consumer groups work?" | Common | [techinterview.org message queues](https://www.techinterview.org/post/3233459957/message-queues/); [souravsdm](https://souravsdm.vercel.app/12-interview-prep/message-queues); [Kafka senior question set](https://www.golinuxcloud.com/kafka-interview-questions/) |
| "Consumers are slower than producers. What happens?" (backpressure, consumer lag) | Common | [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [microservices Q27 (queue depth, lag)](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| "You changed an event schema and broke a consumer in production. What should have happened?" | Occasional–common | [microservices Q10](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| Kafka internals: "offsets, rebalancing, partitions vs parallelism" | Common (Kafka-heavy roles) | [Kafka senior question set](https://www.golinuxcloud.com/kafka-interview-questions/); [mentorcruise Kafka](https://mentorcruise.com/questions/kafka/) |
| "How does trace context survive a hop through RabbitMQ?" | Occasional | [microservices Q24](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |

Facts:
- Kafka orders messages per partition only. RabbitMQ is FIFO per queue with a single consumer; round-robin across consumers breaks order. SQS FIFO orders per MessageGroupId. [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)
- DLQ support differs by broker:
  - RabbitMQ: dead-letter exchange arguments.
  - SQS: redrive with maxReceiveCount.
  - Kafka: no built-in DLQ, so the app publishes to a dead-letter topic.

  [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)
- Kafka exactly-once "only works when both input and output are Kafka topics". [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq)
- Azure Service Bus has its own DLQ, sessions and duplicate detection. No interview-question source covered Service Bus specifically (see Gaps).

#### D. Distributed systems

| Question | Frequency | Source(s) |
|---|---|---|
| "Explain CAP. Why is 'pick 2 of 3' wrong? What does PACELC add?" | Very common | [DesignGurus](https://designgurus.substack.com/p/15-distributed-systems-concepts-interviewers); [perfectnotes top 50](https://perfectnotes-eeg.pages.dev/interview-questions/distributed-systems/top-50-distributed-systems-interview-questions); [mentorcruise](https://mentorcruise.com/questions/distributedsystems/); [Hyring 2026](https://hyring.com/jobseeker-toolkit/interview-questions/technical/distributed-systems) |
| "Strong vs eventual consistency, and models in between (read-your-writes, monotonic, causal)?" / "Explain eventual consistency to a PM." | Very common | [DesignGurus](https://designgurus.substack.com/p/15-distributed-systems-concepts-interviewers); [microservices Q17](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| "A payment message was processed twice and a customer was charged twice. Why, and the fix?" (idempotency, inbox) | Very common | [microservices Q16](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [Policybazaar SDE2 report](https://blog.stackademic.com/policybazaar-sde2-638692f0d068); [nitinkc data consistency](https://nitinkc.github.io/microservices-interview/interview/04-data-consistency/) |
| "Your service saved the order but the OrderPlaced event never published. What prevents this?" (outbox / dual-write) | Very common | [microservices Q15](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [nitinkc](https://nitinkc.github.io/microservices-interview/interview/04-data-consistency/); [levelup ACID isn't enough](https://levelup.gitconnected.com/acid-isnt-enough-isolation-levels-sagas-and-the-outbox-pattern-in-distributed-payments-10f964695983) |
| "Why not distributed transactions (2PC)? Saga: orchestration or choreography?" | Very common | [microservices Q13–14](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [techinterview.org 2PC/Saga](https://www.techinterview.org/post/3233463498/distributed-transactions-2pc-saga-pattern/); [nitinkc](https://nitinkc.github.io/Microservices-Design-Architecture/10-interview/) |
| "Your retries made an outage worse. What was missing?" (backoff, jitter, retry budget, per-attempt timeout, idempotency) | Very common | [microservices Q20](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet); [senior .NET Q11](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) |
| "What is a circuit breaker, and how do you add one in .NET today?" | Very common (.NET) | [microservices Q19](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| "One slow downstream service took your whole checkout down. Reconstruct the failure." (timeouts, bulkheads, load shedding) | Common | [microservices Q22](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| "Why does each microservice need its own database? Where does a cross-service report run?" | Common | [microservices Q12](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) |
| "Leader election / consensus (Raft, quorum)?" | Occasional for app-level backend roles; common for infra roles | [perfectnotes](https://perfectnotes-eeg.pages.dev/interview-questions/distributed-systems/top-50-distributed-systems-interview-questions); [mentorcruise](https://mentorcruise.com/questions/distributedsystems/) (lists only; no frequency data) |

Facts:
- Polly / resilience in .NET: the 2026 guide recommends `Microsoft.Extensions.Http.Resilience`'s standard resilience handler. It also notes a Polly licensing change: from Nov 16, 2026, organizations above a revenue threshold are asked to pay a monthly fee, while the source stays BSD-3. [microservices Q19](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet). I did not verify this against Polly's own announcement.

### Inferences
- The "very common" set is small and stable. A senior .NET candidate who handles these well covers most of the conceptual screens:
  - isolation and anomalies
  - lost update and RowVersion
  - indexing and plans
  - cache-aside and stampede
  - Kafka vs RabbitMQ, ordering, DLQ
  - at-least-once plus idempotency
  - outbox
  - saga vs 2PC
  - retries, jitter, and circuit breaker
  - CAP/PACELC
- Senior question style has moved from "define X" to "X broke in production; reconstruct it and fix it". Practice should rehearse failure narratives, not definitions.
- Cosmos DB, Service Bus specifics, and leader election look employer-dependent. Prioritize them only if the job description names Azure or infrastructure work.

### Gaps
- I found no first-hand Reddit (r/ExperiencedDevs, r/dotnet), Blind or Glassdoor threads: searches returned only aggregators. The frequency signal therefore comes from prep compilations, not candidate reports.
- The datainterview.com distributed-systems page returned HTTP 429, so I couldn't read it.
- I found no interview-question source covering SQL Server RCSI vs SNAPSHOT (tempdb version store) or Azure Service Bus (sessions, duplicate detection). These are likely in .NET/Azure interviews, but I can't confirm that.
- No quantitative frequency data (counts across real interviews) exists in the sources. Labels are my estimates from how many sources include each question.

---

## Typical follow-ups after each

### Takeaway
Follow-ups almost always push from the mechanism to (a) the failure path, (b) the remaining race or edge case, or (c) operations: how you would detect, alert on, and replay.

### Cited Findings
**Databases**
- Isolation: "Which level do you use for money or inventory?" Read Committed is fine for most OLTP; use stricter levels or `SELECT ... FOR UPDATE` / `UPDLOCK` for money. [TheLinuxCode Q30](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [join.com](https://join.com/en/job-guides/backend-engineer-senior/interview-questions)
- Lost update: "What does the user see on `DbUpdateConcurrencyException`?" "Atomic `UPDATE ... SET x = x - 1` vs version column vs row lock?" [EF Core Q25](https://codewithmukesh.com/blog/efcore-interview-questions/); [TheLinuxCode Q35](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/)
- Deadlock: "Describe a reproducible deadlock and its lock order." "Do you retry? Where?" [TheLinuxCode follow-ups](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/)
- Slow query: "Explain how you improved a plan, with before/after estimates." "Estimated vs actual rows?" [TheLinuxCode Q39](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/)
- N+1: "How would you write a test that fails when query count spikes?" [EF Core Q13](https://codewithmukesh.com/blog/efcore-interview-questions/)
- Replica lag: "How would you measure lag well enough to alert on it?" [senior .NET Q22](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Zero-downtime migration: "The backfill is 6h in and 1/3 done. Do you let it finish?" [senior .NET Q24](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Per-service DB: "Finance needs a report joining orders and payments. Where does it run?" [microservices Q12](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)

**Caching**, from [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency):
- "What changes if writes become frequent?"
- "One key receives a large share of traffic?"
- "Cache flushed during a deploy?"
- "Is stale worse than an error for this data?"
- "Cache down: fall back to DB?"
- "Which metrics show the eviction policy is wrong?"

Other caching follow-ups:
- "Same question for `IMemoryCache.GetOrCreate`?" [senior .NET Q10](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- "Serving stale prices from a fallback cache: what bounds?" [microservices Q23](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)

**Messaging**
- Broker choice:
  - "Why not Kafka for a simple task queue?"
  - "When does RabbitMQ exchange routing matter?"
  - "What happens when a bug needs reprocessing (replay)?"

  [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq)
- Ordering: "What breaks ordering with multiple consumers?" "How does partition count limit parallelism?" [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)
- DLQ: "How many retries before quarantine?" "Who owns DLQ triage, and how would they replay 500 messages safely?" [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [microservices Q21](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)
- Exactly-once: "Where does Kafka's transactional guarantee stop? How do you handle the external DB write?" [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)
- Schema: "How do you even know which services consume your event?" [microservices Q10](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)

**Distributed systems**, from [microservices guide](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet):
- Idempotency: "Where does the dedupe check break with multiple consumer instances?" (Q16)
- Outbox: "What does outbox table growth look like, and when do you prune?" (Q15)
- Saga: "A compensation itself fails halfway through. Now what?" (Q14). "Walk me through the failure path without 2PC." (Q13)
- Retries: "Which HTTP methods are safe to retry by default, and why?" (Q20)
- Circuit breaker: "The circuit is open. What does your caller return to its caller?" (Q19)
- Bulkhead: "How does a bulkhead actually cap the damage in .NET terms?" (Q22)
- Eventual consistency: "Which reads in e-commerce genuinely need strong consistency?" (Q17)
- Idempotency at the API level: "A client retry arrives while the first request is still processing." [search summary, Policybazaar SDE2 / interview guides](https://blog.stackademic.com/policybazaar-sde2-638692f0d068)

### Inferences
- The predictable follow-up patterns are "now it fails halfway", "now there are N instances", and "how do you know in production". A prepared answer for each core question should cover all three.

### Gaps
- I found no Cosmos DB, Redis Cluster/Sentinel, or leader-election follow-ups from a credible senior-interview source.

---

## What differentiates a senior-level answer (one line per area)

### Takeaway
Seniors start from requirements and failure modes, name the trade-off and the residual risk, and talk about operating the thing: metrics, alerts, replay, and migration. Juniors recite definitions.

### Cited Findings
- **Databases:** Index for real predicates and sort patterns, not "because indexes are good". Pick Read Committed by default and escalate (row lock, version column, Serializable) only for money or inventory. Fix long transactions and missing indexes before locking tricks. Leave the RDBMS only for a named access pattern, accepting the loss of joins and transactions. [TheLinuxCode](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [senior .NET Q25, Q31](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- **Caching:** Start from the source of truth and a per-data-class freshness contract. Treat TTL (freshness) and eviction (memory and access pattern) as separate controls. Invalidate after commit and name the remaining stale-repopulate race. Plan cache-down behavior and stampede protection. Measure hit rate per key class, not globally. [PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency)
- **Messaging:** Frame the choice as "broker that routes and deletes" vs "log that retains and replays". Assume at-least-once delivery and make every consumer idempotent. Choose partition keys for ordering without hot partitions. Treat the DLQ as an owned triage-and-replay workflow with alerting. [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq); [techinterview.org](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/); [microservices Q21](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)
- **Distributed systems:** CAP applies only during partitions, so "pick 2 of 3" is shallow; mention PACELC. Choose the weakest consistency model that meets requirements, per data type. Reject "exactly-once across systems" in favor of outbox plus inbox/idempotency. Retries need jitter, per-attempt timeouts, and a retry budget, and are safe only for idempotent operations. [DesignGurus](https://designgurus.substack.com/p/15-distributed-systems-concepts-interviewers); [microservices Q15, Q16, Q20](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet)

### Inferences
- In all four areas the senior signal is the same move: name the failure mode, then name the guarantee you actually get (e.g., "at-least-once plus idempotency", not "exactly once"). This matches the repo's CLAUDE.md teaching rule on precise guarantees.

### Gaps
- These one-liners come from prep guides written by practitioners, not from published hiring rubrics from specific companies. I found no public company rubric.
