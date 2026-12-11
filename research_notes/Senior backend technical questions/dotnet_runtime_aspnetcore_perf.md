# Senior .NET/C# Backend Technical Questions: Runtime, ASP.NET Core, EF Core, Performance and Observability (2025–2026)

Source key, used for the frequency signal:
- **[M35]** Mukesh Murugan, "35 Senior .NET Developer Interview Questions That Actually Get Asked in 2026" (Aug 9, 2026) — https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/
- **[MA]** Mukesh Murugan, "30 ASP.NET Core Interview Questions That Actually Get Asked in 2026" (updated Aug 9, 2026) — https://codewithmukesh.com/blog/aspnet-core-interview-questions/
- **[ME]** Mukesh Murugan, EF Core interview questions (updated Aug 9, 2026) — https://codewithmukesh.com/blog/efcore-interview-questions/
- **[MD]** Mukesh Murugan, .NET interview questions hub (updated Aug 9, 2026) — https://codewithmukesh.com/blog/dotnet-interview-questions/
- **[T]** Toptal, "Top 78 Technical .NET Interview Questions & Answers [2026]" (no date on page; only Q1–64 read) — https://www.toptal.com/dot-net/interview-questions
- **[TI]** techinterview.org, "C# Interview Questions: .NET, LINQ, async/await, and Memory Management" (Apr 16, 2026) — https://www.techinterview.org/post/3233460818/csharp-interview-questions/
- **[K]** Khalid Abuhakmeh, "ASP.NET Core Interview Questions and Answers" (first published 2022, updated Oct 17, 2026) — https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers
- **[D]** Libin Tom Baby, "Core .NET concepts you must nail in a senior interview", DEV (Sep 3, 2025) — https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74
- **[MS-DI]** Microsoft Learn, DI guidelines (updated 2026-12-08) — https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines

**How the frequency signal was set:** **Very common** = the question appears in 4 or more of the independent compilations above (or 3, plus Microsoft docs or search-snippet sources); **Common** = 2–3; **Occasional** = 1. This counts how often a question appears across compilations. It is not measured interview data. Four of the eight sources are by one author (Mukesh Murugan), so there is a bias toward his framing. I reached no Reddit, Blind or Glassdoor threads with readable question text (see Gaps).

---

## Which questions recur most across interview-question compilations, candidate reports, and hiring guides for senior .NET roles?

### Takeaway
The questions that recur most are: async/await internals with sync-over-async deadlocks and thread pool starvation; DI lifetimes and the captive dependency (scoped in a singleton, including DbContext in middleware or a BackgroundService); the middleware pipeline and its order; GC generations and the LOH; value vs. reference types and boxing; IEnumerable vs. IQueryable with deferred execution; EF Core N+1, change tracking and AsNoTracking; and diagnosing memory leaks or slow endpoints in production. In 2026, compilations say the framing has moved from "define X" to scenarios ("API times out but CPU is 15%, what's happening?").

### Cited Findings

