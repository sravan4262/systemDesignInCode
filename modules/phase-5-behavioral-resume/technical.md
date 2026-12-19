# Phase 5: Technical questions

Direct "explain X" or "how would you do Y" questions, such as "How do you secure an API?" or "SQL vs. NoSQL?". They come up in technical screens and hiring-manager rounds. These are different from behavioral questions ("tell me about a time…") and from system design ("design X").

## Format
**Answers:** spoken drafts for every question below are in [technical-answers.md](technical-answers.md), same section order (`technical-qa.txt` is the plain-text export for audio).

Everything lives in this one doc: the question bank below, grouped by area. When I answer a question, I write the answer under it using this block:

```
### <question>
- **Short answer (2–3 min):** in my own words
- **Example from my work:** one line, if I have one
- **Follow-ups:** what they may ask next
- **Source:** the module that covers it (e.g. M14)
```

## Where the material lives
- Security, API design: M14 (`phase-2-distributed/m14-security-api`)
- .NET runtime, ASP.NET Core: M5
- Databases, caching, messaging: M6–M13
- Distributed theory, HLD fundamentals: M16–M17
- Cloud and operations: M21


---

## Question bank: Senior .NET screens test failure modes, not definitions

Across roughly 40 prep compilations, guides and primary docs from 2025–2026, the concept questions put to senior .NET / backend / cloud engineers fall into a **small core that repeats in almost every source**: async/await internals with sync-over-async deadlocks and thread pool starvation; DI lifetimes and the captive dependency; middleware order; EF Core N+1 and change tracking; isolation levels and lost updates; cache-aside and stampede; Kafka vs RabbitMQ, ordering and DLQs; at-least-once delivery plus idempotency; outbox; Saga vs 2PC; retries with jitter and circuit breakers; JWT revocation and token storage; OWASP API Top 10 (BOLA first); monolith vs microservices; liveness vs readiness; expand/contract migrations; and, new in 2025–2026, RAG, evals and prompt injection. **The format has moved from "define X" to "X broke in production, walk me through it"** ([codewithmukesh .NET hub](https://codewithmukesh.com/blog/dotnet-interview-questions/)), and the follow-up almost always pushes to the failure path, to N instances, or to "how would you know in production". Answering with pre-.NET 8 patterns or deprecated Azure mechanisms is named as a rejection signal ([codewithmukesh ASP.NET Core](https://codewithmukesh.com/blog/aspnet-core-interview-questions/); [Second Talent Azure](https://www.secondtalent.com/interview-guide/azure/)). **Caveat:** the frequency labels below count how many prep compilations include a question. They are not measured interview data. No Reddit, Blind or full Glassdoor reports were readable, and several key sources come from one author (Mukesh Murugan), so his scenario framing is over-represented.

### How to read this list

| Mark | Meaning (source count, not measured frequency) |
|---|---|
| ⭐ | **Very common**: in 3–4+ independent compilations, or the opening question of a section |
| ● | **Common**: in 2–3 sources |
| ○ | **Occasional**: in 1 source, but senior-specific or newly trending |

Each area has the questions (phrased the way interviewers phrase them), **→ typical follow-ups**, and a one-line **Senior looks like**. One rule covers every area: **choice → trade-off → failure mode → how you'd detect it → a project example**. Senior questions "stop having one right answer" ([codewithmukesh senior .NET](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)).

---

### 1. API security and auth

- ⭐ **OAuth 2.0 vs OIDC vs JWT: what's the difference?** (OAuth is authorization, JWT is a token format, OIDC adds identity) ([techinterview.org](https://www.techinterview.org/post/3233460404/api-security-interview-questions/))
- ⭐ **How do you secure a REST API in .NET: JWT, OAuth 2.0, role- vs policy-based authorization?** ([startup.jobs](https://startup.jobs/interview-questions/senior-net-developer))
- ⭐ **Can you revoke a JWT?** / "When you log out of Netflix, is the JWT invalidated?" / "Account accessed after a password change. How?" ([techinterview.org, Aug 2026](https://www.techinterview.org/post/3233477260/revoke-jwt-oauth-interview-questions/))
  → opaque vs JWT, short TTL plus refresh, blocklist (which gives back statelessness), DPoP/mTLS sender-constrained tokens
- ⭐ **A JWT expires mid-session. How do you implement refresh tokens securely?** ([c-sharpcorner](https://www.c-sharpcorner.com/article/access-token-vs-refresh-token-a-simple-explanation-and-the-interview-questions/))
  → rotation without locking out real users; reuse detection revokes the whole token family
- ⭐ **Where does a SPA store the access token, and what breaks with each choice?** / "Angular + ASP.NET Core: JWT or cookies?" ([techinterview.org frontend auth](https://www.techinterview.org/post/3233475085/frontend-authentication-cookies-tokens-sessions/))
  → localStorage means XSS risk; an httpOnly cookie means CSRF risk; BFF pattern
- ⭐ **What is the OWASP API Security Top 10?** Know that **API1 is BOLA**, SSRF was added in 2023 and injection dropped off ([OWASP 2023](https://api-security.owasp.org/editions/2023/en/0x11-t10))
  → ● "What is BOLA and why is it #1?" Per-object ownership check, not just authentication ([Imperva](https://www.imperva.com/blog/understanding-the-owasp-api-security-top-10-why-bola-is-the-number-one-risk-for-apis/))
- ⭐ **How do you implement rate limiting?** Token bucket vs fixed vs sliding window; Redis counter with TTL; key by IP when anonymous, by user or API key when authenticated ([techinterview.org](https://www.techinterview.org/post/3233460404/api-security-interview-questions/))
- ● **Sessions vs JWT: which, and when?** ([waggertron 2026](https://waggertron.github.io/tech-learning/posts/2026-04-24-sessions-jwts-cookies/))
- ● **What is PKCE and why is it needed?** → exact redirect-URI matching; why the implicit flow is obsolete
- ● **Walk me through "Login with Google" end to end.** ([techinterview.org](https://www.techinterview.org/post/3233477260/revoke-jwt-oauth-interview-questions/))
- ● **CORS vs CSRF vs SameSite.** CORS controls who can read cross-origin responses; it is not access control. SameSite=Lax is the browser default; add an anti-forgery token ([MDN](https://developer.mozilla.org/en-US/docs/Web/Security/Authentication/Session_management))
- ● **Protect an API against SQL injection, XSS and CSRF.**
- ○ **How does Service B know a call from Service A is legitimate, and who the original user was?** → "What's in the exchanged token: audience, scopes, subject?" ([codewithmukesh microservices](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet))
- ○ **An attacker has a valid access token. What can they do, and for how long?**
- ○ **What goes in the image vs what arrives at runtime (config, secrets, certs)?**

**Senior looks like:** you open "can you revoke a JWT?" with "mostly no, and here's what that costs". You know JWTs are signed, not encrypted, and must be validated for issuer, audience and signature. You keep service identity separate from user identity and treat authorization per object as the real risk ([techinterview.org](https://www.techinterview.org/post/3233477260/revoke-jwt-oauth-interview-questions/)). Interviewers chain these: auth → token storage → CSRF/XSS → revocation, so prepare them as one story.

### 2. API design

- ⭐ **REST vs gRPC vs GraphQL (vs messaging): how do you choose?** ([techinterview.org](https://www.techinterview.org/post/3233476810/choosing-rest-grpc-graphql-system-design-interview/); [Kong](https://konghq.com/blog/engineering/rest-vs-grpc-vs-graphql/1000))
  → "When would you pick REST over gRPC internally on purpose?"; GraphQL N+1 / DataLoader, query depth and complexity limits
- ⭐ **How do you version an API?** URI vs header vs query; additive changes need no new version ([DataCamp](https://www.datacamp.com/blog/rest-api-interview-questions))
- ⭐ **Offset vs cursor pagination?** Offset slows on deep pages and drifts as data changes; it is still right when users must jump to a page number ([Educative](https://www.educative.io/blog/rest-api-interview-questions))
- ⭐ **Which HTTP methods are idempotent? How do you make POST idempotent?** Idempotency-Key header (the Stripe pattern) ([codewithmukesh](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet))
  → "Which methods are safe to retry by default?"; "A client retry arrives while the first request is still processing"
- ● **You changed an event schema and broke a consumer in prod. What should have happened?** → "How do you know who consumes your event?"
- ● **Mobile says every screen needs five calls. What fixes it?** (BFF)
- ○ **What does an API gateway do, and what would you use in .NET?** (YARP; edge concerns only)
- ○ **Error contracts** (ProblemDetails / RFC 9457) showed up only as an ASP.NET Core follow-up, not as a headline question

**Senior looks like:** you make the call (cursor or offset, URI or header versioning) and name each option's failure mode, not just its speed. Defaulting to REST without a reason "loses credibility" ([techinterview.org](https://www.techinterview.org/post/3233476810/choosing-rest-grpc-graphql-system-design-interview/)).

### 3. .NET / C# runtime

- ⭐ **How does async/await work under the hood?** The compiler builds a state machine, and the thread is released during I/O ([Toptal](https://www.toptal.com/dot-net/interview-questions); [techinterview.org C#](https://www.techinterview.org/post/3233460818/csharp-interview-questions/))
- ⭐ **What happens when you call `.Result` / `.Wait()`? What causes async deadlocks?** ([Khalid Abuhakmeh](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers); [DEV](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74))
- ⭐ **API times out under load but CPU is at 15%. What's happening?** (thread pool starvation) ([codewithmukesh senior .NET](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/))
  → "Find the blocking line" → "It's in a third-party library you can't change. Now what?"
- ⭐ **How do GC generations work? What lands on the LOH, and why does it hurt? How do you reduce GC pressure?**
  → "Gen 0 is cheap, so why is p99 spiking?"; "Find the code allocating on the LOH"
- ⭐ **Value vs reference types: memory layout and performance impact?** → ● boxing, including a struct used through an interface
- ⭐ **When does a LINQ query actually execute?** (deferred execution, multiple enumeration)
- ● **`ConfigureAwait(false)`: when, and do you need it in ASP.NET Core?** ([Microsoft FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)) → `ConfigureAwaitOptions` (.NET 8)
- ● **Task vs ValueTask:** → ValueTask still allocates when the operation is truly async, and needs `.AsTask()` before `WhenAll`
- ● **Record vs class** → "What if you override Equals on a record?"
- ● **`Span<T>` / `Memory<T>`** → "Why can't Span cross an await?"
- ● **Task vs Thread; concurrency vs parallelism**
- ● **`lock` vs `SemaphoreSlim` vs `Interlocked` for a shared counter. Defend it.** → "Now it's a dictionary of counters"
- ○ **Server vs Workstation GC: which is your API running? What is DATAS?** → "Memory fell but p99 rose after the upgrade. Acceptable?"
- ○ **`ConcurrentDictionary.GetOrAdd` ran the factory twice. Why?** → "Does `IMemoryCache.GetOrCreate` have the same problem?"
- ○ **Call a downstream API 500 times without taking it down** (bounded concurrency) → "Where does retry sit relative to the concurrency limit?"
- ○ `async void` in review; CancellationToken flow; Channels vs ConcurrentQueue; nullable reference types
- ○ Mid-level filler that still shows up in screening rounds: `throw` vs `throw ex`, var vs dynamic, generics, source generators, Native AOT

**Senior looks like:** name the mechanism, then the production consequence, then your default. "Async all the way", with `ConfigureAwait(false)` treated as a library concern. Red flags: "raise min threads" as the fix, `lock` around `await`, assuming `Task.WhenAll` limits concurrency ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)).

### 4. ASP.NET Core

- ⭐ **Transient vs scoped vs singleton: what does each mean for state and concurrency?** ([codewithmukesh ASP.NET Core](https://codewithmukesh.com/blog/aspnet-core-interview-questions/))
- ⭐ **You inject a scoped service into a singleton. What happens?** (captive dependency) ([Microsoft DI guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines))
  → "How does the container catch it?" (scope validation throws `InvalidOperationException`); "Why is scope validation off in Production?"; "Who disposes container-created services?" (disposable transients resolved from the root leak)
- ⭐ **How does the middleware pipeline run a request? Give the correct order and why it matters.**
- ⭐ **Middleware or filter: how do you decide? What's the filter order?**
- ⭐ **Minimal APIs vs controllers: when do you choose each? Endpoint filters?**
- ● **Your middleware needs a scoped service. Why not inject it in the constructor?**
- ● **Your BackgroundService needs a DbContext. Why is injecting it a trap? How does shutdown work?**
- ● **`IOptions` vs `IOptionsSnapshot` vs `IOptionsMonitor`; why not inject IConfiguration everywhere?** → ○ fail fast with `ValidateOnStart`
- ● **Two config sources set the same key. Which wins?**
- ● **Where should secrets live?**
- ● **Kestrel vs IIS / reverse proxy: how is your app actually served?**
- ● **Generic Host: walk me through `CreateBuilder` → `app.Run()`** → "What does CreateBuilder wire up by default?"
- ● **Keyed services (.NET 8): when would you use them?**
- ● **How does model binding decide where to read a parameter from?**
- ● **Authentication vs authorization: how is auth wired up?**
- ○ `HttpContext` captured in a singleton; "does one request run on one thread?"; IExceptionHandler + ProblemDetails placement; Use vs Run vs Map; "walk me through socket → endpoint"

**Senior looks like:** "mechanism, then consequence, then your default". The listed rejection reasons are treating middleware order as cosmetic, getting DI lifetimes wrong, assuming thread affinity, and **citing pre-.NET 8 patterns** ([codewithmukesh](https://codewithmukesh.com/blog/aspnet-core-interview-questions/)). Keyed services, IExceptionHandler, HybridCache and .NET 10 minimal API validation are how interviewers check that you are current.

### 5. EF Core

- ⭐ **What is N+1? How do you spot it and catch it earlier?** ([codewithmukesh EF Core](https://codewithmukesh.com/blog/efcore-interview-questions/))
  → "Write a test that fails when an endpoint suddenly issues many queries"
- ⭐ **How does change tracking work? When do you use AsNoTracking, and what's the catch?** → AsNoTrackingWithIdentityResolution; duplicate instances
- ⭐ **IQueryable vs IEnumerable: what does the wrong choice cost?**
- ⭐ **DbContext lifetime and why** (scoped, not thread-safe; AddDbContextPool) → "In a background service?"; "Tenant ID in a pooled context?"
- ● **Lazy vs eager vs explicit loading: why is lazy dangerous in an API?**
- ● **How do you apply migrations safely in production?** (red flag: `Database.Migrate()` in Program.cs when scaled out)
- ● **Two users save the same record. How do you stop a silent overwrite?** (rowversion → `DbUpdateConcurrencyException` → reload, merge or client wins)
- ● **Deactivate 500k rows efficiently. What's the catch with ExecuteUpdate/ExecuteDelete?** (they bypass the change tracker)
- ● **Global query filters for soft delete / multi-tenancy**
- ● **When are compiled queries worth it?**
- ○ Include vs projection; cartesian explosion → AsSplitQuery; "fast in test, times out in prod"; "SaveChanges: 3rd of 5 entities fails" (implicit transaction); "could not be translated"; streaming a million rows

**Senior looks like:** you reason about the SQL that gets generated and how it behaves at production scale. Red flags: AsNoTracking everywhere, `AsEnumerable()` to dodge translation errors, raising the command timeout, load-loop-SaveChanges for bulk work, accepting last-write-wins ([codewithmukesh](https://codewithmukesh.com/blog/efcore-interview-questions/)).

### 6. Databases

- ⭐ **What are the isolation levels, and which anomalies does each prevent?** ([TheLinuxCode, Feb 2026](https://thelinuxcode.com/top-50-database-interview-questions-and-answers-for-2025-senior-engineer-notes/); [Red Gate](https://www.red-gate.com/simple-talk/sql/sql-training/sql-server-interview-questions-for-experienced-developers/))
  → "Which level for money or inventory?" (Read Committed by default; `UPDLOCK` / `FOR UPDATE` or stricter where it matters); ● Repeatable Read vs Serializable; ○ RCSI vs SNAPSHOT
- ⭐ **Lost update: optimistic (RowVersion) vs pessimistic locking?** → "Atomic `SET x = x - 1` vs version column vs row lock?"; "What does the user see on conflict?"
- ⭐ **What is a deadlock, and how do you prevent it?** → "Describe a reproducible one and its lock order. Do you retry? Where?"
- ⭐ **Covering index; how do you pick indexes and avoid sprawl?** ● selectivity/cardinality
- ⭐ **Clustered vs non-clustered** (SQL Server) → why a wide clustered key bloats every NCI; when the PK should be non-clustered
- ⭐ **Fast in test, times out in prod: diagnose it.** (execution plan, estimated vs actual rows, stale statistics, parameter sniffing)
- ⭐ **SQL vs NoSQL: "When do you leave the relational DB, and what do you gain?"** ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/); [hackajob 2025](https://hackajob.com/talent/technical-assessment/backend-developer-interview-questions-preparation-guide-for-2025?hsLang=en))
- ● **Nightly batch locks Orders and the API returns 500s. What do you change?**
- ● **ACID** (basic at senior level) → "How is durability implemented?" (WAL)
- ● **Normalization vs denormalization: when do you denormalize?**
- ● **Replica is 4s behind; users don't see their own save. Fix it.** → "How do you measure lag well enough to alert on it?"
- ● **Partitioning vs sharding; scale to 10x?**
- ○ **Add a NOT NULL column to a 200M-row table with zero downtime** (expand/contract) → "Backfill is 6h in and a third done. Let it finish?"
- ○ Cosmos DB (Azure-heavy roles only): partition key choice (immutable, so a change means a migration), embed vs reference, the five consistency levels ([MS Learn](https://learn.microsoft.com/azure/cosmos-db/modeling-data))

**Senior looks like:** index for real predicates and sort orders. Default to Read Committed and escalate only for money or inventory. Fix long transactions and missing indexes before reaching for locking tricks. Leave the RDBMS only for a named access pattern, and accept the loss of joins and transactions out loud.

### 7. Caching

- ⭐ **Cache-aside vs write-through vs write-behind: which, and why?** (cache-aside fails safe if Redis is down) ([OneUptime Redis, Mar 2026](https://oneuptime.com/blog/post/2026-03-31-redis-interview-questions-backend-developers/markdown))
- ⭐ **How do you handle a cache stampede / thundering herd?** (single-flight, stale-while-revalidate, soft and hard TTL, TTL jitter, probabilistic early expiry) ([PracHub, Aug 2026](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency))
- ⭐ **How do you keep the cache consistent with the DB after a write?** (invalidate after commit; name the stale-repopulate race)
- ⭐ **Redis eviction policies; LRU vs LFU?**
- ● **What caching options does ASP.NET Core give you?** Output vs response caching; **HybridCache** (L1 + L2 with stampede protection) ([MS Learn](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid))
- ● **When is "just add a cache" the wrong answer?** ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/))
- ● **Redis data types and when to use each; RDB vs AOF on restart**
- ● **Hot key; cache down → fall back to the DB?; cache flushed during a deploy?**
- ○ Redis distributed lock (SET NX EX), pipelining, Redis vs Memcached

Typical follow-ups ([PracHub](https://prachub.com/resources/caching-interview-questions-for-backend-engineers-eviction-stampedes-and-consistency)): "Writes become frequent: what changes?"; "Is stale worse than an error for this data?"; "Which metrics show the eviction policy is wrong?"

**Senior looks like:** start from the source of truth and a per-data-class freshness contract. Treat TTL (freshness) and eviction (memory) as separate controls. Plan cache-down behavior and stampede protection, and measure hit rate per key class. Raising stampede unprompted is itself a signal.

### 8. Messaging

- ⭐ **Kafka vs RabbitMQ (vs Service Bus / SQS): how do you choose?** One author reports being asked this in 9 interviews ([levelup](https://levelup.gitconnected.com/i-was-asked-kafka-or-rabbitmq-in-9-system-design-interviews-07980ee1115c); [Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq))
  → "Why not Kafka for a simple task queue?"; "A bug needs reprocessing. How do you replay?"
- ⭐ **At-most / at-least / exactly-once: is exactly-once real?** Kafka EOS works only Kafka → Kafka ([Hello Interview](https://www.hellointerview.com/blog/kafka-vs-rabbitmq)) → "Where does the guarantee stop when you write to an external DB?"
- ⭐ **How do you preserve ordering, and what breaks it?** (Kafka orders per partition; competing consumers break RabbitMQ order; SQS FIFO orders per group) ([techinterview.org queues](https://www.techinterview.org/post/3233474145/system-design-message-queue-rabbitmq-sqs-kafka-comparison-dead-letter-queue-exactly-once-ordering-backpressure/)) → "How does partition count limit parallelism?"
- ⭐ **Messages fail and redeliver forever. How do you stop it?** (poison message → DLQ) → "Who owns DLQ triage, and how do you replay 500 messages safely?"
- ● **Queue vs topic; how do consumer groups work?**
- ● **Consumers are slower than producers. What happens?** (backpressure, consumer lag)
- ● Kafka internals for Kafka-heavy roles: offsets, rebalancing, partitions vs parallelism
- ○ **Schema change broke a consumer**; ○ **How does trace context survive a hop through RabbitMQ?**
- Gap: Azure Service Bus specifics (sessions, duplicate detection, peek-lock) appeared only in an Azure guide ([Second Talent](https://www.secondtalent.com/interview-guide/azure/)). Prepare them anyway if the JD says Azure.

**Senior looks like:** frame the choice as "a broker that routes and deletes" vs "a log that retains and replays". Assume at-least-once and make every consumer idempotent. Pick partition keys for ordering without creating hot partitions. Treat the DLQ as an owned, alerted triage-and-replay workflow.

### 9. Distributed systems

- ⭐ **A payment was processed twice and the customer charged twice. Why, and the fix?** (at-least-once + idempotent consumer / inbox) ([codewithmukesh microservices](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet))
  → "Where does the dedupe check break with multiple consumer instances?"
- ⭐ **Order saved but OrderPlaced never published. What prevents this?** (outbox / dual-write) → "How does the outbox table grow, and when do you prune it?"
- ⭐ **Why not 2PC? Saga: orchestration or choreography?** ([techinterview.org 2PC/Saga](https://www.techinterview.org/post/3233463498/distributed-transactions-2pc-saga-pattern/)) → "A compensation fails halfway. Now what?"
- ⭐ **Your retries made an outage worse. What was missing?** (backoff, jitter, retry budget, per-attempt timeout, idempotent-only)
- ⭐ **What is a circuit breaker, and how do you add one in .NET today?** (`Microsoft.Extensions.Http.Resilience` standard handler) → "The circuit is open. What does your caller return?"
- ⭐ **Explain CAP. Why is "pick 2 of 3" wrong? What does PACELC add?** ([DesignGurus, Jun 2026](https://designgurus.substack.com/p/15-distributed-systems-concepts-interviewers))
- ⭐ **Strong vs eventual consistency, and the models in between** (read-your-writes, monotonic, causal); "Explain eventual consistency to a PM" → "Which e-commerce reads really need strong consistency?"
- ● **One slow downstream took down checkout. Reconstruct it.** (timeouts, bulkheads, load shedding) → "How does a bulkhead cap the damage in .NET terms?"
- ● **Why does each service need its own DB?** → "Finance needs a report joining orders and payments. Where does it run?"
- ○ Leader election / consensus (Raft, quorum): common in infrastructure roles, occasional for app-level backend roles

**Senior looks like:** name the failure mode, then the guarantee you actually get: "at-least-once plus idempotency", never "exactly once". CAP applies only during a partition. Choose the weakest consistency model that meets the requirement, per data type. Retries are safe only for idempotent operations.

### 10. Architecture

- ⭐ **Monolith vs microservices: what does the trade actually cost?** / "Your CTO wants to split the monolith. Argue against it." ([codewithmukesh](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet))
  → "What evidence would justify the split?"; "The first extracted service needs data the monolith owns"; "Two services are chatty after a boundary mistake"
- ⭐ **How do you structure a large .NET solution? Clean Architecture, repository, CQRS: when are they too much?**
- ⭐ **What is CQRS, and where does it earn its keep?** → "Projection logic had a bug for a week. How do you rebuild the read store?"
- ● **Where does one service end and another begin?** (bounded context or business capability, not entity)
- ● **Migrate a monolith without stopping delivery** (strangler fig; data moves last); "a .NET Framework 4.8 monolith and a modernization mandate"
- ● **DDD in .NET: when is it worth the overhead?**
- ● **Should two services share a library?** (share contracts, not domain logic) → "How do you ship a breaking change to a contracts package?"
- ○ Judgment: "You inherited three competing patterns. First month?"; "The architecture is wrong and a rewrite is off the table" ([codewithmukesh senior .NET](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/))

**Senior looks like:** microservices are an organizational problem first. Default to a modular monolith and extract with evidence. Apply CQRS and DDD where they pay, not everywhere. Never recommend a rewrite as the opening move.

### 11. Testing

- ⭐ **What makes a test a unit test in C#, and what's usually mislabeled as one? What's an integration test?** ([jopr, Mar 2026](https://jopr.org/blog/detail/part10-testing-dotnet-interview-questions))
- ● **What do you run real (DB, cache, queue) vs fake? Why is an in-memory DB often a bad choice?** ([MS Learn integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests))
- ● **Testcontainers for SQL Server / Postgres / Redis / Kafka** → seeding without slow, coupled tests; isolating state between tests ([Docker guide](https://docs.docker.com/guides/testcontainers-dotnet-aspnet-core/))
- ● **WebApplicationFactory: testing endpoints, middleware and auth policies** → "How do you avoid tests that pass only because auth is accidentally off?"
- ● **Dummy vs stub vs mock vs fake vs spy; avoid testing implementation details; common test smells**
- ● **A dependency upgrade broke prod but every test passed. What was missing?** (contract tests / Pact) → "Which dependencies deserve one?" ([Microsoft ISE](https://devblogs.microsoft.com/ise/pact-contract-testing-because-not-everything-needs-full-integration-tests/))
- ○ Test pyramid vs testing trophy (pure-definition pyramid questions are fading at senior level)

**Senior looks like:** design business logic so it can be tested without infrastructure, use real dependencies (Testcontainers) over in-memory fakes, keep CI fast and deterministic, share one WebApplicationFactory setup, and use contract tests to catch cross-service breaks.

### 12. Performance and observability

- ⭐ **Memory climbs all day and drops on restart. Find the leak.** ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/))
  → "What holds a million `byte[]`?"; "Process is 8 GB but the heap snapshot is 2 GB": managed vs native leak
- ⭐ **Production is slow: no debugger, no deploy. Find and fix it.**
- ● **Prove your change made it 3x faster.** (BenchmarkDotNet; why microbenchmarks lie) → "Benchmark says 3x, production shows nothing. Why?"
- ● **Logs are 40 GB/day and you still can't say why one request was slow.** (structured logs, correlation IDs, distributed tracing with OpenTelemetry / `Activity`)
- ○ **Which four numbers go on the dashboard?** (golden signals) → "How do you set a p99 alert threshold?"
- ○ **p50 is 40 ms, p99 is 6 s. Where do you look?** → "The slow requests all belong to one tenant"
- ○ **A bug shows once a week in prod, never locally** → "Timestamps match the nightly job. Prove causation."

**Senior looks like:** measure before acting, and escalate tools in order: `dotnet-counters` → `dotnet-stack` → `dotnet-trace` → `dotnet-gcdump` → `dotnet-dump`. Use golden-signal dashboards, not host metrics, and check the DB and round trips before adding a cache. Red flags: "add memory or auto-restart", "just check the logs", Stopwatch benchmarks ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)).

### 13. Cloud / Azure

- ⭐ **App Service vs Container Apps vs Functions vs AKS: how do you choose?** (control vs operational overhead; AKS means at least 6 nodes in production) ([MS Learn compute decision tree](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree))
  → "Which Functions plan?" (Flex Consumption); "What concrete reason pushes you to AKS?"; ● "How does Container Apps scale, and what's a revision?" (KEDA, scale to zero)
- ⭐ **Managed identities: system- vs user-assigned? How does an AKS pod authenticate to Azure?** (Workload Identity; pod-managed identity is deprecated, and mentioning it "signals outdated knowledge") ([Second Talent, Oct 2026](https://www.secondtalent.com/interview-guide/azure/))
- ⭐ **Design an Azure app to survive a region outage.** Start from RTO/RPO; active-active vs active-passive; zones vs availability sets
  → "Front Door vs Traffic Manager vs App Gateway vs Load Balancer?"; "Have you tested failover?"
- ● **How should an app read Key Vault secrets?** (narrowest data-plane role; RBAC is now the default; best is no secret at all)
- ● **Private endpoint vs service endpoint; make an App Service private both inbound and outbound** → "Why does name resolution fail?" (missing private DNS zone)
- ● **Cut the Azure bill for a running system** (measure first; reservations, Spot, auto-pause; watch egress) → DTU vs vCore
- ○ Service Bus vs Event Grid vs Event Hubs; Azure RBAC vs Policy; app registration vs enterprise app; pipelines under mandatory MFA (workload identity federation); NSG / Firewall / hub-and-spoke; in-process Functions retirement

**Senior looks like:** start from RTO/RPO and the team's capacity to operate it. Default to managed identity, private endpoints and IaC, and push back on stored connection strings. "An untested failover is not a design." Knowing what was recently deprecated is a signal in itself.

### 14. Containers and Kubernetes

- ⭐ **Liveness vs readiness probes** ([DataCamp, Jun 2026](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org K8s 2026](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/))
  → "A slow-starting app keeps getting killed" (startup probe); "Should liveness check the DB?" (no: that causes restart loops)
- ⭐ **Rolling updates, rollbacks, zero-downtime deploys** → maxSurge/maxUnavailable; readiness gates the traffic; `rollout undo`
- ⭐ **Service types, Ingress; Gateway API vs Ingress**
- ⭐ **Pod vs Deployment vs StatefulSet**
- ● **Requests vs limits; what happens over the memory limit?** (OOMKilled; set the memory limit equal to the request)
- ● **ConfigMaps and Secrets; are Secrets encrypted?** (base64 only by default; etcd encryption or Key Vault CSI / Workload Identity)
- ● **HPA autoscaling** (with the cluster autoscaler on AKS)
- ● **CrashLoopBackOff / ImagePullBackOff / Pending: debug them**
- ● **Image vs container; CMD vs ENTRYPOINT; multi-stage builds and layer caching**
- ● **Blue-green / canary on Kubernetes** (the sources had thin answers here; know weighted traffic split via ingress or mesh, Argo Rollouts / Flagger)
- ○ Sidecars, init containers, PDBs, taints/tolerations, NetworkPolicies, ResourceQuota, zero-downtime AKS upgrades

**Senior looks like:** explain how probes, requests/limits and rollout settings interact, and name the Secrets-at-rest gap with a concrete fix.

### 15. CI/CD and DevOps

- ⭐ **Rolling vs blue-green vs canary; how do you get zero-downtime releases?** ([Toptal DevOps](https://www.toptal.com/developers/devops/interview-questions); [KodeKloud 2026](https://kodekloud.com/blog/devops-interview-questions/)). Azure: slots (App Service, Functions), revisions (Container Apps), rolling updates (AKS)
- ⭐ **How do you change the DB schema without downtime?** (expand → migrate/backfill → contract, each phase reversible) ([MS Azure SQL blog, Sep 2026](https://devblogs.microsoft.com/azure-sql/schema-change/))
  → "Roll back when the migration already ran?"; "Rename a column live"; "How do you know no readers remain?" (the last two are inferred, not seen verbatim)
- ● **CI vs continuous delivery vs continuous deployment**
- ● **IaC: how do you manage Terraform state?** (remote, locked, one per environment, `plan` in CI) ([startup.jobs](https://startup.jobs/interview-questions/devops-architect)); ○ Bicep vs ARM vs Terraform
- ● **Roll back a bad release; what are feature flags for?** (decouple deploy from release; kill switch; remove stale flags)
- ○ Centralized logging; design a self-healing service

**Senior looks like:** every schema change is backward-compatible, so an app rollback is always safe. Flags separate deploy from release, and Terraform state isolation and locking are treated as first-class.

### 16. AI / LLM engineering (for backend roles)

- ⭐ **Explain RAG. Why RAG instead of fine-tuning?** (ingest → retrieve → augment → generate; freshness favors re-indexing) ([UPenn Career Services 2026](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/); [DataCamp RAG](https://www.datacamp.com/blog/rag-interview-questions))
- ⭐ **Chunking strategies and chunk size** (fixed vs recursive vs semantic) → "Overlap produces duplicate results"
- ⭐ **What is an embedding?** → cosine vs dot product; ● hybrid search + re-ranking; ○ HNSW vs IVF (more likely in AI-engineer loops)
- ⭐ **Retrieval returns irrelevant results despite high similarity. Debug it.** (isolate each stage; most wrong answers come from retrieval) ([GitHub AI-eng questions](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions))
- ⭐ **Hallucinations: mitigate and measure** → "It hallucinates even with the right context"; "What about questions the KB can't answer?" (abstain)
- ⭐ **How do you evaluate an LLM feature with no single right answer? How do you catch regressions on a prompt change or model swap?** → "LLM-as-judge failure modes?" (validate the judge against human labels)
- ⭐ **Prompt injection, direct vs indirect; defend an agent that reads untrusted email and can call tools** (least privilege, privileged actions in code, human approval, label untrusted content) ([OWASP LLM01:2025](https://genai.owasp.org/llmrisk/llm01-prompt-injection/))
- ⭐ **Agent vs a single LLM call; tool calling; structured output vs function calling; when does the loop stop?** → "Wrong tool / wrong params / infinite loop / over budget"
- ⭐ **LLM costs are too high. Cut them without hurting quality.** (model routing, caching, token budgets, fallbacks) → "p99 doubled after a deploy"
- ● **What is MCP, and how does it differ from function calling?** (function calling is how the model emits a call; MCP is how the app discovers and connects tools and data) → tools vs resources vs prompts; securing an MCP server ([DataCamp MCP, Jul 2026](https://www.datacamp.com/blog/mcp-interview-questions))
- ● **Guardrails: input, output and agent actions** (framed as risk management)
- ● **How do you use AI coding assistants, and how do you make sure the output is correct and secure?** (also tested live in AI-allowed rounds) ([IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews); [Canva](https://canva.dev/blog/engineering/yes-you-can-use-ai-in-our-interviews))

**Added after checking against your resume and M22–M25** (not source-counted; likely because you list Azure OpenAI, structured output, embeddings, moderation):
- **Tokens, context window, temperature / top-p: why does the same prompt give different answers?** → "How do you make output repeatable enough to test?"
- **How do you get reliable JSON out of a model?** (structured output / JSON schema, then still validate in code, retry or fall back) → "The model returns a valid but wrong value"
- **Azure OpenAI in production:** deployments, TPM/RPM quotas and 429s (backoff, Retry-After), provisioned vs pay-as-you-go, content filters, managed identity instead of keys, what happens to your prompts (not used for training; Azure Government) → "Your quota is hit during the daily run"
- **Natural language → query or filter: how do you make it safe?** (model picks from an allowlist of fields/operators, code builds a parameterized query, never raw SQL, permissions applied after) → "A user asks for data they can't see"
- **Using an LLM to classify (your triage tool): how do you know it's right?** (labelled set, agreement rate, confidence threshold, human review queue for low confidence) → "Accuracy drops after a model upgrade"
- **Which embedding model, hosted or self-hosted (ONNX)? What happens when you change it?** (re-embed everything; version the index; dual-write during switch-over)
- **Where do vectors live: pgvector vs Azure AI Search vs a dedicated vector DB? How do you combine a filter with vector search?** (pre- vs post-filtering, tenant filter always applied)
- **Retrieval quality levers:** hybrid search + RRF, re-ranking, query rewriting, metadata filters → "Why RRF instead of blending scores?"
- **Semantic caching: when is it safe?** (scope by tenant and permissions; a near-match can return the wrong answer) → "How do you invalidate it?"
- **Streaming responses:** why stream (time to first token), SSE, what happens to guardrails and logging mid-stream
- **PII and data boundaries:** redact before the call, what gets logged, keeping regulated data inside the boundary
- **Agent vs workflow; orchestrator–worker multi-agent; short- vs long-term memory** → "When is a fixed workflow better than an agent?" (most of the time)
- **Observability for LLM features:** trace each call (prompt version, model, tokens, cost, latency, tool calls), cost per request / per resolved task
- **How do you test LLM code in CI?** (fake model for unit tests, golden set + thresholds for evals, gate releases on critical cases)
- **Fine-tuning vs prompting vs RAG: when would you actually fine-tune?** (style/format/narrow tasks, not facts; LoRA in one line)
- **Content moderation pipeline (your two-layer moderation):** cheap filter first, model second, false-positive handling, appeals
- **Model selection and fallback:** routing easy vs hard requests to cheap vs strong models; another provider or a degraded mode on outage

**Senior looks like:** measure first (an eval set, with retrieval scored separately from generation), treat the model as an untrusted user, make token and latency budgets explicit, and with coding assistants plan first, read every line and write a test.

---

### Added after resume review (17–31)

These are not source-counted. They come from two places: areas any senior .NET screen asks that the compilations missed (17–21), and areas your resume invites (22–31). In a hiring-manager round the resume areas are often **more** likely than some ⭐ items above, because the interviewer drills into what you wrote.

### 17. OOP, SOLID and design patterns
- **Explain SOLID with an example from your code.** → "Which principle do you break most, and when is that fine?"
- **Interface vs abstract class** (default interface methods since C# 8) → "When would you pick an abstract class today?"
- **Composition vs inheritance** → "Show a case where inheritance hurt you"
- **DI vs service locator; why is service locator an anti-pattern?**
- **Strategy, Factory, Decorator, Observer, Adapter: when would you use each?** → "Where does .NET itself use Decorator?" (streams, `DelegatingHandler`)
- **Repository + Unit of Work on top of EF Core: worth it?** (DbContext already is both)
- **Singleton pattern vs singleton DI lifetime**
- **Senior looks like:** patterns named only after the problem, with the cost of each abstraction.

### 18. Networking fundamentals
- **What happens when you type a URL and press Enter?** (DNS → TCP → TLS → HTTP → LB → app → back)
- **How does the TLS handshake work? What is certificate validation checking?**
- **HTTP/1.1 vs HTTP/2 vs HTTP/3** (multiplexing, head-of-line blocking, QUIC)
- **L4 vs L7 load balancer; Azure Load Balancer vs Application Gateway vs Front Door**
- **WebSockets vs SSE vs long polling**
- **What is a CDN, and what should not be cached there?**
- **Senior looks like:** you can trace one request across every hop and say where latency and failures come from.

### 19. Rapid-fire SQL
- **INNER vs LEFT vs FULL join; WHERE vs HAVING**
- **Window functions:** `ROW_NUMBER`, `RANK`, running totals → "Top 3 orders per customer"
- **Find the 2nd highest salary / remove duplicate rows**
- **Stored procedures vs ORM: when do you still use a proc?**
- **Temp table vs table variable vs CTE**
- **Why is `SELECT *` or a function on an indexed column slow?** (non-sargable)
- **Senior looks like:** write it, then say how it behaves on 100M rows.

### 20. Git and team practice
- **Trunk-based vs GitFlow; which for a team shipping daily?**
- **Merge vs rebase vs squash**
- **What do you look for in a code review? How do you keep reviews fast?**
- **How do you enforce standards?** (analyzers, `.editorconfig`, PR templates, CI checks)
- **Senior looks like:** process tied to delivery speed and defect rate, not personal taste.

### 21. Reliability: SLOs and incidents
- **SLI vs SLO vs SLA; what is an error budget used for?**
- **Walk me through how you handle a production incident.** (detect → mitigate first → communicate → root cause → postmortem)
- **What goes in a blameless postmortem?** → "How do you make sure action items get done?"
- **MTTD / MTTR: how do you reduce them?** (alerts on symptoms, runbooks, rollback)
- **Senior looks like:** restore service first, find the cause second, and change the system so it can't recur.

### 22. Security beyond OWASP (Citrix vulnerabilities, FedRAMP)
- **What is command injection, and how do you prevent it?** (no shell, argument lists, allowlists)
- **What is a TLS certificate validation bypass? Why do people add one, and what's the safe fix?** → mTLS: who validates whom
- **IDOR / authorization bypass: how do you prevent them systematically?** (ownership checks in one place, policy-based auth, tests per endpoint)
- **SAST vs DAST vs SCA; container image scanning (Trivy); how do you triage a CVE?** (CVSS + reachability + exposure)
- **Encryption at rest vs in transit; what is FIPS-validated crypto?**
- **What is FedRAMP (Moderate vs High) in one sentence? Which controls affect developers?** (audit logging, least privilege, boundary, vulnerability SLAs)
- **Secrets rotation without downtime**
- **Senior looks like:** fix the class of bug, not the instance, and prove it with a test.

### 23. Multi-cloud
- **Azure ↔ AWS ↔ GCP equivalents:** managed identity vs IAM role vs service account; Blob vs S3 vs GCS; AKS vs EKS vs GKE; Key Vault vs Secrets Manager
- **Why multi-cloud, and what does it cost?** (skills, tooling, egress, lowest-common-denominator)
- **How do you keep IaC and policy consistent across clouds?**
- **Senior looks like:** multi-cloud for a concrete reason (customer, compliance), not by default.

### 24. Terraform and policy as code
- ⭐ **What is Terraform state, why keep it remote, and how does locking work?** (Azure Storage blob lease / S3 + DynamoDB) → "State contains secrets. Now what?" (encrypt, restrict access, mark outputs sensitive)
- ⭐ **`plan` vs `apply`; how does Terraform decide to update in place vs replace?** (`-/+` forces replacement) → "A plan shows your database will be replaced. What do you do?"
- ⭐ **Someone changed a resource in the portal. What happens on the next plan, and how do you prevent drift?** (scheduled plan to detect, policy to deny manual changes)
- ⭐ **How do you structure Terraform for dev / test / prod?** (separate state per env; directories + tfvars vs workspaces, and why workspaces are risky for prod)
- **Modules: when do you create one, and how do you version it?** (inputs/outputs, pinned versions, a private registry)
- **`count` vs `for_each`: why does removing one item with `count` recreate others?** (index shift)
- **Bring existing resources under Terraform** (`import` blocks) → **rename a resource without destroying it** (`moved` blocks)
- **Lifecycle rules:** `prevent_destroy`, `create_before_destroy`, `ignore_changes` → "When is `ignore_changes` a smell?"
- **Implicit dependencies vs `depends_on`; resources vs data sources**
- **Provider and version pinning; what's in `.terraform.lock.hcl`?**
- **Terraform in CI/CD:** fmt / validate / tflint / Checkov → plan as a PR comment → approval → apply the **saved** plan; OIDC (workload identity federation) instead of stored secrets
- **Secrets in Terraform:** reference Key Vault, don't put values in tfvars; what still ends up in state
- **Terraform vs Bicep/ARM vs Pulumi; Terraform vs Ansible** (provisioning vs configuration)
- **Azure Policy effects: deny vs audit vs modify vs deployIfNotExists; how do you test a policy before enforcing it?** (audit first, scope to a test subscription) → "A policy blocked prod deploys. How do you roll it back?"
- **Senior looks like:** state treated as critical data, every change reviewed as a plan, nothing applied from a laptop, and drift detected rather than discovered.

### 25. Migrating .NET Framework to modern .NET
- **What changed from .NET Framework to .NET (Core) 8?** (cross-platform, DI/config built in, no System.Web, no AppDomains/remoting)
- **What replaces WCF?** (gRPC, REST, CoreWCF for lift-and-shift)
- **How do you migrate a large app without a big-bang rewrite?** (strangler fig, YARP, .NET Standard libraries, upgrade assistant)
- **Windows vs Linux containers; what blocks moving to Linux?** (Windows-only APIs, file paths, case sensitivity, registry)
- **Senior looks like:** migrate in slices behind a router, with a rollback for each slice.

### 26. Search (Solr → Azure AI Search)
- **How does an inverted index work? What do analyzers / tokenizers do?**
- **Why is a leading-wildcard search slow, and what do you do instead?** (n-grams, reverse tokens)
- **How is relevance scored?** (BM25; boosting) → "Users say results are wrong. How do you tune?"
- **How do you keep a search index in sync with the database?** (change tracking / CDC, outbox, indexer, full rebuild + alias swap)
- **Keyword vs vector vs hybrid search; RRF**
- **Security trimming: how do you stop users seeing documents they can't access?**
- **Senior looks like:** relevance measured on real queries, and a zero-downtime rebuild plan.

### 27. SignalR and real-time
- **How does SignalR choose a transport?** (WebSockets → SSE → long polling)
- **How do you scale SignalR to many servers?** (Redis backplane vs Azure SignalR Service; sticky sessions)
- **How do you authenticate a WebSocket connection?** (token in query string, short-lived)
- **A client reconnects: how does it catch up on missed messages?**
- **Senior looks like:** connections are cheap to drop and state lives outside the hub.

### 28. NServiceBus and RabbitMQ
- **RabbitMQ exchange types: direct vs topic vs fanout vs headers**
- **Acks, prefetch and what happens when a consumer crashes mid-message**
- **NServiceBus recoverability: immediate vs delayed retries, error queue** → "How do you replay from the error queue?"
- **NServiceBus outbox: what problem does it solve?** (exactly-once *processing* effect via dedup + one transaction)
- **NServiceBus sagas: when do you use one?** (long-running process with timeouts)
- **Senior looks like:** every handler idempotent, and someone owns the error queue.

### 29. Multi-tenancy (SaaS)
- **Shared DB vs schema per tenant vs DB per tenant: how do you choose?**
- **How do you guarantee one tenant never sees another's data?** (tenant from the token, global query filter, row-level security, tests)
- **Noisy neighbour: one tenant hogs resources. What do you do?** (per-tenant rate limits, move to dedicated)
- **Moving a tenant between databases with no downtime**
- **Senior looks like:** isolation enforced in more than one layer.

### 30. Automation and scripting
- **Your script calls a cloud API and gets 429s. What do you do?** (Retry-After, backoff, smaller batches)
- **Paging through 14K resources reliably** (continuation tokens, checkpointing, partial failure)
- **Scheduled job options: Task Scheduler vs Azure Automation runbook vs Functions timer vs Container Apps job** → "Who notices if it doesn't run?" (heartbeat alert)
- **Making a cleanup / delete job safe** (dry run, tags, retention, soft delete)
- **Senior looks like:** every scheduled job is idempotent, observable and safe to re-run.

### 31. CI/CD tools you list
- **App Service deployment slots: how does a slot swap give zero downtime? What is slot-sticky config?**
- **Jenkins vs TeamCity vs Azure DevOps vs GitHub Actions: what's the same, what differs?** (agents, artifacts, YAML vs UI)
- **Build once, deploy many: why promote the same artifact?**
- **What made your pipeline go from 10 minutes to 2?** (caching, parallel stages, skipping unchanged parts)
- **Senior looks like:** pipelines as code, the same artifact through every environment, and a one-click rollback.

---

### 32. From Reddit (Jun–Dec 2026 threads)

A scrape of about 90 recent threads (r/csharp, r/dotnetjobs, r/developersIndia, r/cscareerquestions(uk), r/interviews, r/softwarearchitecture, r/EngineeringManagers) for senior .NET / backend interviews. These are first-hand reports and interviewer comments, so they add the **format** of the rounds more than new topics:

- **A code-review round is common for senior .NET.** You read code and talk through what you'd change and why. Typical smells:
  - `.Result` / `.Wait()` and `async void`
  - `new HttpClient()` per call, and no `CancellationToken` or timeout
  - N+1 queries
  - SQL built by string concatenation
  - swallowed exceptions
  - captive dependencies and static mutable state
  - secrets in logs

  Interviewers say they want to hear you **narrate while reading** and state your preferences and tools.
- **"Write what you just described."** One interviewer asked the candidate to write the CI/CD YAML pipeline and the EF configuration they had just explained. Be able to sketch a basic multi-stage YAML pipeline, a DI registration, an EF Fluent API config and a middleware from memory.
- **"How would you integrate a third-party API?"** An interviewer said they're listening for specific words: a wrapper service, typed `HttpClient` via `IHttpClientFactory`, timeouts, retry with backoff, circuit breaker, caching, logging/correlation IDs, and idempotency for writes. Most candidates gave one-word answers.
- **"A page is slow at certain times of the day. You've been given the ticket. What do you do?"** Reported for a UK senior .NET role, together with **"What is `async` for? What happens under the hood?"** That candidate was told **bonus points for knowing the async changes in .NET 11** (runtime-handled async), so know what's new in .NET 10/11.
- **Cloud is assumed.** Expect questions on the cloud you used, plus saga/orchestration, resilience, how you handled payments, and calling Kafka or a queue from your app.
- **Senior screens drill into your own projects:** your technology choices, trade-offs, how the components interact, and the key mechanisms one or two levels deep. Interviewers say they probe until you say "I don't know", and they value that answer over bluffing. Your 012–014 deep dives cover this.
- **10+ years:** DDD and architecture questions show up even at service companies.
- **AI-era rounds:**
  - reviewing a PR from their stack (around 50 minutes)
  - a work sample built with AI that you must defend, sometimes including the prompts you used
  - one candidate reported being watched while running several coding-agent sessions in parallel

  Phase 6 (M26–M27) covers this.
- **Still asked as warm-ups:** abstract class vs interface, and async/await basics. Interviewers say not knowing them is an immediate "not senior".

---

### The 15 to rehearse first

If time is short, these questions appear as ⭐ across the most areas and chain into the rest:

1. async deadlock / thread pool starvation ("CPU at 15%")
2. captive dependency (scoped in singleton, DbContext in a BackgroundService)
3. middleware order and middleware vs filter
4. GC generations, LOH, and finding a memory leak
5. EF N+1, tracking, IQueryable vs IEnumerable
6. isolation levels and the lost update (RowVersion)
7. slow query in prod (plans, statistics, indexes)
8. cache-aside + stampede + invalidation
9. Kafka vs RabbitMQ, ordering, DLQ
10. charged twice (at-least-once + idempotency) and outbox
11. Saga vs 2PC; retries with jitter + circuit breaker
12. JWT revocation, refresh rotation, SPA token storage, BOLA
13. monolith vs microservices, CQRS "when too much"
14. liveness vs readiness + expand/contract migrations
15. RAG pipeline, evals, prompt injection

For each one, prepare three levels: **the mechanism**, **how you'd detect it in production (tool or metric)**, and **a constrained twist** (N instances, a third-party library you can't change, failure halfway through, no deploy allowed).

### Conclusion

The useful finding is not the list itself but how stable it is. Every area's core holds only 4–8 questions, and they converge on the same senior move: say which guarantee you actually get, which failure mode remains, and how you would see it in production. That means prep effort pays off best on failure narratives (a double charge, a stuck consumer, a stolen token, a starved thread pool) rather than on breadth of definitions. The second lever is being current: .NET 8–10 features (keyed services, HybridCache, IExceptionHandler, DATAS, ExecuteUpdate) and recent Azure changes (Workload Identity, Key Vault RBAC default) are cheap to learn and are what interviewers use to tell current experience from dated experience.

What remains unknown: none of this is measured interview data. The labels count overlap across prep sites, with one author over-represented and no first-hand Reddit, Blind or Glassdoor logs. Topics the sources barely covered (ProblemDetails error contracts, Azure Service Bus sessions and duplicate detection, RCSI vs SNAPSHOT, health checks, Kubernetes canary tooling) are plausible in .NET/Azure loops. Absence from these lists says more about the compilations than about interviewers, so give them a quick pass if the job description points that way.
