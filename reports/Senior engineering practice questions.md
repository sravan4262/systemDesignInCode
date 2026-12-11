# Prepare approach-plus-example answers for 26 practice questions

Senior backend, .NET and cloud candidates in 2025–2026 meet "how do you…" engineering-practice questions mainly in the **hiring-manager screen, not the recruiter screen**. Recruiters check motivation, level, pay, timing and work authorization ([techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/); [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews)). The craft questions that recur most are **code review, production incidents, testing strategy, tech debt and code quality**. On the collaboration side they are **prioritisation, technical disagreement, working with product, mentoring, ambiguity and staying current**. **"How do you use AI tools, and how do you review AI-generated code?"** became a standard question in 2026, and AI tools are now allowed in coding rounds at Meta, Rippling, Google and Docker ([IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews); [PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)). Almost every "how do you…" question is followed at once by "do you have an example?", so each answer needs two parts: a 30–60 second approach, then one real story with a number. Across sources, the senior signal is **systems over heroics**: automation and guardrails rather than personal care, risk- and cost-based priorities rather than fixed rules, trade-offs put in business terms, and a team that gets better because of you. No source measures how often each question is asked. The frequency ratings below count how many independent sources mention each question, so read them as rough rankings, not survey data.

## How to read this list

- **Frequency:** **High** = found in about 5 or more of the roughly 50 sources across the three research notes. **Med** = 2–4 sources. **Low** = 1 source, or inferred from nearby material. "(new)" marks questions that appear only in 2026 sources.
- **Round:** HM = hiring-manager screen or round. Some craft questions also come up in technical or panel rounds. Sources rarely say which round a question belongs to.
- **Strong answer / follow-ups / red flags** come from the cited sources. Lines marked *(inferred)* are synthesis and are not stated by any one source.
- **One answer shape for every question:** principle → the system that enforces it → how you decide trade-offs → how you bring the team along → one concrete example with a number → when you would *not* do it. Answers that only describe process ("we do code reviews", "we use 20% of each sprint") with no decision or example are the most common way to fail ([SocialTalent](https://www.socialtalent.com/?p=95562); [codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)).

## Quick-scan ranking

| # | Question (typical wording) | Freq | Category |
|---|---|---|---|
| 1 | What do you look for when you review a PR? | High | Craft |
| 2 | How do you handle a production incident / on-call page? | High | Craft |
| 3 | How do you approach testing? | High | Craft |
| 4 | How do you handle / prioritise tech debt vs. features? | High | Craft + process |
| 5 | How do you ensure code quality across a team? | High | Craft |
| 6 | How do you use AI tools, and how do you review AI-generated code? | High (new) | AI |
| 7 | How do you handle competing priorities? | High | Process |
| 8 | How do you handle technical disagreements? | High | Collaboration |
| 9 | How do you work with product managers / non-technical stakeholders? | High | Collaboration |
| 10 | How do you mentor and grow other engineers? | High | Leadership |
| 11 | How do you handle ambiguity / unclear requirements? | High | Process |
| 12 | How do you make technical decisions and trade-offs? | High | Leadership |
| 13 | How do you stay current with technology? | High | Growth |
| 14 | How do you ship / release / roll back? | Med | Craft |
| 15 | How do you take critical feedback on your code? | Med | Craft |
| 16 | How do you debug (including prod-only bugs)? | Med | Craft |
| 17 | What do you monitor, and how? | Med | Craft |
| 18 | How do you handle security in day-to-day work? | Med | Craft |
| 19 | How do you document decisions? | Med | Craft |
| 20 | How do you approach a legacy or inherited codebase? | Med | Craft |
| 21 | How do you change an API without breaking clients? | Med | Craft |
| 22 | How do you keep dependencies and the framework current? | Med | Craft (.NET) |
| 23 | How do you estimate, and what do you do when a deadline slips? | Med | Process |
| 24 | How do you onboard new engineers / onboard yourself? | Med | Leadership |
| 25 | How do you work across teams / manage dependencies? | Med | Process |
| 26 | How do you know your work succeeded? | Med (mostly a follow-up) | Process |
| — | Performance diagnosis, scope creep, status and risk, ceremonies, remote/async, cost awareness, preferred team or manager | Low–Med | Mixed |

## Engineering craft: code review, incidents and testing lead every senior list

**1. Code review (giving): "What do you look for in a PR?" / "Here's a junior's PR: what do you notice?" [High, about 7 sources]**
- *Signal:* judgment about what matters, and review used for teaching rather than gatekeeping.
- *Strong:* raise security, correctness and performance before style; give actionable feedback that explains *why*; say clearly whether you approve, request changes or block ([Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)). Separate blocking issues from follow-ups, keep a junior moving, and take some ownership of problems that were already there ([SocialTalent](https://www.socialtalent.com/?p=95562)). Leave the nitpicks to CI ([Hawkins](https://dev.to/thawkin3/what-i-look-for-when-hiring-senior-software-engineers-4a6j)).
- *Follow-up:* "The release date isn't negotiable and the duplication has been there a year. Does that change what you ask for?" ([SocialTalent](https://www.socialtalent.com/?p=95562))
- *Red flags:* style-only review; rubber-stamping; treating review as gatekeeping.

**2. Incidents and on-call: "Walk me through how you handle a 3 a.m. page" / "the last incident you owned" [High, about 6–7]**
- *Signal:* calm triage, ownership and a learning loop. Recruiting from Scratch calls it "the highest-signal question" ([Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)).
- *Strong:* triage the blast radius first, check dashboards before logs, communicate early, don't guess before you have data. Story arc: symptoms → hypothesis → root cause → fix → postmortem → what changed ([Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)). Mitigate (roll back, turn the flag off) before you diagnose. The senior bar is making a whole *class* of failure less likely ([levelup](https://levelup.gitconnected.com/the-production-incident-question-in-senior-interviews-how-to-answer-it-78c4e82fdf96)). Stabilise before assigning blame, and keep non-engineers informed ([SocialTalent](https://www.socialtalent.com/?p=95562)).
- *Follow-ups:* "Twenty minutes in, the errors drop back to normal on their own. What next?" ([SocialTalent](https://www.socialtalent.com/?p=95562)); "Rollback can't fix it" ([Exponent](https://www.tryexponent.com/questions/3541/dealing-buggy-code-production)).
- *Red flags:* handing the call to "the senior engineer" ([levelup](https://python.plainenglish.io/i-passed-the-coding-round-then-the-senior-interview-asked-me-to-explain-a-production-incident-a7118aa9a2a9)); relaxing once the problem resolves itself; a hero story.

**3. Testing strategy: "How do you approach testing [a payments service]?" [High, about 6]**
- *Signal:* awareness of what tests cost, and a suite shaped by risk.
- *Strong:* unit tests for business logic, integration tests against real dependencies, and an explanation of what happens in production when something fails. "Thinking only about unit tests" reads as junior ([Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)). In .NET: WebApplicationFactory, Testcontainers, and contract tests such as Pact ([c-sharpcorner](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/)). Test behaviour at public boundaries and track flaky tests ([GreatFrontEnd](https://www.greatfrontend.com/blog/senior-testing-developer-interview-questions-advanced-topics-and-answers)).
- *Follow-ups:* pyramid vs. trophy (give your reasoning, don't just pick a side), when E2E is worth it, flaky tests ([GreatFrontEnd](https://www.greatfrontend.com/blog/senior-testing-developer-interview-questions-advanced-topics-and-answers)).
- *Red flags:* coverage percentage as the goal; "TDD so no other tests"; manual regression as the strategy ([levelup](https://levelup.gitconnected.com/java-interview-how-do-you-test-your-features-c7096279c291)).

**4. Tech debt: "How do you decide which debt to pay down?" / "How do you balance it against features?" [High, about 5 craft + 3 process sources]**
- *Signal:* treating debt as an investment decision that you can sell to product.
- *Strong:* rank debt by its "interest": code tied to repeat incidents, and patterns new code keeps copying. Leave stable code that nobody touches alone. Make the case in business terms ([codewithmukesh Q29](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). Name the specific debt and what it costs, record shortcuts you took on purpose, and plan when you'll repay them ([SocialTalent](https://www.socialtalent.com/?p=95562)). Show how you told stakeholders about the risk ([Fishbowl](https://www.fishbowlapp.com/post/how-do-you-evaluate-a-candidates-ability-to-balance-addressing-technical-debt-with-delivering-new-features-i-find-this)).
- *Follow-up:* a constraint change, such as "the dependency team needs six weeks, not four" ([SocialTalent](https://www.socialtalent.com/?p=95562)).
- *Red flags:* "20% of every sprint" as the whole answer ([codewithmukesh](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)); "debt is unavoidable" ([Educative](https://www.educative.io/blog/questions-assess-codebase-health-interviews)); asking for a rewrite or a feature freeze *(inferred)*.

**5. Code quality: "How do you ensure code quality across a team / several projects?" [High, about 5]**
- *Signal:* standards enforced by systems, not by personal vigilance.
- *Strong:* formatters, analyzers and tests run in CI so reviewers can focus on design, and untested code doesn't merge ([Hawkins](https://dev.to/thawkin3/what-i-look-for-when-hiring-senior-software-engineers-4a6j); [c-sharpcorner](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/)). Be able to sell an improvement to management ([Codility](https://www.codility.com/blog/senior-software-engineer-questions/)).
- *Red flag:* "Our senior developers maintain quality in code review", which relies on people alone with no system behind it ([SocialTalent](https://www.socialtalent.com/?p=95562)).

**6. Receiving feedback: "How do you handle critical feedback on your code?" [Med, about 3]**
- *Strong:* keep your ego out of it, and name one piece of feedback that actually changed how you write code ([Wiz](https://wiz.io/academy/software-engineer-interview-questions); [SocialTalent](https://www.socialtalent.com/?p=95562)). *Red flag:* getting defensive.

**7. Releases, CI/CD and rollback: "How do you decide it's good enough to ship?" / "How do you roll back?" [Med, about 4]**
- *Strong:* a readiness framework (checklist, SLAs, error budget), with examples of both shipping and holding back. For zero-downtime schema changes, use expand–contract with an explicit rollback plan ([Recruiting from Scratch](https://www.recruitingfromscratch.com/blog/10-interview-questions-for-hiring-a-senior-backend-engineer)). Add security checks early in the pipeline ([Wiz](https://wiz.io/academy/software-engineer-interview-questions)). .NET/Azure screens may ask about App Service or AKS, blue-green deploys and health checks ([startup.jobs](https://startup.jobs/interview-questions/senior-net-developer)).
- *Red flag (inferred):* no rollback story; "we deploy on Fridays and watch."

**8. Debugging: "Describe your approach" / "a bug that only happens in prod once a week" [Med, about 3]**
- *Strong:* reproduce → isolate → fix → prevent it happening again ([Wiz](https://wiz.io/academy/software-engineer-interview-questions)). For prod-only bugs, capture the failure instead of chasing a local repro: correlation IDs, sampling biased toward errors, automatic dump on a known signature ([codewithmukesh Q14](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). *Red flag:* "I'd add more logging and wait."

**9. Performance: "Prod is slow, no debugger, can't deploy: what do you reach for?" [Low–Med, about 2]**
- *Strong (.NET):* start with the cheapest tool and escalate: `dotnet-counters` → `dotnet-stack` → `dotnet-trace` → `dotnet-gcdump` → `dotnet-dump`, justifying each step by what the last one showed ([codewithmukesh Q12](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). *Red flag:* "I'd check the logs."

**10. Observability: "Which four numbers go on the dashboard?" / "40 GB of logs and still no answer" [Med, about 3]**
- *Strong:* rate, errors, p99 latency and saturation (for .NET: thread-pool queue and GC pauses), plus dependency latency. The fix for unhelpful logs is structured, correlated logs and tracing, not less logging. Show an alert you added after an incident ([codewithmukesh Q13/Q15](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/); [SocialTalent](https://www.socialtalent.com/?p=95562)). *Red flags:* "CPU, memory, disk, network"; "we should log less."

**11. Security in daily work: "What security concerns would you have, and how do you handle them?" [Med, about 3]**
- *Strong:* secrets in Key Vault or Secrets Manager with rotation and least privilege, never in code or appsettings; dependency scanning in CI; parameterised queries and object-level authorization checks ([c-sharpcorner](https://www.c-sharpcorner.com/article/the-senior-net-developer-interview-guide-part-4-security-quality-and-data/); [practical-devsecops](https://www.practical-devsecops.com/devsecops-interview-questions/)). The senior signal is wiring the OWASP checks into CI, not reciting them. SBOMs and signed builds are a bonus ([Educative](https://www.educative.io/courses/highest-paid-software-engineer/secure-code-and-supply-chain)).
- *Red flag (inferred):* security treated as another team's job.

**12. Documentation and design decisions: "How do you document so others understand *why*?" [Med, about 3]**
- *Strong:* record the rationale (ADRs, RFCs, design reviews) ([Codility](https://www.codility.com/blog/senior-software-engineer-questions/); [JOIN](https://join.com/en/job-guides/backend-engineer-senior/interview-questions)). Say what prompted the doc, how you chose its scope, evidence that people used it, and how it stayed current ([SocialTalent](https://www.socialtalent.com/?p=95562)).
- *Red flag (inferred):* docs that describe *what* the system does but never *why*.

**13. Legacy or inherited code: "Three competing patterns: what do you do in month one?" / "The architecture is wrong and a rewrite is off the table" [Med, about 2–3]**
- *Strong:* first learn why each pattern exists. Pick one direction for new code, put a boundary around the old design so it stops growing, strangle it step by step, and accept that sometimes you live with it ([codewithmukesh Q26/Q30](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). *Red flags:* "standardise on the pattern I know best"; "build v2 alongside and switch over."

**14. API changes and backward compatibility: "How do you change an API without breaking clients?" [Med, about 2–3]**
- *Strong:* sort each change into additive, behavioural or breaking; deprecate before you remove; use contract tests and tolerant readers ([engineering-playbook](https://engineering-playbook.vercel.app/api-design/evolving-an-api-design)). Expand–contract for data, as in item 7.

**15. Keeping dependencies and .NET current: "How do you stay current across annual .NET releases?" / "An upgrade broke prod but the tests passed" [Med, about 2]**
- *Strong:* treat upgrades as routine work: central package management, read the breaking-changes list, canary deploys watched over a full traffic cycle. When an upgrade breaks prod despite green tests, the gap is usually mocked dependencies, so add contract or integration tests and staged rollout ([codewithmukesh Q16/Q34](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). *Red flags:* "We upgrade when a security patch forces it"; "we need better coverage."

## AI tools: the one new standard question of 2026

**16. "How do you use AI tools in your work? When do you *not* use them? How do you review AI-generated code?" [High (new), 5+ sources, all 2025–2026]**
- *Context:* late in 2024, fewer than 5% of Woven's customers allowed GenAI in live rounds ([Pragmatic Engineer](https://newsletter.pragmaticengineer.com/p/how-genai-changes-tech-hiring)). By 2026, Meta, Rippling, Google and Docker allow it ([IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews); [PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)). Policies still differ: Sonar bans AI on the hiring-manager call itself ([Sonar](https://www.sonarsource.com/de/legal/ai-use-guidelines-for-interviewing/)). Karat's survey of 400 engineering leaders calls for assessing "AI fluency" alongside judgment ([Karat](https://karat.com/engineering-interview-trends-2026/)).
- *Signal:* "judgment, not enthusiasm" ([Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)). Show calibrated trust and ownership of what you approve.
- *Strong:* name 2–3 tools and the tasks you use them for (boilerplate, tests, exploration). Scale trust to risk: be wary of DB, concurrency, security-boundary and niche-library code. Check imports and signatures, run edge cases, and review generated tests, because they can share the code's mistakes ([techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/); [GitHub Docs](https://docs.github.com/en/copilot/tutorials/review-ai-generated-code)). Keep diffs small. The author must be able to explain every line, and review capacity becomes the bottleneck ([codewithmukesh Q35](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)). Have one concrete story where the AI was confidently wrong.
- *Follow-ups:* "Walk through an AI-generated PR you reviewed last week"; "a time AI code looked right but was wrong" ([techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)); "Why did you accept or reject that suggestion?" ([IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews)); "Where could AI have helped in this solution?" ([LeadDev](https://leaddev.com/ai/why-expect-candidates-ai-hiring-process)).
- *Red flags:* "the AI wrote that part"; being unable to explain accepted code (about 1 in 5 candidates, per IEEE Spectrum); refusing AI on principle, which reads as rigid; "I use AI for everything" ([Interview Guys](https://blog.theinterviewguys.com/?p=10683)); "we'll validate the output" with no specifics ([Formation](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers)); over-engineering because the AI suggested it; hardcoded secrets ([LeadDev](https://leaddev.com/ai/why-expect-candidates-ai-hiring-process)).
- *Thin evidence:* one 2026 prep source says hiring managers ask candidates to estimate the cost of running AI-assisted code in production ([techinterview.org](https://www.techinterview.org/post/3233475366/domain-expertise-vs-ai-fluency-senior-interview-2026/)). Have a short answer on Azure and token cost, but don't over-prepare.

## Collaboration and process: a stated decision rule beats a list of steps

**17. Prioritisation: "How do you handle competing priorities when everything is urgent?" [High]**
- *Strong:* state your decision rule (urgency, value, risk, dependencies) ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)), who you informed, and when you pushed back on a load that couldn't be sustained ([Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)). incident.io's 75-minute hiring-manager round makes this a scoping exercise on a hypothetical project ([incident.io](https://incident.io/blog/how-we-interview-engineers-in-2025)).
- *Red flag:* "I make lists" ([Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)).

**18. Technical disagreement: "How do you handle disagreements with co-workers / about a technical direction?" [High]**
- *Signal:* Shahdeo calls conflict "the highest-signal behavioral question."
- *Strong:* start from the shared goal, show how evidence changed the discussion, and how the group committed ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)). Show respect for the other view, sometimes a changed mind or a better third option, and disagree-and-commit with a manager ([Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)). *(Inferred additions:* a prototype or ADR to settle it, a timebox, clean escalation, revisiting with metrics.)
- *Variants:* "a talented engineer keeps questioning your decisions"; "senior managers disagree on requirements" ([Workable](https://resources.workable.com/senior-software-engineer-interview-questions)).
- *Red flags:* the punchline "the manager later admitted I was right"; treating agreement as the only sign of teamwork.

**19. Working with product and stakeholders: "How do you work with PMs?" / "A PM proposes a requirement you disagree with: how do you handle it?" [High]**
- *Strong:* get involved early on the problem, not the solution; offer options with their cost and risk; explain technical points in business terms ([CodeSignal](https://codesignal.com/blog/22-senior-software-engineer-interview-questions-and-answers/)). incident.io says "product thinking matters" ([incident.io](https://incident.io/blog/how-we-interview-engineers-in-2025)).
- *Field note:* a Docker senior candidate froze on this question because their team had no PM. Prepare a stakeholder example even if it comes from a nearby role ([PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)).
- *Red flags (inferred):* "us vs. them" language; "I implement the tickets."

**20. Mentoring and growing others: "How have you improved the engineers around you?" [High]**
- *Strong:* "an observable change, not a count of mentoring meetings" ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)), for example "the mentee now owns X." Use reviews and design discussions as teaching. *Variants:* "team-wide or individual feedback?"; "what techniques do you use when reviewing others' code?" ([Workable](https://resources.workable.com/senior-software-engineer-interview-questions)).
- *Red flag:* the lone wolf ([Built In](https://builtin.com/software-engineering-perspectives/hire-software-engineers)).

**21. Ambiguity: "How do you approach an ambiguous problem or unclear requirements?" [High]**
- *Strong:* name the missing information, take a first step you can reverse, and say what signal you'll use to adjust ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)).
- *Red flag:* "scheduling meetings instead of driving a decision" ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-senior-candidates/)).

**22. Technical decisions and buy-in: "How do you make a trade-off / get a decision adopted?" [High as trade-off, Med as buy-in]**
- *Strong:* compare at least two credible options against the constraints that mattered, say what you gave up and why ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority); [Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)), and explain your framework rather than a list of actions ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-senior-candidates/)).
- *Reflection follow-up:* "a decision you'd make differently today": name the context that made it reasonable and the signal that exposed it. Red flag: "I can't think of one" ([codewithmukesh Q28](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/)).

**23. Staying current: "How do you keep up with technology?" [High]** Asked at Stripe and listed by Workable, often with "do you contribute to open source?" ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-questions/); [Workable](https://resources.workable.com/senior-software-engineer-interview-questions)). In 2026 it often turns into the AI question (item 16). *(Inferred)* A strong answer names a concrete habit and something you recently adopted or rejected, and why.

**24. Estimation and missed deadlines: "How do you estimate?" / "How do you deal with a missed deadline?" [Med]** Amazon asks the deadline version ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-questions/)). *Strong:* give ranges with stated assumptions, compare with similar past work, map dependencies; don't pass an estimate along unchecked as the timeline ([MentorCruise](https://mentorcruise.com/questions/projectmanagement/), PM-role source). *(Inferred)* Run spikes to reduce unknowns, re-estimate, and flag a slip early rather than at the deadline.

**25. Onboarding: "How do you onboard a new hire?" / "advice for a new team member" [Med]** ([Workable](https://resources.workable.com/senior-software-engineer-interview-questions)). *Strong:* a concrete process (pairing, written expectations, a named buddy, scheduled check-ins). "I support them and check in regularly" is not enough ([dataford.io](https://dataford.io/questions/onboarding-a-new-engineer-fast), snippet only). Ramp-up commonly takes 3–6 months ([O'Reilly](https://www.oreilly.com/library/view/the-engineering-executives/9781098149475/ch21.html)). *(Inferred)* Also prepare how you ramp up on a new codebase yourself; item 13 covers the hard version.

**26. Cross-team work and dependencies [Med]** The senior level "drives cross-team dependencies through technical leadership" ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)). Airbnb asks how you worked with senior management and several internal teams ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-questions/)).

**27. Measuring impact: "How do you know it worked?" [Med, mostly as a follow-up]** Expect "What happened six months later?" Red flag: "We shipped it" with no measure of success ([PracHub](https://prachub.com/resources/software-engineer-hiring-manager-interview-questions-signals-and-seniority)).

**Lower-frequency process questions (keep a two-sentence answer ready):**
- *Scope creep:* agree scope early and route changes through an explicit process; don't flatly refuse and don't silently absorb the work ([startup.jobs](https://startup.jobs/interview-questions/senior-software-engineer); red flags inferred). [Low–Med, mostly PM-role sources]
- *Status and risk communication:* usually part of the prioritisation and deadline answers. Red flag: one-way broadcasting without checking people understood ([Tech Interview Handbook](https://www.techinterviewhandbook.org/behavioral-interview-senior-candidates/)). [Med]
- *Ceremonies / working agreements:* "How regularly do you meet with your team?" ([Workable](https://resources.workable.com/senior-software-engineer-interview-questions)). [Low]
- *Remote / async:* interviewers look for autonomy and evidence that you've thought about how remote work runs ([LeadDev](https://leaddev.com/career-paths-progression-promotion/what-top-companies-are-looking-great-remote-technical-interview)). [Low–Med]
- *Preferred team or manager; why this role:* tie your next growth problem to this role. A list of grievances is a red flag ([Vinit Shahdeo](https://vinitshahdeo.substack.com/p/hiring-manager-round-software-engineers)). [Med]

## Recruiter screens check fit and logistics, not craft

A recruiter screen lasts 20–30 minutes, is usually run by a non-engineer, and is scored on about 4–5 yes/no boxes. Any technical check is resume verification ([techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)). Gaps between your pay expectation and the band are "one of the most common reasons a screen ends in a reject," and refusing to give any number "reads as difficult." Lead your pitch with current work and one number, in 90 seconds to 2 minutes (same source). Expect these items:

- Walk me through your background (short version)
- Current stack: C#/.NET version, Azure/AWS, databases; your day-to-day role
- Why are you looking? Why now? Why this company? ("I'm open to new things" is a soft reject)
- What are you looking for next? Target level (senior vs. staff)
- Salary expectations: give a range, base and total
- Notice period and earliest start date
- Other interview processes and their deadlines
- Work authorization and sponsorship, now or in the future
- Remote, hybrid or onsite; office days; relocation; time-zone overlap
- Team size and structure *(common practice; not in the cited sources)*
- Availability for the next steps

Sources: [Glassdoor](https://www.glassdoor.com/blog/guide/screening-interview/); [Brown, Apr 2026](https://masterscareers.brown.edu/blog/2026/04/15/preparing-for-a-screening-call/); [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews).

## What the evidence cannot tell you

There are **no interview-level frequency counts**. Reddit, full Glassdoor pages and Blind threads were unreachable, and no Pragmatic Engineer or LeadDev craft-question list exists outside paywalls. The rankings above come from prep sites, employer question banks and a handful of first-person reports, and prep vendors have a commercial reason to inflate trends. No source gives a full senior vs. mid-level rubric for each area, so the per-area "inferred" lines are synthesis. Evidence that **.NET or enterprise shops** lean toward concrete practice questions (unit testing, API versioning, security, CI/CD to Azure) rests on one Glassdoor snippet and vendor guides. Whether banks and consultancies ask the AI question as often as big tech and startups is unknown. Several red flags for estimation, scope creep and onboarding come from project-manager-role sources or search snippets, not engineering interviews.

## Conclusion

The practical takeaway is that this is **about 15 answer kits, not 27 questions**. Several questions merge: code quality, code review and AI review are one theme, "you own what you approve, enforced by systems." Tech debt, prioritisation and working with product are one theme, "a decision rule explained in business terms." Incidents, observability and releases are one theme, "mitigate, learn, then make the class of failure less likely." Each kit needs the same three parts: a 30–60 second approach, one real story with a number, and one thing you'd do differently. Follow-ups that change a constraint (a fixed deadline, a rollback that fails, an incident that resolves itself) are where interviewers check whether your judgment holds up, so rehearse those more than the opening answer.

For a .NET or cloud candidate, the stack-specific edge is narrow but real: naming the `dotnet-*` diagnostics ladder, Testcontainers and WebApplicationFactory, central package management and Key Vault turns a generic answer into a credible one. The AI question is the one most likely to separate senior candidates in 2026. A specific "here is where the AI was confidently wrong and how I caught it" story is the strongest single piece to prepare.
