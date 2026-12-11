# Engineering-craft "how do you..." questions for senior backend / .NET / cloud engineers (2025–2026)

Method note: about 16 searches and fetches. Most sources are interview-prep sites, recruiter or vendor question banks, and practitioner blogs. I found **no** Pragmatic Engineer or LeadDev piece that publishes a craft-question list; their 2025 interview content is paywalled or about the job market. The "commonness" counts below are the number of distinct sources *in this research set* that contain the question or a close variant. They indicate a rough frequency, not a survey. Sources are dated where the page gave a date.

Core source set (used for the counts):
- S1 Wiz, "30 common software engineer interview questions for 2026" (undated, framed for 2026): https://wiz.io/academy/software-engineer-interview-questions
- S2 codewithmukesh, "35 Senior .NET Developer Interview Questions That Actually Get Asked in 2026" (Aug 9, 2026): https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/
- S3 SocialTalent, "24 Interview Questions for Hiring a Senior Software Engineer" (updated Nov 23, 2026): https://www.socialtalent.com/?p=95562
- S4 Recruiting from Scratch, "10 interview questions for hiring a senior backend engineer" (Jun 25, 2026): https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer
- S5 Educative, "4 questions to ask in interviews to assess codebase health" (Jan 11, 2024; evergreen, asked by the candidate, but the same topics): https://www.educative.io/blog/questions-assess-codebase-health-interviews
- S6 Codility, senior software engineer questions (undated, ©2026): https://www.codility.com/blog/senior-software-engineer-questions/
- S7 Tyler Hawkins, "What I Look for When Hiring Senior Software Engineers" (2021/22; evergreen): https://dev.to/thawkin3/what-i-look-for-when-hiring-senior-software-engineers-4a6j
- S8 techinterview.org, "Reviewing AI-Generated Code: Skills for the 2026 Engineer" (May 2026): https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/
- Plus the search-level sources cited inline (startup.jobs, Indeed, Exponent, 18F, levelup/gitconnected, prachub, JOIN, GreatFrontEnd, Formation, Full Scale and others).

---

## 1. Which "how do you..." craft questions recur most across sources?

### Takeaway
The most common craft questions are about **code review** (what you look for, and how you take feedback), **production incidents and on-call**, **testing strategy**, **technical debt**, and **code quality**. Each of these appears in about 5–7 of the sources. A newer group of 2026 questions about **AI coding tools and reviewing AI-generated code** shows up in about 5 sources, all from 2026. **CI/CD, releases and rollback**, **observability**, **debugging**, **security** and **documentation/ADRs** are mid-frequency (about 3–4 sources). **Legacy code**, **performance**, **API backward compatibility** and **dependency upgrades** are less common (about 2–3 sources). They show up mostly in senior backend and .NET-specific lists.

### Cited Findings

Frequency table (count = sources in this set containing the question or a close variant):