**Framing trend**
- In 2026, .NET interview questions are described as "scenario questions, not definitions"; the senior set is said to cover GC, thread pool starvation and production diagnostics — [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/)
- "A strong internals answer names the mechanism, then the consequence", then states your default — [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/)
- Khalid's FAQ names the most common topics: DI lifetimes, the middleware pipeline, .NET vs. .NET Framework, EF change tracking, async/await mechanics, and at least one practical debugging scenario. He presents the async deadlock and N+1 questions as senior-level separators. This is the author's experience, not hiring data — [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers)
- Glassdoor snippets for senior .NET roles in 2025 mention API versioning, authentication, EF, DI, middleware and unit testing, described as "practical and aligned with real-world project scenarios". I saw only search snippets, not the full reports — [Glassdoor](https://clear.glassdoor.nl/Interview/senior-net-developer-interview-questions-SRCH_KO0,20_IP43.htm)
- startup.jobs' senior question bank includes "handle async/await and concurrency in ASP.NET Core services without deadlocks or thread starvation" — [startup.jobs](https://startup.jobs/interview-questions/senior-net-developer)

### (A) C# language and .NET runtime

| Question (as an interviewer asks it) | Frequency | Sources |
|---|---|---|
| How does async/await work under the hood? What does the compiler generate? (state machine; the thread is released during I/O) | Very common | [T](https://www.toptal.com/dot-net/interview-questions), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers), [LinkedIn list "36 C# Questions"](https://nl.linkedin.com/in/bauketeerenstra) |
| What happens when you call `.Result` / `.Wait()` on a Task? What's a common cause of async deadlocks? | Very common | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [T](https://www.toptal.com/dot-net/interview-questions) (Q25), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74), [startup.jobs](https://startup.jobs/interview-questions/senior-net-developer) |
| How do the GC generations work? What lands on the LOH, and why does it hurt? How do you reduce GC pressure? | Very common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q4, Q5), [T](https://www.toptal.com/dot-net/interview-questions) (Q3), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [howcsharp](https://www.howcsharp.com/242/c-interview-questions-and-answers-for-senior-developers.html) |
| Value types vs. reference types: memory layout and performance impact? | Very common | [T](https://www.toptal.com/dot-net/interview-questions) (Q4), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [howcsharp](https://www.howcsharp.com/242/c-interview-questions-and-answers-for-senior-developers.html), [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/) |
| What happens when you box a value type, and why should you care? (including a struct used through an interface) | Common | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), search summary of C# lists |
| `ConfigureAwait(false)`: when and why? Do you need it in ASP.NET Core? | Common | [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74), [Microsoft ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/) |
| Task vs. ValueTask (vs. IAsyncEnumerable): when is ValueTask beneficial? | Common | [T](https://www.toptal.com/dot-net/interview-questions) (Q6), [c-sharpcorner](https://www.c-sharpcorner.com/article/what-is-the-difference-between-task-and-valuetask-in-c-sharp), dev.to/bytehide async Q&A |
| When does a LINQ query actually execute? (deferred execution, multiple enumeration) | Very common | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [T](https://www.toptal.com/dot-net/interview-questions) (Q46), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q5 IQueryable) |
| Record vs. class: when do you use a record? What if you override Equals on a record? (plus record struct vs. struct) | Common | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [T](https://www.toptal.com/dot-net/interview-questions) (Q8, Q61), [EPAM](https://anywhere.epam.com/en/blog/senior-net-developer-interview-questions) |
| `Span<T>` and `Memory<T>`: why do they matter, and why can't Span cross an await? | Common | [T](https://www.toptal.com/dot-net/interview-questions) (Q53), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/) |
| You see `async void` in a code review. Why do you flag it? | Occasional | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/) |
| Task vs. Thread? Concurrency vs. parallelism? | Common | [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [T](https://www.toptal.com/dot-net/interview-questions) (Q2) |
| Pick between `lock`, `SemaphoreSlim` and `Interlocked` for a shared counter, and defend the choice | Common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q9), [T](https://www.toptal.com/dot-net/interview-questions) (Q58) |
| `ConcurrentDictionary.GetOrAdd` ran your factory twice. Why? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q10) |
| Call a downstream API 500 times without taking it down (bounded concurrency) | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q11) |
| What is a CancellationToken and how should it flow? | Occasional | [T](https://www.toptal.com/dot-net/interview-questions) (Q24) |
| Channels vs. ConcurrentQueue? | Occasional | [T](https://www.toptal.com/dot-net/interview-questions) (Q54) |
| Server GC vs. Workstation GC: which is your API running, and does it matter? What is DATAS? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q2, Q3); "Workstation vs Server GC" also on [LinkedIn list](https://nl.linkedin.com/in/bauketeerenstra) |
| Nullable reference types: what problem do they solve? | Occasional | [T](https://www.toptal.com/dot-net/interview-questions) (Q49) |
| Generics vs. object; `throw` vs. `throw ex`; var vs. dynamic; pattern matching C# 8–12; source generators; Native AOT | Occasional (mostly mid-level filler) | [T](https://www.toptal.com/dot-net/interview-questions) (Q9, Q10, Q14, Q35, Q39, Q48) |
| IDisposable / who disposes container-created services? | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q15); mechanics in [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines) |
| Delegates/events | No 2025–2026 senior compilation I read listed these explicitly (see Gaps) | — |

### (B) ASP.NET Core

| Question | Frequency | Sources |
|---|---|---|
| Transient vs. scoped vs. singleton: what does each mean for state and concurrency? | Very common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q11), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers), [T](https://www.toptal.com/dot-net/interview-questions) (Q11), [EPAM](https://anywhere.epam.com/en/blog/senior-net-developer-interview-questions), Glassdoor snippets |
| You inject a scoped service into a singleton. What happens? (captive dependency, scope validation) | Very common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q12), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q9), [T](https://www.toptal.com/dot-net/interview-questions) (Q11 "bugs from mixing lifetimes"), [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines), [c-sharpcorner](https://www.c-sharpcorner.com/blogs/understanding-captive-dependencies-in-net-with-a-realtime-example) |
| What is middleware and how does the pipeline execute a request? Give me the correct order and explain why it matters | Very common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q5, Q6), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q4), Glassdoor snippets, [hyring](https://hyring.com/jobseeker-toolkit/interview-questions/technical/asp-net) |
| Middleware or a filter: how do you decide? What's the filter order? | Very common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q20, Q21), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q18), [T](https://www.toptal.com/dot-net/interview-questions) (Q15) |
| Your custom middleware needs a scoped service. Why can't you inject it in the constructor? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q10), [besthub](https://www.besthub.dev/articles/why-you-can-t-inject-scoped-services-in-middleware-constructors-and-how-to-fix-it-6752bf332a7b) |
| Your BackgroundService needs a DbContext. Why is injecting it a trap, and how does shutdown work? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q29), [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q2) |
| `IOptions` vs. `IOptionsSnapshot` vs. `IOptionsMonitor`; why not inject IConfiguration everywhere? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q17), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q20) |
| Two config sources set the same key. Which wins? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q16), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q19) |
| How do you make bad config fail at startup? (ValidateOnStart) | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q18) |
| Where should secrets live? | Common | [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q34), [T](https://www.toptal.com/dot-net/interview-questions) (Q27) |
| Kestrel vs. IIS / reverse proxy: how is your app actually served? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q3), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q5) |
| What is the Generic Host, and why does a web app share it with a Worker Service? Walk me through CreateBuilder → app.Run() | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q1, Q4), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q6), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74) (Program vs. Startup) |
| Minimal APIs vs. controllers (vs. Razor Pages): when do you choose each? Endpoint filters? | Very common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q22, Q24), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q13), [T](https://www.toptal.com/dot-net/interview-questions) (Q56), [hyring](https://hyring.com/jobseeker-toolkit/interview-questions/technical/asp-net) |
| How does model binding decide where to read a parameter from? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q23), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q14) |
| What are keyed services (.NET 8) and when would you use them? | Common | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q14), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q10) |
| You register the same interface three times. What does resolving it give you? | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q13) |
| What is HttpContext, and why is capturing it a bug? Current user in a singleton? | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q25, Q27) |
| Within one request, does everything run on one thread? | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q26) |
| Where does exception-handling middleware go (IExceptionHandler, ProblemDetails)? | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q9) |
| Use vs. Run vs. Map; short-circuiting; writing to the response after `next()` | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q7, Q8) |
| Walk me through a request from the socket to your endpoint | Occasional | [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q30) |
| Authentication vs. authorization; how is auth wired up? | Common | [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q32, Q33), [T](https://www.toptal.com/dot-net/interview-questions) (Q26), Glassdoor snippets |
| Health checks | No compilation I read listed these as a standalone question (see Gaps) | — |

### (C) EF Core

| Question | Frequency | Sources |
|---|---|---|
| What is the N+1 problem? How do you spot it and catch it earlier? | Very common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q13), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q24), [T](https://www.toptal.com/dot-net/interview-questions) (Q55), [adaface/techprep lists](https://www.techprep.app/blog/entity-framework-core-interview-questions) |
| How does change tracking work? When do you use AsNoTracking, and what's the catch? | Very common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q15, Q22), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q21, Q22), [T](https://www.toptal.com/dot-net/interview-questions) (Q50) |
| IQueryable vs. IEnumerable in EF Core: what does the wrong choice cost? | Very common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q5), [T](https://www.toptal.com/dot-net/interview-questions) (Q20), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/) |
| What is the lifetime of a DbContext, and why? (scoped, not thread-safe; AddDbContextPool) | Very common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q1, Q3), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q26), [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (Q29) |
| Lazy vs. eager vs. explicit loading: what's the default, and why is lazy dangerous in an API? | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q9, Q10), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q23) |
| How do you apply migrations safely in production? | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q18), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q25) |
| Two users save the same record at once. How do you stop a silent overwrite? (concurrency token / rowversion) | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q25), EF question lists in search ([adaface](https://adaface.com/blog/entity-framework-interview-questions)) |
| Deactivate 500,000 rows efficiently. What's the catch with ExecuteUpdate/ExecuteDelete? Limits of SaveChanges for bulk work? | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q23, Q24), [T](https://www.toptal.com/dot-net/interview-questions) (Q62) |
| Global query filters for soft delete / multi-tenancy | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q27), [T](https://www.toptal.com/dot-net/interview-questions) (Q19) |
| When are compiled queries worth it? | Common | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q14), [T](https://www.toptal.com/dot-net/interview-questions) (Q59) |
| Include vs. projection; cartesian explosion with multiple Includes (AsSplitQuery) | Occasional | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q11, Q12) |
| A query is fast in test but times out in prod. How do you diagnose it? | Occasional | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q16) |
| SaveChanges modifies 5 entities and the 3rd fails. What happens? (implicit transaction) | Occasional | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q26) |
| `.Where()` throws "could not be translated". Why? | Occasional | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q6) |
| Process a million rows without running out of memory | Occasional | [ME](https://codewithmukesh.com/blog/efcore-interview-questions/) (Q17) |
| Raw SQL (FromSql, SQL injection safety) | No compilation I read had a standalone question for this (see Gaps) | — |

### (D) Performance and observability

| Question | Frequency | Sources |
|---|---|---|
| Memory climbs all day and drops on restart. Walk me through finding the leak | Very common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q1), [T](https://www.toptal.com/dot-net/interview-questions) (Q7), [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/) (GC section), [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines) (transient disposable leak) |
| How do you find and fix a slow endpoint in production? / "Production is slow; no debugger, no deploy" | Very common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q12, Q20), [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q30), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74) (intermittent crashes), [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) ("production troubleshooting" in summary) |
| API times out under load but CPU is at 15%. What's happening? (thread pool starvation) Then: find the blocking call | Common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q7, Q8), [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [startup.jobs](https://startup.jobs/interview-questions/senior-net-developer) |
| What caching options does ASP.NET Core give you, and how do you choose? Output caching vs. response caching? HybridCache? | Common | [K](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (Q31), [T](https://www.toptal.com/dot-net/interview-questions) (Q60), [hashnode caching Qs 2026](https://hashnode.com/posts/asp-net-core-caching-interview-questions-for-senior-net-developers-2026/69e1a238d8eeae506da81a68) |
| When is "just add a cache" the wrong answer? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q21) |
| How do you benchmark .NET code correctly? "Prove your change made it 3x faster." Why do microbenchmarks lie? | Common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q18, Q19), [T](https://www.toptal.com/dot-net/interview-questions) (Q57) |
| Your logs are 40 GB/day and you still can't answer "why was this request slow?" (structured logs plus tracing; OpenTelemetry) | Common | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q15), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74) (correlation IDs, structured logging), [Mukesh system design Qs](https://codewithmukesh.com/blog/dotnet-system-design-interview-questions/) (OTel/Activity) |
| You get four numbers on a dashboard for a .NET API. Which four? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q13) |
| p50 is 40ms, p99 is 6s. Where do you look first? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q17) |
| Gen 0 is cheap, so why is p99 spiking? / Process is 8 GB but the heap snapshot shows 2 GB | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q5, Q6) |
| A bug appears once a week in prod, never locally. How do you catch it? | Occasional | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q14), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74) |
| High CPU diagnosis (as a standalone question) | Occasional; usually folded into "production is slow" | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q12 tool ladder) |
| Load testing at realistic concurrency | Occasional; folded into benchmarking | [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) (Q18) |

### Inferences
- The topics that appear in every source are async (deadlock and starvation), DI lifetimes and captive dependency, middleware order, EF N+1 and tracking, and production leak or slowness diagnosis. These form the core to rehearse first.
- Classic definition questions (`throw` vs. `throw ex`, var vs. dynamic, OOP pillars) still appear in Toptal-style lists, but the 2026 senior compilations replace them with scenario prompts. Expect the scenario framing in hiring-manager rounds and the definitions in recruiter or screening rounds.
- .NET 8–10 specifics are now used to test whether a candidate is current: keyed services, IExceptionHandler and ProblemDetails, built-in minimal API validation in .NET 10, HybridCache, DATAS, ExecuteUpdate, and BinaryFormatter removal (.NET 9). Answering with pre-.NET 8 patterns is listed as a rejection reason by [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/).

### Gaps
- I reached no Reddit (r/dotnet, r/csharp, r/ExperiencedDevs) or Blind threads; searches returned only blogs and LinkedIn. Candidate-report signal is limited to Glassdoor search snippets, so the frequencies reflect compilation overlap, not observed interview data.
- Four of the eight sources come from one author (codewithmukesh), so scenario-style wording is over-represented.
- Delegates/events, generics depth, health checks, Kestrel tuning, and EF raw SQL / FromSql injection safety had no dedicated question in the 2025–2026 senior sources I read. They may still be asked, but I couldn't confirm it.
- I read only Q1–64 of the 78 questions on the Toptal page.