| # | Area | Typical wording | Count | Where |
|---|---|---|---|---|
| 1 | Code review (giving) | "What do you look for when reviewing a colleague's pull request?" / "Here's a PR from a junior… what do you notice?" / "What does a good code review look like?" | ~7 | S1 Q15, S3, S4 Q7, S5, S7, Exponent, 18F |
| 2 | Production incidents / on-call | "Walk me through the last production incident you owned" / "Paged at 3am, latency up 400%, walk me through your response" / "How would you diagnose intermittent 500s?" | ~6–7 | S1 Q12, S2 Q12/Q14, S3, S4 Q4/Q6, levelup, prachub, Exponent |
| 3 | Testing strategy | "How do you approach testing [for a payments service]?" / "How do you write testable code?" / unit vs integration vs contract | ~6 | S1 Q14, S2 Q16, S4 Q8, startup.jobs, GreatFrontEnd, Indeed |
| 4 | Technical debt | "How do you handle / decide which tech debt to pay down?" / "How do you balance features vs debt?" | ~5 | S2 Q29, S3, S5, startup.jobs/Indeed, c-sharpcorner/.NET lists |
| 5 | Code quality | "How do you ensure code quality (across a team)?" | ~5 | S1, S6, S7, .NET guide (automated enforcement), startup.jobs |
| 6 | AI coding tools | "How do you use AI tools in your workflow, and where have they misled you?" / "How do you review AI-generated code?" / "How do you keep quality from sliding?" | ~5 (all 2026) | S2 Q35, S8, prachub, Formation, Full Scale |
| 7 | CI/CD, releases, rollback | "Describe your CI/CD experience" / "How do you decide a service is good enough to ship?" / "Rolling back a failed deployment" | ~4 | S1 Q16, S4 Q5, S5, dataford, levelup |
| 8 | Receiving code-review feedback | "How do you handle critical feedback on your code?" | ~3 | S1 Q19, S3, S7 |
| 9 | Observability / monitoring | "Which four numbers on a dashboard?" / "40 GB of logs and still can't answer why a request was slow" / "An alert you added after an incident" | ~3 | S2 Q13/Q15, S3, S4 Q4 |
| 10 | Debugging approach | "Describe your debugging approach" / "Bug in prod once a week, never locally" | ~3 | S1 Q11, S2 Q14, S4 Q4 |
| 11 | Security in daily work | "What security concerns would you have, and how would you address them?" / secrets / dependency scanning | ~3 | S6, .NET guides (c-sharpcorner, codewithmukesh search snippet), security-prep sites |
| 12 | Documentation / design decisions | "How would you document your work so others understand *why* the system is the way it is?" / RFC / ADR | ~3 | S6, S3, JOIN |
| 13 | Legacy code / inherited codebase | "Inherited a codebase with three competing patterns: what do you do in month one?" / "Architecture is wrong, rewrite off the table" | ~2–3 | S2 Q26/Q30, S6 (improve existing code) |
| 14 | Performance | "Production is slow; no debugger, can't deploy: what do you reach for?" / "Investigate a memory leak" | ~2 | S1 Q13, S2 Q12 |
| 15 | API / backward compatibility, zero-downtime change | "Migrate a 100M-row table with no downtime" / "How do you ensure backward compatibility when updating an API?" | ~2–3 | S4 Q3, remasto bank, JOIN, DesignGurus |
| 16 | Keeping dependencies / frameworks current | "How do you keep a large codebase current across annual .NET releases?" / "A dependency upgrade broke prod but tests passed" | ~2 | S2 Q16/Q34, security-prep sites |

Supporting citations:
- Wiz lists debugging (Q11), intermittent 500s (Q12), memory leak (Q13), testable code (Q14), PR review (Q15), CI/CD (Q16), and receiving critical feedback (Q19). It says code-quality questions show whether a candidate fits a modern SDLC and values "code review, unit testing, and automation". — [Wiz](https://wiz.io/academy/software-engineer-interview-questions)
- A 2026 .NET-specific list includes production slowness diagnostics, the weekly prod-only bug, a four-metric dashboard, oversized logs, a dependency upgrade that broke prod, inherited competing patterns, which debt to pay, a wrong architecture with no rewrite, keeping current across .NET releases, and AI tools vs. quality. — [codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- SocialTalent groups senior questions into code quality and review, tech-debt trade-offs, production ops and incident response, and documentation/runbooks. — [SocialTalent](https://www.socialtalent.com/?p=95562)
- Recruiting from Scratch's senior backend list covers zero-downtime migration of a 100M-row table (Q3), last incident owned (Q4), "good enough to ship" (Q5), a 3am P0 (Q6), a junior's PR review (Q7), and testing a payments service (Q8). It calls the incident question "the highest-signal question". — [Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- Codility suggests "How would you document your work… so that others coming after you can understand why the system is the way it is?" and a security-concerns question. It recommends asking candidates how they would improve existing code instead of a take-home. — [Codility](https://www.codility.com/blog/senior-software-engineer-questions/)
- Educative's codebase-health topics are tech-debt strategy, code reviews, CI/CD, and time spent refactoring. — [Educative](https://www.educative.io/blog/questions-assess-codebase-health-interviews)
- AI questions: "How have you incorporated AI tools into your workflow, and where have they led you astray?", plus naming which tasks you hand to AI, how you check results, and where you avoid it. Some companies add an "AI collaboration round". — search-level summary of [prachub](https://prachub.com/interview-questions/describe-how-you-use-ai-coding-tools-in-day-to-day-development), [Formation](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers), [Full Scale](https://fullscale.io/blog/entry-level-software-engineer-interview-questions/)
- techinterview.org lists "Walk through how you reviewed an AI-generated PR recently", "a time AI code looked correct but was wrong", and "when to use AI vs write it yourself". — [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)

### Inferences
- Interviewers now often ask "how do you X" as a scenario ("You're paged at 3am…", "Here's a PR…") or as "tell me about the last time you X". Even a question phrased as "how do you approach" usually leads to a follow-up asking for a real example. A strong answer should state the approach and then back it with a concrete example.
- Incident handling and code review are the two areas almost every senior list covers. Prepare those most deeply.
- AI-tool questions are new to 2026 lists and are spreading fast. Expect at least one in a hiring-manager round.

### Gaps
- I found no quantitative data (survey or Glassdoor counts) on how often each question is asked. The counts above reflect this source set only.
- I found no Big Tech official guide that lists an "engineering practices" round. The Pragmatic Engineer's 2025 interview deep dive is paywalled ([Pragmatic Engineer](https://newsletter.pragmaticengineer.com/p/the-reality-of-tech-interviews)).
- Recruiter-screen-specific versions (shallower, checklist style) were not separately documented in what I found.

---

## 2. What does a senior answer contain vs. a mid-level one, per question?

### Takeaway
Across all areas, sources describe the same senior pattern. A senior answer offers **systems over heroics**: automation and guardrails instead of personal vigilance, risk- and cost-based prioritization instead of dogma ("80% coverage", "20% of each sprint"), business-language trade-offs, multiplying the team's effect (mentoring through reviews, setting standards), and concrete examples with metrics. Mid-level answers name tools and practices. Senior answers explain *why*, *when not*, and *how it is enforced*.

### Cited Findings

**Code quality ("How do you ensure code quality?")**
- Senior: enforce standards automatically, with formatters, linters and analyzers in CI, so that human review is spent on design rather than nitpicks. — [.NET guide summary via search, c-sharpcorner](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/); [Hawkins](https://dev.to/thawkin3/what-i-look-for-when-hiring-senior-software-engineers-4a6j) ("configure CI/CD pipelines to automate the tedious part of code reviews"; "don't allow untested code to be merged")
- Senior candidates "figure out what the problem is, but also provide solutions with refactored code" and can explain how they "sell new ideas to management". — [Codility](https://www.codility.com/blog/senior-software-engineer-questions/)

**Code review: giving**
- Senior: looks "beyond syntax to readability, maintainability, security flaws, and test coverage". — [Wiz](https://wiz.io/academy/software-engineer-interview-questions)
- Senior: raises the most important issues first (security, correctness, performance) before style, gives actionable feedback, and states clearly whether they would approve, request changes or block. — [Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- Senior: separates blocking issues from follow-ups, helps a junior keep momentum, and takes some ownership of pre-existing problems. Follow-up: "The release date isn't negotiable… does that change what you ask for in this PR?" — [SocialTalent](https://www.socialtalent.com/?p=95562)
- Treats review "as a craft and a teaching moment, not a gatekeeping ritual". Feedback must "explain clearly why a piece of code is not ideal". — [SocialTalent](https://www.socialtalent.com/?p=95562); [Hawkins](https://dev.to/thawkin3/what-i-look-for-when-hiring-senior-software-engineers-4a6j)

**Code review: receiving**
- Strong: a growth mindset that separates ego from the work. Red flag: defensiveness, or taking technical critique personally. — [Wiz](https://wiz.io/academy/software-engineer-interview-questions)
- SocialTalent asks for "a piece of feedback… that genuinely changed how you write code". The signal is an actual change in behavior. — [SocialTalent](https://www.socialtalent.com/?p=95562)

**Testing strategy**
- Senior: shapes the test suite by risk and cost of failure rather than defending the pyramid as dogma. Integration tests often give the best confidence per effort in service-heavy apps. Tests behavior at public boundaries, not private methods. Tracks flakiness as a metric. Interviewers want "cost-of-testing awareness". — search-level summary of [interview-handbooks testing page / GreatFrontEnd](https://www.greatfrontend.com/blog/senior-testing-developer-interview-questions-advanced-topics-and-answers) (the handbook page failed to load; summary only)
- .NET: a pyramid of unit tests, integration tests against real dependencies (WebApplicationFactory, Testcontainers) and contract tests (Pact). — [.NET guides via search](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/)
- Payments example: separate unit tests for business logic from integration tests with the provider, use the provider's test modes, and explain what happens in production when something fails. Thinking only about unit tests signals a junior mindset. — [Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- TDD: know red-green-refactor, but test-influenced design captures much of the value without strict TDD. The pyramid vs. trophy (Kent C. Dodds) debate is a common follow-up, and you should give your reasoning rather than pick a side. — search-level summary (GreatFrontEnd / handbook)

**Technical debt**
- Senior: prioritize debt by its cost (code tied to repeated incidents, debt that new code keeps copying), leave stable untouched code alone, and argue for funding in business terms. Red flag: "We should allocate 20% of every sprint to tech debt" given as the whole answer. — [codewithmukesh Q29](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Strong: names the concrete debt and its cost, frames it in business terms, documents shortcuts taken knowingly, and plans repayment. — [SocialTalent](https://www.socialtalent.com/?p=95562)
- Treat debt as an "investment decision" that needs active management. A weak answer dismisses debt as unavoidable. Incremental "boy scout rule" plus dedicated sprint time is a common answer. — search-level summary of [startup.jobs](https://startup.jobs/interview-questions/senior-software-engineer) / [Indeed](https://ca.indeed.com/career-advice/interviewing/senior-developer-interview-questions)
- Refactoring should be continuous and built into the process, not occasional. — [Educative](https://www.educative.io/blog/questions-assess-codebase-health-interviews)

**Production incidents and on-call**
- Senior: triage before fixing (is it isolated or spreading?), look at dashboards before logs, communicate early, and don't guess before looking at data. — [Recruiting from Scratch Q6](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- Structure for the incident story: symptoms → hypothesis → investigation → root cause → fix → post-mortem, naming the tools and blast radius and the changes made afterward. — [Recruiting from Scratch Q4](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- Separate mitigation from diagnosis: stop the damage first (rollback, flag off), then keep enough evidence to find the cause. The senior bar is changing architecture and planning so that a whole class of failure becomes less likely, not "more tools". — search-level summary of [levelup/gitconnected](https://levelup.gitconnected.com/the-production-incident-question-in-senior-interviews-how-to-answer-it-78c4e82fdf96) and [prachub](https://prachub.com/resources/incident-response-interview-questions-for-sre-and-senior-engineers)
- Strong: stabilize before assigning blame, escalate at the right time, keep non-engineering stakeholders informed, and stay concerned when a problem resolves on its own. — [SocialTalent](https://www.socialtalent.com/?p=95562)

**Debugging**
- A structured method: reproduce, isolate variables, log, fix, prevent recurrence. — [Wiz Q11](https://wiz.io/academy/software-engineer-interview-questions)
- For a bug that happens only in prod: capture the failure rather than chase reproduction (correlation IDs, error-biased sampling, automatic dump or trace capture on a known signature, correlation with scheduled jobs). Red flag: "I'd add more logging and wait." — [codewithmukesh Q14](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)

**Performance**
- .NET: escalate from cheapest to most invasive tools (`dotnet-counters` → `dotnet-stack` → `dotnet-trace` → `dotnet-gcdump` → `dotnet-dump`), with each step justified by what the previous one showed. Red flag: "I'd check the logs." — [codewithmukesh Q12](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Memory leak: profilers, heap dumps, and patterns of retained objects. — [Wiz Q13](https://wiz.io/academy/software-engineer-interview-questions)

**Observability**
- Four signals: request rate, error rate, p99 latency, and saturation (percentiles, not averages). For .NET, saturation includes thread-pool queue length and GC pause time. Dependency latency is a useful fifth. Red flag: "CPU, memory, disk, network." — [codewithmukesh Q13](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- 40 GB of logs/day: the problem is unstructured, uncorrelated logs at the wrong level, not volume. Fix with structured logging, distributed tracing with trace IDs in logs, and per-scope verbosity. Red flag: "We should log less." — [codewithmukesh Q15](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Signal from SocialTalent's prompt: "an alert or a piece of observability you added after an incident". The interviewer listens for a learning loop from the incident into monitoring. — [SocialTalent](https://www.socialtalent.com/?p=95562)

**Releases, deployments and rollback**
- "Good enough to ship" calls for a readiness framework (production checklist, SLAs, error budget), with examples both of shipping and of waiting. — [Recruiting from Scratch Q5](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- Zero-downtime schema change: expand-contract, dual-read verification, an explicit rollback plan, and backward compatibility. — [Recruiting from Scratch Q3](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)
- CI/CD: automated tests, builds and deploys. "Shift-left security" in pipelines is increasingly valued. — [Wiz Q16](https://wiz.io/academy/software-engineer-interview-questions)
- Postmortem follow-ups that impress: a canary for config changes and a runbook with rollback steps. Follow-up questions probe incidents that rollback can't fix. — search-level summary ([levelup](https://python.plainenglish.io/i-passed-the-coding-round-then-the-senior-interview-asked-me-to-explain-a-production-incident-a7118aa9a2a9), [Exponent](https://www.tryexponent.com/questions/3541/dealing-buggy-code-production))

**Security in day-to-day work**
- Secrets: never in code, appsettings or git history. Use a managed store (Azure Key Vault / AWS Secrets Manager) fetched at runtime, with rotation, least privilege, and no leaks into logs. — search-level summary of .NET and security-prep sources ([c-sharpcorner](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/), [practical-devsecops](https://www.practical-devsecops.com/devsecops-interview-questions/))
- Dependencies: scan in CI (e.g. Snyk, OWASP Dependency-Check). Stronger answers add SBOMs, pinning, signing and provenance (SLSA). — search-level summary ([Educative secure code & supply chain](https://www.educative.io/courses/highest-paid-software-engineer/secure-code-and-supply-chain))
- Coding: parameterized queries, input validation, object-level authorization checks, and error messages that don't leak internals, mapped to the OWASP Top 10. Senior signal: "Reciting these… proves you know them. Wiring them into CI proves that you can enforce them", plus risk-based guardrails rather than heavy gates. — search-level summary (security-prep sites)

**Documentation and design decisions**
- "Document… so that others coming after you can understand *why* the system is the way it is." The signal is recording rationale, not just describing the system. — [Codility](https://www.codility.com/blog/senior-software-engineer-questions/)
- At senior level, look for how they drove alignment (RFC, design review, ADRs). — search-level summary of [JOIN](https://join.com/en/job-guides/backend-engineer-senior/interview-questions)
- A design doc or RFC states scope, success metrics, API contract, rollback strategy and migration plan. — search-level summary ([prachub Adobe page](https://prachub.com/concepts/adobe-senior-engineer-ownership-and-cross-team-impact))
- Strong documentation answer: what prompted it, deliberate choices about scope, evidence that people used it, and that it was kept up to date. — [SocialTalent](https://www.socialtalent.com/?p=95562)

**Legacy code**
- Understand why each existing pattern exists before changing anything, find where the pain is, pick one direction for new code, and avoid a big-bang migration. Red flag: "standardise everything onto the pattern I know best". — [codewithmukesh Q26](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- A wrong architecture with no rewrite: stop it from growing by putting new code behind a boundary, then strangle the old design incrementally. "Sometimes the right call is to live with it." Red flag: "build a v2 alongside and switch over when it's ready." — [codewithmukesh Q30](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)

**AI coding tools and reviewing AI-generated code**
- Senior: code volume grows faster than understanding, so review capacity becomes the bottleneck. The author stays accountable and must be able to explain every line. Keep diffs small, have humans verify the tests, put conventions where the tool reads them, and watch for architectural drift. Red flags: "We ban them" / "we let it write everything and review the output." — [codewithmukesh Q35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Strong answers cite specific examples with technical detail. Tiered trust: accept boilerplate and tests more readily, and verify DB, network, concurrency, security-boundary and niche-library code. Check imports and signatures, run edge cases, and write tests first. — [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)
- If you approve AI-written code, you own it in production. "Can the author explain the logic?" matters more than "Did AI write this?" — search-level summary ([Addy Osmani](https://addyosmani.com/blog/code-review-in-the-age-of-ai/), [dev.to](https://dev.to/bradleymatera/review-the-logic-not-whether-the-junior-used-ai-3f5j))
- Interviewers want to know where AI helps, where it's confidently wrong, and why a human still owns the result. — search-level summary of [Full Scale](https://fullscale.io/blog/entry-level-software-engineer-interview-questions/)

**API / backward compatibility**
- Classify every change as additive, behavioral or breaking, with the deprecation timeline set by the category. Additive changes (new fields, operations) are generally safe. Deprecate before removing. — search-level summary ([engineering-playbook](https://engineering-playbook.vercel.app/api-design/evolving-an-api-design), [WSO2](https://wso2.com/library/blogs/how-to-evolve-software-minimum-disruptions-the-architects-two-hats/))
- Contract tests and the tolerant-reader pattern are cited as LLD-level tools. — [techinterview.org LLD backward compatibility](https://www.techinterview.org/post/3233469419/lld-backward-compatibility/) (title only; not fetched)

**Keeping dependencies current**
- Treat upgrades as routine maintenance: central package management (`Directory.Packages.props`), read the breaking-changes list, and canary deploys while watching latency percentiles and memory over a full traffic cycle. Red flag: "We upgrade when a security patch forces it." — [codewithmukesh Q34](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- When an upgrade broke prod but all tests passed, the missing piece was usually that tests mocked the dependency, so you need contract or integration tests against real dependencies plus staged rollouts. Red flag: "We need better test coverage." — [codewithmukesh Q16](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)

### Inferences
- A reusable senior answer template for any "how do you X" question: (1) principle and why; (2) the system or automation that enforces it; (3) how you prioritize or decide trade-offs (risk, cost, business impact); (4) how you bring the team along (reviews, standards, docs); (5) one concrete example with a measurable result; (6) when you would *not* do it.
- Mid-level answers tend to list tools or rules ("we use SonarQube", "80% coverage", "20% sprint time"). Senior answers attach a reason, a limit and an enforcement mechanism to each.

### Gaps
- Few sources give explicit *weak-answer* examples for testing, security and documentation. Those red flags are partly inferred, and the inferred ones are marked.
- I found no authoritative rubric (e.g. a published company scorecard) for a "senior" vs. "mid" craft answer. Leveling distinctions come from practitioner and prep sources.

---

## 3. Typical follow-ups and common weak answers

### Takeaway
Follow-ups almost always (a) ask for a concrete instance ("tell me about the last time"), (b) change a constraint (deadline fixed, rollback doesn't work, problem resolves itself, auth team needs six weeks instead of four), or (c) probe a trade-off or what you'd do differently. Weak answers are generic, tool-only, or dogmatic. Other weak patterns: passing ownership to someone else, or a "more of the same" fix ("more logging", "more coverage", "log less").

### Cited Findings
Follow-ups documented in sources:
- Code review: "The release date isn't negotiable and the duplication has been in the codebase for over a year. Does that change what you ask for in this PR?" — [SocialTalent](https://www.socialtalent.com/?p=95562)
- Incident: "Twenty minutes in, the error rate has dropped back to normal on its own. Nothing was changed. Talk me through what happens next." — [SocialTalent](https://www.socialtalent.com/?p=95562)
- Incident: buggy code in production that rollback can't fix. — [Exponent](https://www.tryexponent.com/questions/3541/dealing-buggy-code-production)
- Tech debt / build vs. buy: "The in-house auth team… can support your integration but only in six weeks, not four. Does that change what you recommend?" — [SocialTalent](https://www.socialtalent.com/?p=95562)
- "A technical decision you'd make differently today": strong answers name the decision, the context that made it reasonable, the signal that exposed the problem, and what you'd do instead. Red flag: "I can't think of one." — [codewithmukesh Q28](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/); also suggested as a senior probe by [JOIN](https://join.com/en/job-guides/backend-engineer-senior/interview-questions)
- AI: "where have they led you astray?", "a time AI code looked correct but was wrong", "explain the first line of this solution". — [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/); search-level summary of [WashU career blog](https://mckelveyconnect.washu.edu/blog/2026/05/13/tips-for-using-ai-tools-in-technical-interviews-todays-interviews-are-about-critical-thinking-not-completion/)
- Testing: "pyramid vs. trophy?", "when is E2E worth it?", "how do you deal with flaky tests?" — search-level summary (GreatFrontEnd / handbook)

Weak answers and red flags documented in sources:
- Logs-first or "add more logging and wait" for production issues. — [codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Host metrics only (CPU/mem/disk/net) as monitoring. — [codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- "20% of every sprint" as the whole tech-debt strategy. "Standardise on the pattern I know best." A v2 rewrite running alongside. — [codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)
- Debt denied or dismissed as unavoidable. — [Educative](https://www.educative.io/blog/questions-assess-codebase-health-interviews); startup.jobs/Indeed (search summary)
- Defensive about review feedback. Dismissing testing or observability as "junior work". — [Wiz](https://wiz.io/academy/software-engineer-interview-questions); [SocialTalent](https://www.socialtalent.com/?p=95562)
- "I do TDD so I don't need other tests". Full manual regression as the regression strategy. — search-level summary ([levelup Java testing](https://levelup.gitconnected.com/java-interview-how-do-you-test-your-features-c7096279c291))
- Escalating a suspected bad deploy to "the senior engineer" who then decided, which shows no ownership of the call. — search-level summary of [levelup incident article](https://python.plainenglish.io/i-passed-the-coding-round-then-the-senior-interview-asked-me-to-explain-a-production-incident-a7118aa9a2a9)
- AI: banning the tools outright, or accepting output wholesale. Being unable to explain code you submitted. — [codewithmukesh Q35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/); [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)
- "We need better test coverage" as the fix for a dependency-upgrade outage. — [codewithmukesh Q16](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)

### Inferences
- For each area, prepare one short "approach" (30–60 s) plus one real example and one "what I'd do differently". That covers the approach question, the "last time" follow-up and the reflection follow-up in one go.
- Practice answering constraint-change follow-ups (fixed deadline, rollback not possible, self-resolving incident, a 50% longer dependency timeline). Interviewers use these to check whether judgment holds up when the plan changes.

### Gaps
- I found no sourced follow-ups specific to ADRs, API deprecation timelines or dependency-update cadence (e.g. Dependabot/Renovate policies). These areas came up mostly in API-design or .NET lists without documented follow-up chains.
- The data doesn't show how recruiter screens vs. hiring-manager rounds differ in depth on these questions. Sources rarely say which round a question belongs to.
- Several findings are search-result summaries of prep sites that I didn't fetch in full; they are marked "search-level summary". The specific tool names in them should be read as examples, not standards.