---

## What follow-up questions are typical after each?

### Takeaway
Follow-ups go one level deeper into the mechanism ("how does the container catch it?"), turn the scenario into diagnosis ("you've confirmed starvation, now find the line"), or test how the candidate handles a trade-off ("memory dropped but p99 rose, is that acceptable?").

### Cited Findings
**Runtime and async**
- Memory leak → "How do you find what holds a million `byte[]` instances?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Server vs. Workstation GC → "How do you verify which flavour a running process chose?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- DATAS → "Memory fell but p99 rose after upgrading. Is that trade acceptable?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- LOH → "How would you find the code path allocating on the LOH?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Gen 0 / p99 → "How do you cut hot-path allocations without a full rewrite?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- 8 GB vs. 2 GB heap → "How do you confirm a native leak rather than a managed one?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Starvation → "How do you find the blocking line?" → "The blocking call is in a third-party library you can't change. Now what?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- lock/SemaphoreSlim/Interlocked → "Your counter is now a dictionary of counters. Does your answer change?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- GetOrAdd → "Does `IMemoryCache.GetOrCreate` have the same problem?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- 500 downstream calls → "Where should the retry policy sit relative to the concurrency limit?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Task vs. ValueTask → the usual probe is the limits: ValueTask still wraps a Task (and allocates) when the operation is truly async, and it can't go into `Task.WhenAll`/`WhenAny` without `.AsTask()` — [search summary citing c-sharpcorner / bytehide](https://www.c-sharpcorner.com/article/what-is-the-difference-between-task-and-valuetask-in-c-sharp)
- ConfigureAwait → newer probe: the `ConfigureAwaitOptions` flags (.NET 8) — [search summary](https://devblogs.microsoft.com/dotnet/configureawait-faq/) (the original FAQ predates this; it's mentioned in a secondary source)
- Span → "Why can't Span cross an await? What do you use instead?" (Memory<T>) — [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/)
- Records → "What happens if you override Equals or GetHashCode on a record?" — [T](https://www.toptal.com/dot-net/interview-questions)

**ASP.NET Core**
- CreateBuilder → "What exactly does `CreateBuilder` wire up for you by default?" — [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/)
- Captive dependency → "Why is scope validation off by default in Production?" — [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/)
- Captive dependency → how the container catches it: with scope validation enabled, the container throws `InvalidOperationException` "Cannot consume scoped service 'Bar' from singleton 'Foo'" — [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- DI → "Who disposes container-created services, and when?" Transient and scoped services are disposed at the end of their scope, singletons at container disposal; instances passed into `AddSingleton(new X())` are not disposed by the container; disposable transients resolved from the root leak — [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- DI → async factories with `.Result` deadlock (Microsoft's anti-pattern list) — [MS-DI](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- Caching → HybridCache: L1 memory plus an optional IDistributedCache L2, with stampede protection IDistributedCache lacks; output cache vs. response cache (output caching is preferred for UI apps because browsers send no-cache headers) — [Microsoft Learn caching overview](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/overview), [HybridCache docs](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)
- HybridCache tag invalidation is logical (`RemoveByTagAsync` doesn't delete entries), which is a probe detail — [Mukesh system design Qs](https://codewithmukesh.com/blog/dotnet-system-design-interview-questions/)

**EF Core**
- DbContext lifetime → "How does the answer change in a background service?" — [ME](https://codewithmukesh.com/blog/efcore-interview-questions/)
- DbContextPool → "How do you pass a tenant ID into a pooled context safely?" — [ME](https://codewithmukesh.com/blog/efcore-interview-questions/)
- N+1 → "How do you write a test that fails when an endpoint suddenly issues many queries?" — [ME](https://codewithmukesh.com/blog/efcore-interview-questions/)
- AsNoTracking → AsNoTrackingWithIdentityResolution, and duplicate entity instances without tracking — [search summary citing JetBrains](https://blog.jetbrains.com/?p=106213/)
- Concurrency → a rowversion/concurrency token is checked at SaveChanges, and a mismatch throws `DbUpdateConcurrencyException`. The follow-up is how you resolve it (reload, merge, client wins) — [search summary of EF lists](https://adaface.com/blog/entity-framework-interview-questions)

**Observability and performance**
- Dashboard → "How do you set a p99 alert threshold?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Weekly prod bug → "Timestamps match the nightly job. How do you prove causation?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- p99 → "The slow requests all belong to one tenant. What now?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Benchmark → "The benchmark says 3x but production shows no change. Why?" — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)

### Inferences
- A good way to prepare is a three-level ladder for each core topic: the mechanism, then how to detect or diagnose it (which tool or counter), then a constrained twist (can't deploy, third-party code, one tenant).

### Gaps
- Most explicit follow-ups come from one author's pages. Khalid's, Toptal's and techinterview.org's lists give no follow-ups, so follow-ups for (B) config/Options, filters and Kestrel, and for most EF questions, are not sourced.

---

## What differentiates a senior-level answer (one line per area)?

### Takeaway
A senior answer names the mechanism, states the production consequence, says how to detect it with real tools, and gives a default with its exceptions. A mid-level answer recites a definition.

### Cited Findings
- **(A) C# and runtime:** Explain the internals (the async state machine, the thread released on I/O, boxing and LOH cost, promotion to gen 2) and their production consequence. Say "go async all the way" and treat `ConfigureAwait(false)` as a library concern. Red flags: "raise min threads" as a fix, `lock` around `await`, assuming `Task.WhenAll` bounds concurrency — [TI](https://www.techinterview.org/post/3233460818/csharp-interview-questions/), [MD](https://codewithmukesh.com/blog/dotnet-interview-questions/), [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/), [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74)
- **(B) ASP.NET Core:** "Mechanism, then consequence, then your default." The rejection reasons listed are: treating middleware order as cosmetic, misunderstanding DI lifetimes, assuming thread affinity, citing pre-.NET 8 patterns, and reciting definitions without mechanism — [MA](https://codewithmukesh.com/blog/aspnet-core-interview-questions/)
- **(C) EF Core:** Reason about the SQL that gets generated and how it behaves at production scale. Red flags: AsNoTracking everywhere, `AsEnumerable()` to dodge translation errors, `Database.Migrate()` in Program.cs when scaled out, raising the command timeout, load-loop-SaveChanges for bulk updates, and accepting last-write-wins — [ME](https://codewithmukesh.com/blog/efcore-interview-questions/)
- **(D) Performance and observability:** Measure before acting. Escalate the tooling step by step (`dotnet-counters` → `dotnet-stack` → `dotnet-trace` → `dotnet-gcdump` → `dotnet-dump`). Use golden-signal dashboards, not host metrics. Look at the database and round trips before caching. Red flags: "add memory or auto-restart", "just check the logs", "just add a cache", Stopwatch benchmarks — [M35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Interviewers "want to see how you design, debug and make trade-offs"; give a real project example, then the trade-off — [LinkedIn summary via search](https://eg.linkedin.com/in/aya-mohamed-002271121) (low-authority source)
- Senior answers to debugging questions follow "capture, analyze, diagnose, fix" ("You don't guess"), using correlation IDs and structured logging — [D](https://dev.to/libintombaby/core-net-concepts-you-must-nail-in-a-senior-interview-3p74)

### Inferences
- For this learner (senior .NET), the gap to close is less about definitions and more about having the tool names and .NET 8–10 specifics ready (DATAS, keyed services, HybridCache, ExecuteUpdate, .NET 10 minimal API validation). Interviewers use these to tell current experience from dated experience.

### Gaps
- No source gave a hiring-manager rubric with explicit scoring levels. The "senior differentiator" lines are synthesized from red-flag and strong-answer notes in prep guides, not from employer documents.
