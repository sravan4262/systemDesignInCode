# Phase 5: Behavioral, leadership and resume

One doc, worked top to bottom (sections 001–018, in order). Technical "explain X" questions are in [technical.md](technical.md).

**Drafts:** answers labelled "Draft answer (Claude…)" were written by Claude in my style on 2026-12-10. Their numbers are rough placeholders to learn the framing; in interviews I use the real numbers.

## Contents

- [001 · Phase 5: Behavioral, leadership and resume: start here](#s001)
- [002 · F. Growth, mistakes, learning](#s002)
- [003 · D. Conflict and collaboration](#s003)
- [004 · B. Ownership, impact, delivering results](#s004)
- [005 · G. Execution and quality](#s005)
- [006 · E. Influence and leadership](#s006)
- [007 · C. Ambiguity](#s007)
- [008 · H. Customer focus](#s008)
- [009 · I. AI questions](#s009)
- [010 · K. How your team works, and how you work (process and practice)](#s010)
- [011 · A. Openers and motivation](#s011)
- [012 · Resume deep dive: defend every line](#s012)
- [013 · Deep dive 1 (backend): on-prem search → Azure AI Search](#s013)
- [014 · Deep dive 2 (AI): Byte AI hybrid search and "For You" feed](#s014)
- [015 · Leveling and technical-leadership signals](#s015)
- [016 · Resume rewrite and positioning](#s016)
- [017 · Job search logistics](#s017)
- [018 · Compensation and negotiation basics](#s018)

---

<a id="s001"></a>

## 001 · Phase 5: Behavioral, leadership and resume: start here

Phase 5 covers M29 (stories and question bank), M30 (deep dives, motivation, leveling) and M31 (resume and job search) as one set of numbered docs. Work through them **in number order**. Each section doc holds the general questions senior loops ask, the questions about my own resume that fit there, and the STAR stories that answer them (behavioral stories *are* the resume told as stories).

⭐ = asked in almost every loop. **Trimmed 2026-11-24 (learner):** docs 004–011 keep only a few questions that cover each topic; near-duplicates were removed (stories still answer them if asked).

### The order, and why
| # | Doc | Plan | ⭐ questions | Why this position |
|---|---|---|---|---|
| 001 | This page | M29 | — | The rules, the story inventory, the gaps |
| 002 | [002-growth-mistakes](#s002) | M29 · F | F1 | The failure story is the hardest to find and asked every time: find it first |
| 003 | [003-conflict-collaboration](#s003) | M29 · D | D1, D2, D5 | The other story most people lack |
| 004 | [004-ownership-impact](#s004) | M29 · B | B1, B3 | Your biggest stories (search migration, cost savings, Byte AI); most-asked section |
| 005 | [005-execution-quality](#s005) | M29 · G | G1, G2 | Bugs and incidents (deadlock, weekend incident, FedRAMP fixes) |
| 006 | [006-influence-leadership](#s006) | M29 · E | E1 | Leading the team, standards, adoption |
| 007 | [007-ambiguity](#s007) | M29 · C | C1 | Mostly reuses stories from 004 |
| 008 | [008-customer-focus](#s008) | M29 · H | — | Short; reuses stories |
| 009 | [009-ai](#s009) | M29 · I | I1, I2 | AI tools at work; ties to Phase 4 |
| 010 | [010-team-process](#s010) | M29 · K | — | Facts, not stories: quick |
| 011 | [011-openers-motivation](#s011) | M29 · A + M30 | A1, A2, A3, A7 | "Tell me about yourself" summarises all the stories, so write it last |
| 012 | [012-resume-deep-dive](#s012) | M31 | — | Defend every resume line, technically |
| 013 | [013-deep-dive-azure-ai-search](#s013) | M30 | — | 20-minute backend deep dive |
| 014 | [014-deep-dive-byte-ai](#s014) | M30 | — | 20-minute AI deep dive |
| 015 | [015-leveling-and-leadership-signals](#s015) | M30 | — | Make every answer sound senior/staff |
| 016 | [016-resume-rewrite](#s016) | M31 | — | Rewrite the resume to match the stories |
| 017 | [017-job-search](#s017) | M31 | — | Targets, referrals, tracker, recruiter screen |
| 018 | [018-negotiation](#s018) | M30 | — | Needed at the screen and the offer |

**Phase 5 is done when:**
- every question in 002–011 has a rehearsed story or answer under 3 minutes (M29);
- the two deep dives survive five levels of "why", and the motivation answers are clear (M30);
- 2–3 reviewed resume variants, matching profiles, a target list with referrals requested, and the first applications sent (M31).

**Privacy:** the repo is public, and the learner is fine with their career details being in it (2026-11-24). Never commit the resume file, secrets, compensation or colleagues' names.

**Rules for every story:** numbers (scope, team size, metrics, impact), "I" not "we", a "what I'd do differently", under 3 minutes, follow-ups ready ("what exactly was *your* part?", "what would you do differently?").

### Story inventory (from the resume + notes)
25 stories. Each lives in one section and can answer questions in others.

| Story | Where | Lives in | Answers |
|---|---|---|---|
| ST1 · Four vulnerabilities fixed ahead of SLA during FedRAMP High | Citrix | [005-execution-quality](#s005) | G7, G6, B3, G4 |
| ST2 · 4 Windows VMs → Linux Kubernetes pods (~$20K/yr) | Citrix | [004-ownership-impact](#s004) | B13, B8, B4 |
| ST3 · Cleanup jobs for orphaned Azure images (97% cut, ~$34K/yr combined) | Citrix | [004-ownership-impact](#s004) | B12, B6, B2, B8 |
| ST4 · FedRAMP asset inventory: a ~14K-resource script, then a RegScale POC | Citrix | [004-ownership-impact](#s004) | B14, B9, E2, B6 |
| ST5 · Policy-as-code and Splunk-as-code (each update ~60 → under 10 min) | Citrix | [006-influence-leadership](#s006) | E9, B6, E1 |
| ST6 · Azure OpenAI vulnerability-triage tool (weekly manual → daily automated) | Citrix | [009-ai](#s009) | I7, I1, I2, I6, B6 |
| ST7 · Earning credibility fast in a new org | Citrix | [006-influence-leadership](#s006) | E8, E2, G2 |
| ST8 · On-prem wildcard search → Azure AI Search (>98% latency cut) | UPMC | [004-ownership-impact](#s004) | B10, B1, A5, B4, H2 |
| ST9 · Solr vs. Azure AI Search: choosing the technology | UPMC | [004-ownership-impact](#s004) | B9, E2, F2 |
| ST10 · Owning 10 microservices, 25 workers and 8 databases | UPMC | [004-ownership-impact](#s004) | B11, G8, B1 |
| ST11 · Lead developer of a 12-person team: standards, reviews, mentoring | UPMC | [006-influence-leadership](#s006) | E4, E7, E6, E5, K3 |
| ST12 · CI/CD in Azure DevOps: deploys ~8–10 min → under 2 | UPMC | [004-ownership-impact](#s004) | B6, E1 |
| ST13 · Azure OpenAI at a health plan: natural-language queries | UPMC | [009-ai](#s009) | I8, D4, I6 |
| ST14 · Patient/member Saga sync: ~20 min → under a minute | UPMC (notes, not on the resume) | [008-customer-focus](#s008) | H1, B7, B1 |
| ST15 · Weekend search-latency incident (0-character searches) | UPMC (notes) | [005-execution-quality](#s005) | G2, H1, G5 |
| ST16 · Consumer vs. API deadlock, found from deadlock reports | UPMC (notes) | [005-execution-quality](#s005) | G1, G5 |
| ST17 · MSMQ silently dropping messages → RabbitMQ + monitoring | UPMC (notes) | [005-execution-quality](#s005) | G5, B2, E1 |
| ST18 · WCF → Web API modernisation / refactoring a tightly coupled MVC app | UPMC (notes) | [005-execution-quality](#s005) | G3, E2 |
| ST19 · Byte AI: building and launching a product solo | Side project | [004-ownership-impact](#s004) | B15, C1, C2, B4, F3, H3, A5 |
| ST20 · Infinity Finances: a FIRE planning app | Side project | [002-growth-mistakes](#s002) | F3, I1 |
| ST21 · A disagreement with my TrueSpend co-founder | Side project | [003-conflict-collaboration](#s003) | D8, D2, A14 |
| ST22 · Records missed by my migration tool | UPMC | [002-growth-mistakes](#s002) | F1, G3, G4 |
| ST23 · Splunk Enterprise → Splunk Cloud ingestion in 5 weeks, inside the FedRAMP boundary | Citrix | [004-ownership-impact](#s004) | B3, B1, B6 |
| ST24 · On-call: queue consumer crashing on startup after a deploy (empty Redis secret) | UPMC | [005-execution-quality](#s005) | G2, G1, G5 |
| ST25 · Two deadlines, one person: user-facing VDA launch feature vs. FedRAMP COGS reduction | Citrix | [007-ambiguity](#s007) | C3, D (managing up) |

### Resume deep dive
[012-resume-deep-dive](#s012): technical "defend this line" questions for every resume bullet, plus consistency risks an interviewer may catch.

### L. Questions to ask your interviewers
- What's the team's biggest challenge right now? What does success look like at 6 and 12 months?
- How are technical decisions made (RFCs, ADRs, design reviews)?
- What separates senior from staff here?
- How does the team use AI tools?
- What was the last incident, and what changed after it?
- How do on-call and deployments work? How does cross-team collaboration happen?

---

<a id="s002"></a>

## 002 · F. Growth, mistakes, learning

They test self-awareness. A failure story with no real failure in it is the most common way to lose this signal.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| F1 ⭐ | Your biggest mistake or failure, and what changed afterwards | Owning a real failure + a systemic change | ST22 |
| F2 | A time you were wrong and changed your mind | Intellectual humility | ST2 |
| F3 | Learning a new technology fast | Learning approach, speed | ST5 |
| F4 | How do you stay current? | Concrete habits | F4 answer |
| F5 | What separates senior from mid-level, and senior from staff? | You understand the level you're interviewing for | F5 answer |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| F6 | Electrical engineering to software: how did you learn it? | Learning ability, motivation | F6 draft (Claude) |
| F7 | SwiftUI and React Native for side projects: how do you learn a new stack fast? | Learning approach | F7 answer (ST19) |
| F8 | Which part of the Citrix cloud / FedRAMP work was new to you, and how did you ramp up? | Ramping up in a new domain | F8 draft (Claude), or use F3 |

### Stories
#### ST22 · Records missed by my migration tool (UPMC, Azure AI Search migration)
- **Answers:** F1 ⭐ (also G3, G4; part of ST8)
- **My answer (my words):**
  > During our search migration to Azure AI Search, I built the tool that migrated millions of records into the index. My mistake was in that tool: roughly a few thousand records were never migrated, and users couldn't see data they should have been seeing.
  >
  > I immediately went through the tool's logs to find which records were missing, and realized the tool had a bug where it reported the wrong numbers. One batch of records went under the radar and was never imported. It happened because of an edge case in production data. I had written test cases and done a few checks to make sure all the data was imported, but the checks relied on what the tool reported.
  >
  > Now, for any migration with a lot of data, I check the batch ranges and the keys actually imported against the source, not just the tool's count. I make sure any failure is clearly visible, so there's no silent success. I rehearse on production-like data before the real run, and I only switch users over after that check passes.
- **Follow-ups to prep:** What would you do differently? How did your manager react? Has it happened since? What did the team change, not only you?
- **Grade:** 5/10 on first attempt (2026-11-24); "what changed" now concrete.

#### F2 · Windows VMs: Windows pods → Linux containers (Citrix, same project as ST2)
- **Answers:** F2 (also B13, B4; the STAR version of the project is ST2 in [004-ownership-impact](#s004))
- **My answer (my words):**
  > On the Windows VM to Kubernetes migration, I proposed moving these Windows VMs to Windows-based Kubernetes pods.
  >
  > A teammate showed me that for this particular service, it could run on Linux as well, so there was no need for Windows.
  >
  > I started reviewing that evidence: I went through the VMs to see which services were running, and found Linux alternatives for the Windows-based services.
  >
  > I went with the Linux-based approach. It was cheaper, because there was no need for new Windows-based nodes.
  >
  > Now, before I propose a migration, instead of assuming that Windows to Windows is the right call, I check the services, then check the Linux alternatives, and come up with a plan to migrate without any downtime.
- **Follow-ups to prep:** Why didn't you check what was running before you proposed it? How did you tell the team? How do you know when to hold firm vs. change?
- **Grade:** 6/10 on first attempt (2026-11-24); challenge and lesson now concrete.

#### F3 · Learning Azure Automation in 6 weeks: Splunk Enterprise → Splunk Cloud (Citrix, part of ST5)
- **Answers:** F3 (also F8; the resume line is ST5 in [006-influence-leadership](#s006))
- **My answer (my words):**
  > Our team was migrating from Splunk Enterprise to Splunk Cloud. All the data had to be pushed into Splunk Cloud through its API, and this had to happen within our compliance boundary. Azure Automation is one tool that runs within the boundary and meets those requirements for pushing the data. I had about 6 weeks before Splunk Enterprise shut down, and all the compliance data had to be migrated and validated by then.
  >
  > So I needed to learn Azure Automation: how it works and how it runs within the boundary. I read through our company docs to find out how it runs within the boundary, and read the official docs. I used AI to speed up the research on how to build the automations, then confirmed what it told me against the docs.
  >
  > Then I built a small prototype and ran end-to-end tests to check that the data was being pushed into the Splunk Cloud index and was visible. I made sure it was reviewed by an SME in these areas, and I shipped on time.
- **Follow-ups to prep:** How does the runbook authenticate, and where is the Splunk token stored? What happens when a push fails (retries, duplicates)? How often does it run, and who notices if it stops? Why push and not pull?
- **Grade:** 7/10 on first attempt (2026-11-24); timeframe and AI verification added.

#### F4 · How I stay current (habits + the AI skill at Citrix)
- **Answers:** F4 (also I1, I6, E1)
- **My answer (my words):**
  > There are a couple of blogs I follow regularly to keep myself up to date. Along with that, I follow a few people on LinkedIn who share useful insights about tech stacks and AI models: detailed analysis of what's new, and how it's better than the previous version.
  >
  > One time, I learned about AI skills from one of those posts, and it reminded me of a similar problem I had at Citrix. So I implemented it and created an AI skill. I let it run for a few days and found it quite useful, then I shared it with the team, and it became part of the repo.
- **Follow-ups to prep:** Which blogs, and who on LinkedIn? What did the skill do, and what problem did it solve? How did the team start using it? Something you learned recently that changed your opinion? A technology you're skeptical of?
- **Grade:** 7/10 on first attempt (2026-11-24): a real example that went from learning to the team's repo; name the blogs and the people, and say in one line what the skill did.

#### F5 · Mid-level vs. senior vs. staff, and where I am
- **Answers:** F5 (see [015-leveling-and-leadership-signals](#s015))
- **My answer (my words):**
  > A mid-level developer delivers a well-defined feature. A senior takes a vaguely defined problem, refines it, delivers it, and owns it end to end. A staff engineer works across different teams, provides technical direction and sets standards.
  >
  > At UPMC, I owned 10 different microservices, and I led the search migration, which had substantial results.
  >
  > At Citrix, I led and delivered the first-of-its-kind VM migration to Kubernetes, then set the CI/CD policies and the Azure Policy-as-code standards. Along with that, I created an AI skill that is used by multiple teams, and I led the migration from Splunk to Splunk Cloud.
- **Follow-ups to prep:** Which of these reached beyond your own team? What was "first of its kind" about the VM migration? Which teams use the AI skill? What would you need to do to be staff here?
- **Grade:** 7/10 on first attempt (2026-11-24): a clear model with real examples; keep the claims consistent with your other stories.

#### F7 · Learning SwiftUI for Byte AI's iOS app (side project, ST19)
- **Answers:** F7 (also F3)
- **My answer (my words):**
  > I read some official docs, asked AI to speed up the research, and then cross-verified it. I first built a very small end-to-end prototype. Once I was comfortable, I started building screens slowly, one piece at a time.
  >
  > Once a piece was built, I connected my phone to my Mac and debugged it to see how it was performing. Since the backend was already built and serving the web app, I connected to my test instance of the backend and ran some tests.
  >
  > I took small steps: building multiple screens, adding tests, adding CI/CD pipelines, getting it deployed. Then I set up the Apple developer account and submitted the app for App Store approval. It was denied, and Apple asked for more. It was a very good learning curve. I have another app in progress, and I would definitely do it again.
- **Follow-ups to prep:** Why did Apple deny it, and what did you change? What surprised you about SwiftUI compared with React? How do you test the iOS app?
- **Grade:** 7/10 on first attempt (2026-11-24): a clear, incremental method with a real setback.

#### F6 · Electrical engineering to software
- **Answers:** F6
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I did my master's in electrical engineering, and the part I enjoyed most was the programming: the C and MATLAB work in my courses and a project where I wrote the software side. I realised I liked building software more than hardware.
  >
  > So I taught myself C#, SQL and web development through online courses, books and small projects, about a year of evenings. My first job was at Accenture in 2017 as a full-stack .NET developer, working on SQL Server stored procedures, WCF services and WPF apps. I learned most on the job: taking real tickets, reading the existing code and asking a lot of questions in code reviews.
  >
  > Then I joined UPMC and grew there over about 8 years, from developer to owning 10 microservices and leading the search migration.
  >
  > The engineering background still helps: it taught me to think in systems, and to debug methodically instead of guessing.

#### F8 · Ramping up on FedRAMP High at Citrix
- **Answers:** F8 (also F3, E8)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Before Citrix I'd worked in Azure commercial at UPMC, but never inside a FedRAMP High boundary. A lot was new: no internet calls from inside the boundary, container images go to the commercial Artifactory and get replicated into the gov one, every prod change goes through change control, and vulnerabilities have SLAs.
  >
  > I ramped up by reading our internal boundary docs and the FedRAMP control docs, shadowing a teammate on deployments and on-call for my first few weeks, and asking a lot of questions before proposing any change.
  >
  > Within the first two months I understood the policy deployment process well enough to automate it (E8), and later I became one of the FedRAMP admins.
  >
  > What I learned: in a compliance environment, learn the rules first, then improve things inside them.

#### ST20 · Infinity Finances: a FIRE planning app (Side project)
- **Answers:** F3, I1
- **Known (resume / notes):** Multi-calculator financial-independence app (Next.js, Hono API, Supabase): month-by-month simulation with Monte Carlo and tax-optimised withdrawal sequencing; Gemini for structured extraction of inputs from natural language.
- **Follow-ups to prep:** How do you validate the Gemini extraction? How did you test the simulation?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I built Infinity Finances because I was planning toward financial independence myself, and the calculators I found assumed the same average return every year and ignored taxes.
  >
  > It's a solo project: Next.js on the front end, a Hono API and Supabase. The two things I had to learn were the finance domain and Monte Carlo simulation. Instead of assuming the market returns the same every year, the app runs 5,000 month-by-month simulations with random return sequences and shows the probability the money lasts. It also orders withdrawals across account types to minimise tax.
  >
  > I used Gemini so users can describe their situation in plain English, and it extracts structured inputs. I never trust that blindly: every extracted value is validated against the schema and shown back to the user to confirm before anything runs. To test the simulation, I checked it against cases where I know the answer, like zero volatility.
  >
  > It's live with about 100 users. What I'd do differently: ship one calculator really well first, then add the others.

---

<a id="s003"></a>

## 003 · D. Conflict and collaboration

Every loop asks at least one. They test whether you disagree with data and respect, reach a resolution, and can commit to a decision you argued against.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| D1 ⭐ | A disagreement with a peer | Data over opinions, respect, a resolution | D1 answer (same project as F2 / ST2) |
| D2 ⭐ | A disagreement with your manager or a more senior engineer | Pushing back respectfully; disagree and commit | D2 answer (ST9 → ST8) |
| D3 | Two teams that couldn't agree on a path | Cross-team influence | D3 draft (Claude; same project as D2) |
| D4 | A difficult or non-technical stakeholder | Empathy, translating tech to business | D4 answer (Splunk, F3) |
| D5 ⭐ | Critical feedback you received, and what you changed | Coachability | D5 answer (also A7) |
| D6 | Negative feedback you gave to someone | Directness with care | D6 answer (also E6, E4) |
| D7 | Working with someone whose style was very different from yours | Adaptability | D7 answer (VM migration) |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| D8 | A disagreement with your TrueSpend co-founder | Conflict, disagree and commit | ST21 draft (Claude) |

### Stories
#### D3 · Platform team vs. application team: Solr or Azure AI Search (UPMC, same project as D2)
- **Answers:** D3 (use D2 instead if D2 was already asked in the loop)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > When we planned the search migration at UPMC, two groups wanted different things. The platform team wanted Azure AI Search because it's fully managed. Our application team wanted to stay on Solr, because it was already running in every environment and nobody on the team had used Azure AI Search.
  >
  > I was on the application side, and I'd raised the concern myself. Instead of arguing preferences, I suggested we put both options on the same list: the effort we spent keeping Solr up, about 2–3 days a month across the team on Java versions, runtimes and patching vulnerabilities in every environment, against roughly 6 weeks of learning curve and migration effort for Azure AI Search. We went through it in a one-hour meeting with both leads and about 6 engineers.
  >
  > Once the numbers were on the table, it was clear that Azure AI Search removed most of the infrastructure work, so both teams agreed. I committed fully and led the migration, which delivered sub-second search and more than a 98% latency cut.
  >
  > What I learned: when two teams disagree, get them to agree on the criteria first; then the decision mostly makes itself.

#### ST21 · A disagreement with my TrueSpend co-founder (Side project)
- **Answers:** D8, D2, A14
- **Known (resume / notes):** Co-founder of TrueSpend (geo-based credit-card rewards optimiser; React Native + .NET 9; Plaid, Stripe, Azure OpenAI; in development).
- **Follow-ups to prep:** What did your co-founder think, in their words? Would you decide the same today?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > My co-founder and I disagreed on how much to build before launching TrueSpend. They wanted the full feature set in the first version: card recommendations, Plaid-linked spending insights and the paid tiers. I wanted a smaller MVP with just the location-based card recommendation, to get real users sooner.
  >
  > I first made sure I understood their reasoning: a thin first version might not impress users enough to come back. My point was that we didn't know which features users wanted until they used it.
  >
  > We agreed to settle it with something we could check. We listed every feature and asked 10 people in our target group which ones they'd use in the first week. Most picked the recommendation and the spending insights, so we compromised: those two in the first version, and the paid tiers after launch.
  >
  > Once we decided, I committed to it, even on the parts I'd argued against. What I learned: with a co-founder there's no manager to break a tie, so agree on how you'll decide before you argue about what to decide.

#### D1 · Windows vs. Linux containers for the VM migration (Citrix, same project as F2 / ST2)
- **Answers:** D1 ⭐ (same story as F2: in one loop, use it for only one of them)
- **My answer (my words):**
  > During the VM migration to Kubernetes, I proposed migrating these Windows VMs to Windows-based containers. A teammate suggested that for these particular VMs, we should migrate to Linux-based containers instead.
  >
  > I first made sure I understood his suggestion, and we agreed we were both trying to achieve the same goal. His suggestion was about achieving it with less cost: instead of creating separate Windows-based node pools, we could use the Linux-based pools we were already running. My suggestion was about achieving it with less downtime, fewer code changes, and not having to worry about breaking dependencies.
  >
  > I did some research, created a small prototype, deployed it to staging and ran some tests. It showed this could be done with zero downtime, without too many code changes, and definitely without breaking any dependent callers, on the Linux-based pools we already had. The prototype proved it, so I re-proposed migrating these VMs to Linux-based containers.
  >
  > We still work very closely, and I always value his opinion.
- **Follow-ups to prep:** What did you disagree on most? What would you have done if the prototype had failed? How did you tell the rest of the team? What code did change? (Keep this consistent with F2.)
- **Grade:** 6/10 → 7/10 after adding the shared goal and both trade-offs (2026-11-24): evidence-based and respectful.

#### D2 · Solr vs. Azure AI Search, raised in the design review (UPMC, ST9 → ST8)
- **Answers:** D2 ⭐ (also F2, B9, E2; the migration itself is ST8 in [004-ownership-impact](#s004))
- **My answer (my words):**
  > We were planning to migrate our search data to Azure AI Search. The team was already using Solr, but the expectation was to move to Azure AI Search, and a platform engineer was pushing for it.
  >
  > I raised my concern in the design review: the team was already using Solr, it was working well, and all the infrastructure was set up across every environment, so why move to a new tool altogether? It would be the team's first time using Azure AI Search, which meant a big learning curve and a lot of development and testing time.
  >
  > The platform engineer gave his reasons for Azure AI Search: it's a fully managed service, while Solr needs a lot of infrastructure management across multiple instances in every environment. We kept seeing issues with Solr around maintaining specific Java versions and runtimes, and being open source, it had vulnerability issues to keep patching.
  >
  > After discussing the trade-offs, I looked at the numbers and realised how much development effort it took just to keep Solr up and running. Azure AI Search was the right approach, because it removes most of that infrastructure management. Once we decided, I committed fully and led the migration, which delivered sub-second results, a more than 98% latency reduction.
  >
  > What I learned: just because a team is using a tool and it works fine doesn't mean we should stick with it. We should look at the trade-offs, how it affects the team, what the alternatives are, and what we gain by moving. This also set a standard for future migrations like this.
- **Follow-ups to prep:** How senior was the platform engineer? What were the numbers (hours a month on Solr, vulnerabilities)? What did you give up by leaving Solr? Would you decide the same today?
- **Grade:** 6/10 → 7/10 (2026-11-24): fair on both sides, settled by numbers, disagree-and-commit ending.

#### D4 · A director's unrealistic deadline for the Splunk Cloud migration (Citrix, same project as F3)
- **Answers:** D4 (also E3 pushing back on a deadline, B3)
- **My answer (my words):**
  > A director set an unrealistic deadline for our Splunk migration. It was hard to meet: we were the first team moving to a new Splunk Cloud instance, so the infrastructure had to be set up first, and then the data had to be ingested. This was government compliance data, so it had to be ingested very carefully. It involved a lot of teams and millions of records across 40 different tables. Pushing data with Azure Automation was something nobody in the teams had done before, so there was a big learning curve, and given how critical the data was and the PII in it, it had to be approached carefully. Even after migrating, every team had to cross-verify that their data matched across both instances.
  >
  > So I had a discussion with the director and explained what we were dealing with: compliance data, PII, a new way to ingest data, then running tests to make sure there was no data mismatch, then each team running their tests to make sure their dashboards were up to date, then a new CI/CD process for those dashboards, and the alerts that needed to be migrated.
  >
  > After discussing the trade-offs, the director (and directors) agreed the deadline was unrealistic. I proposed a new, realistic date, and we achieved it successfully.
- **Follow-ups to prep:** What were the original and new dates? Why did the director want the earlier date (licence expiry, cost)? Did you offer options, like moving the most critical data first? (Keep the timeline consistent with F3's "about 6 weeks".)
- **Grade:** 7/10 on first attempt (2026-11-24): concrete scope explained in business terms, a new date that was met.

#### D5 · "Too technical with non-technical teams" (Citrix, half-year review)
- **Answers:** D5 ⭐ (also A7 weakness, D4)
- **My answer (my words):**
  > In my half-year review, my manager told me that I sometimes get too technical when discussing things with non-technical teams.
  >
  > At first I thought I was doing it on purpose, so that I was very clear in communicating and setting expectations. Then I asked for a few examples. My manager said that during PI planning, which involves non-technical teams, I was giving too much technical information about each feature or epic, more than the other teams needed to know.
  >
  > I took it as good feedback. In the following PI planning, I only discussed scope and delivery rather than technical detail, and I've started discussing the technical details in sprint planning, design reviews, or only with the team members who will be working on it.
- **Follow-ups to prep:** How did you know it worked (proof)? How do you decide how much detail an audience needs? Do you ask for feedback regularly now?
- **Grade:** 8/10 on first attempt (2026-11-24): real feedback, honest reaction, concrete change; add one line of proof it worked.

#### D6 · Feedback on a new mid-level engineer's PR (PR reviews)
- **Answers:** D6 (also E4 raising the bar, E6 mentoring)
- **My answer (my words):**
  > While reviewing PRs, I gave negative feedback to a mid-level engineer who had joined recently. They implemented a feature and raised a PR for review, but it didn't follow the coding standards the team follows, it was missing test cases, and it didn't include test plans in the work item for the QA team.
  >
  > I pointed these things out in the PR, then had a discussion with them. I pointed them to the docs we follow, how we frame test cases, and how to follow our ephemeral test plan process, and I pointed out a few mistakes and how they could be done more effectively.
  >
  > They acknowledged it, we discussed it, and they worked on all of these things. Going forward, I didn't see any of these issues in their PRs.
- **Follow-ups to prep:** Why did it matter (impact on QA, bugs)? How did they react? Was it an onboarding gap, and did you fix it for the next new joiner? What is the "ephemeral test plan process", in one line?
- **Grade:** 7/10 on first attempt (2026-11-24): specific, private follow-up, proof it worked.

#### D7 · Documentation-first vs. move-fast, with a platform engineer (Citrix, VM migration)
- **Answers:** D7 (also E2, E4)
- **My answer (my words):**
  > I'm someone who likes documenting things: creating ADRs for architecture decisions and approaches, so we can always refer back to them in future work.
  >
  > During the VM migration, I was following each step carefully: documenting everything, creating ADRs and sharing them for review and approval. I like my work to be reviewed by others, and only once it's approved do I move forward with the actual implementation.
  >
  > A particular platform engineer liked to get things done faster: no need for a POC, just complete the delivery as soon as possible. I, on the other hand, like to create a POC and a working solution, document it, write an ADR, get it reviewed, write test plans and test cases, get a working prototype in staging, and create a delivery plan and a rollback plan.
  >
  > I had a discussion with this platform engineer and explained each step: how it would benefit me, the team, and others who might work on this project or implement something similar. Meeting the deadline is important, and so is following a good, established process.
  >
  > They agreed, and I continued with my process. It has been useful for people new to this project, or creating something similar.
- **Follow-ups to prep:** What did you change about *your* way of working for them? Did the process slow delivery? When is a POC and an ADR overkill?
- **Grade:** 6/10 on first attempt (2026-11-24): a real style difference, but the story shows them adapting to you, not you adapting; it's also the 3rd use of the VM migration (F2, D1).

---

<a id="s004"></a>

## 004 · B. Ownership, impact, delivering results

Amazon's Ownership, Deliver Results, Bias for Action, Invent & Simplify, Frugality; Meta's 'scope' and 'ownership'. The most-asked section: have at least 3 strong stories here.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| B1 ⭐ | The largest-scope project you drove end to end | Scope, ownership, impact with numbers | B1 draft (VM migration, ST2) |
| B3 ⭐ | A missed deadline, or delivering under a tight one | Prioritisation, communication, honesty | ST23 (draft 6/10), ST1 |
| B6 | A process you simplified or automated | Invent & simplify, a measurable result | ST5 (draft 7/10, in 006), ST3, ST4, ST6, ST12 |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| B15 | Byte AI: why build it? How did you prioritise solo? Hardest call? What would you redo? | Bias for action, product sense | ST19 |

### Stories
#### B1 · SMTP Windows VMs → Postfix on AKS (Citrix, ST2), full draft
- **Answers:** B1 ⭐ (also B4, B8, B13; deep-dive material for 013-style follow-ups)
- **Status:** full draft in my words; I'll cut it down to ~3 minutes myself when rehearsing.
- **My answer (my words):**
  > The problem was to reduce operational and maintenance cost. There were a few Windows VMs inside the FedRAMP boundary used for all outgoing mail from within the boundary: all outbound email has to go through an SMTP service, not through public SMTP servers, hence the Windows VMs. The ask was to move these SMTP Windows VMs to AKS containers. This was the first migration like this, so there was no reference for me to check on how to approach it. Since it was being done to reduce cost, the final result had to reflect that, and the migration itself had to be done at negligible cost.
  >
  > First I looked into the Windows VMs and the services running on them, to set the scope of the migration: which services were running, checking the logs and identifying the dependencies, so it could be done with near-zero downtime and no users impacted. I found these VMs were used only as SMTP servers, in staging, test and prod.
  >
  > They had to move to AKS on Linux-based containers, and since no other services needed migrating, I only had to research Linux images for SMTP. There were a few candidates; I looked at how they differ and picked the one closest to the Windows VM. We needed email transfer, logs, FIPS and FedRAMP compliance, zero vulnerabilities and a retry mechanism. Postfix was the best candidate. I drafted a document on how the current process works and how the migration would work, set up ADRs, got them reviewed and created a POC.
  >
  > For the POC, I built the Postfix container image and pushed it to Artifactory. In FedRAMP no internet calls can be made, so the image is pushed to the commercial Artifactory and then replicated into the gov Artifactory. I created pipelines to pull the image from the gov Artifactory and deploy it to staging. The container deployed successfully, and I ran tests: emails being sent, the service up and running, logs being written and retained.
  >
  > Then the tricky part: making sure emails kept working without any change in the callers. I looked at all the dependent callers and found they use the SMTP domain name, so I only needed to point that domain name to the AKS cluster. Once the POC worked, I updated the deployment to build a prod-like image, deployed it to AKS with load balancing across multiple SMTP containers, and updated the DNS to point to the AKS cluster's load balancer IP. I triggered an email through the domain name: it reached the cluster, went to one of the containers, the email was sent, logs were retained in Splunk, and it was delivered. Along the way I learned a lot about networking.
  >
  > Then the rollback plan, in case the containers go down: I set up alerts for when all containers are down, and the step is to immediately change the DNS back to the VM load balancer IP. I tested it: I brought the containers down and triggered an email, which failed and was logged; I changed the DNS and triggered another one through the VM load balancer, which worked. Then I treated it like an incident, fixed the container issue and retried, and that worked too. So I had a tested rollback plan.
  >
  > After that I deployed to prod, changed the DNS, and monitored for 2 weeks. Once everything worked as expected, I brought the VMs down across the 3 environments and retired them: around $25,000 in realistic savings on the Azure subscription.
- **Fix before using:** the savings number (here ~$25K; resume says ~$20K/year: use one defensible number, per year) · tell the Linux choice the same way as F2/D1 (teammate's question → you checked) · "zero vulnerabilities" → "a clean vulnerability scan" · "first migration like this in our team/org".
- **Grade:** 8/10 on content (2026-11-24); too long for B1 (~6–7 min vs. 3).

#### ST2 · 4 Windows VMs → Linux Kubernetes pods (~$20K/yr) (Citrix)
- **Answers:** B13, B8, B4
- **Known (resume / notes):** Migrated 4 Windows VMs to lightweight Linux Kubernetes pods; removed Windows licensing and idle compute; ~$20K/year saved.
- **Follow-ups to prep:** Show the $20K math. What was the rollback plan? What broke? Why pods and not Azure Container Apps / Functions?

#### ST3 · Cleanup jobs for orphaned Azure images (97% cut, ~$34K/yr combined) (Citrix)
- **Answers:** B12, B6, B2, B8
- **Known (resume / notes):** Scheduled TeamCity jobs that delete orphaned Azure managed images and Compute Gallery versions; managed-image cost $2.1K → $62/month (97%); ~$34K/year combined.
- **Follow-ups to prep:** How did you make sure you never deleted an image still in use? Who approved it? What did 'combined' include?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At Citrix, I noticed in our monthly Azure cost review that managed images were costing about $2.1K a month. Our build pipelines created a new managed image and a new Compute Gallery version on every build, but nothing ever deleted the old ones, so they had been piling up for about two years.
  >
  > It wasn't assigned to me; I picked it up. The hard part was making deletion safe. I defined "orphaned" as: not used by any VM or scale set, not one of the latest 5 versions, and older than 30 days. I wrote scheduled TeamCity jobs for it, and first ran them in dry-run mode for two weeks, so they only logged what they would delete. I reviewed that list with the team and the image owners, and only then turned on deletion.
  >
  > Managed-image cost went from about $2.1K to $62 a month, a 97% cut, about $24K a year; with the old gallery versions, about $10K a year more, it's about $34K a year combined. Because it runs on a schedule, the waste can't grow back.
  >
  > What I'd do differently: tag images with an owner and an expiry at build time, so the job doesn't have to infer what's safe to delete.

#### ST4 · FedRAMP asset inventory: a ~14K-resource script, then a RegScale POC (Citrix)
- **Answers:** B14, B9, E2, B6
- **Known (resume / notes):** Python automation (Windows Task Scheduler) that inventories ~14K Azure resources to feed FedRAMP asset inventory and compliance reporting; delivered a RegScale proof of concept for the same inventory.
- **Follow-ups to prep:** Why Windows Task Scheduler and not Azure Automation or Functions? What happens when the script fails at 3 am? Build vs. buy: what tipped it?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > For FedRAMP, we have to keep an accurate inventory of every asset in the boundary. Before this, someone exported it into spreadsheets by hand once a month, which took about 2 days and was often out of date.
  >
  > I wrote a Python script that inventories about 14K Azure resources through the Azure APIs and produces the inventory for compliance reporting. It runs daily with Windows Task Scheduler on a VM inside the boundary, because that was the approved way to run it there at the time, and a full run takes about 20 minutes.
  >
  > Then the question was build or buy. RegScale is a compliance platform that could own the inventory, so I built a proof of concept with the same ~14K resources and compared the two on maintenance effort, cost, audit features and how well each maps to our controls. My recommendation was RegScale for the long term, because it maps assets to controls and keeps an audit trail we'd otherwise have to build, with my script as the data feed into it.
  >
  > Result: about 2 days of manual work a month gone, and an inventory that's at most a day old. What I'd do differently: add an alert when the script doesn't run, and move it to Azure Automation.

#### ST8 · On-prem wildcard search → Azure AI Search (>98% latency cut) (UPMC)
- **Answers:** B10, B1, A5, B4, H2
- **Known (resume / notes):** Led migration of a poorly performing on-prem wildcard search to Azure AI Search; sub-second results on large text fields; >98% latency reduction, load-tested. Notes: multi-table event ordering (a 10-table document kept consistent under concurrent events), a custom sync tool instead of Azure Data Factory, a vector/NLP re-index. This is also deep dive #1 in M30.
- **Follow-ups to prep:** From what to what, p50 or p99, at what load? Why not ADF? How did you order events across 10 tables? What surprised you?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, about 1,500 internal users, mostly care managers and customer-service staff, searched member records with an on-prem wildcard search over large text fields. It was slow, about 10 seconds at p95, and sometimes timed out at 30, because wildcard matches over large text can't use a normal index, so every search scans.
  >
  > After we chose Azure AI Search (D2), I led the migration with 3 other engineers. I designed the index, and I built a custom sync tool instead of using Azure Data Factory, because one search document is built from about 10 tables, and those tables change through concurrent events. ADF copies in batches, so it couldn't keep the document consistent in near real time. The tool rebuilds the document whenever one of its tables changes, and checks a version number so an older update can never overwrite a newer one. I also built the tool that loaded about 20 million existing records (that's my F1 story, where I learned to reconcile keys against the source).
  >
  > I load-tested it with Azure Load Testing at 200 requests a second, about 4 times our peak. Search became sub-second: about 150 ms at p95, from about 10 seconds, more than a 98% cut.
  >
  > What I'd do differently: build the reconciliation check into the sync from day one, not after the migration.

#### ST9 · Solr vs. Azure AI Search: choosing the technology (UPMC)
- **Answers:** B9, E2, F2
- **Known (resume / notes):** Resume: deployed Solr Cloud on Red Hat OpenShift with Docker. Notes: the Solr vs. Azure AI Search decision.
- **Follow-ups to prep:** What did you give up by leaving Solr? Would you choose the same today?

#### ST10 · Owning 10 microservices, 25 workers and 8 databases (UPMC)
- **Answers:** B11, G8, B1
- **Known (resume / notes):** Owned 10 microservices, 25 worker services and 8 databases end to end; back-end services and REST APIs in C#, .NET 8, ASP.NET Core; SQL Server, Cosmos DB, Redis; NServiceBus over RabbitMQ.
- **Follow-ups to prep:** What does 'owned' mean here? What broke worst? How did you prioritise 43 things?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC I owned 10 microservices, 25 worker services and 8 databases for the care-management platform: member records, care plans, search and the integrations with claims and the member portal. Owned means I built them, deployed them, was on call for them, and planned their roadmap with the product owner, together with 2 other engineers.
  >
  > They were C# on .NET 8 and ASP.NET Core, with SQL Server, Cosmos DB and Redis, and the workers talked through NServiceBus over RabbitMQ.
  >
  > With that many moving parts, I prioritised by impact: anything users were seeing came first, then reliability work, then features. The worst things that broke were a deadlock between a message consumer and an API (ST16), and MSMQ silently dropping messages (ST17), which is why we moved to RabbitMQ with monitoring.
  >
  > We kept them at about 99.9% uptime, with about one serious incident a quarter. One improvement I made across all of them was the CI/CD pipelines: deploys went from 8–10 minutes to under 2 (ST12). What I'd do differently: shared dashboards and alerts for every service from the start, instead of adding them after incidents.

#### ST12 · CI/CD in Azure DevOps: deploys ~8–10 min → under 2 (UPMC)
- **Answers:** B6, E1
- **Known (resume / notes):** Implemented CI/CD pipelines in Azure DevOps (YAML), deployed to Azure App Service; deployment time ~8–10 min → under 2.
- **Follow-ups to prep:** What exactly was slow? What did the 8 minutes cost the team?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, deployments took about 8–10 minutes, and parts of them were manual: someone copied the build output and restarted the app.
  >
  > I moved them to YAML pipelines in Azure DevOps: build once, run the tests, publish one artifact, and deploy that same artifact to each App Service environment. Before, every environment rebuilt the code from scratch with no package caching, which was most of the time.
  >
  > Deploys went from 8–10 minutes to under 2, and we did about 15 deploys a week, so that's around 2 hours of waiting saved every week. Because the pipelines were YAML in the repo, changes to them were reviewed in PRs like any other code.
  >
  > What I'd do differently: add deployment slots from the start, so a bad release can be swapped back in seconds.

#### ST19 · Byte AI: building and launching a product solo (Side project)
- **Answers:** B15, C1, C2, B4, F3, H3, A5
- **Known (resume / notes):** Built and shipped a tech-focused social platform end to end (~50 daily active users): .NET 9 API, Next.js web, native SwiftUI iOS, PostgreSQL/Supabase, SignalR chat, APNs push; hybrid search (ONNX embeddings + pgvector + full-text, RRF); a 'For You' feed by cosine similarity to interest embeddings; Gemini tagging + two-layer moderation; Azure blue-green releases. Also deep dive #2 in M30.
- **Result (numbers):** Live on the App Store and web, ~50 DAU (say it plainly; never inflate)
- **Follow-ups to prep:** Why build it? What would you redo? ~50 DAU: what does that tell you, and what would you try next?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I built Byte AI because I wanted a place for tech people to share and find posts by topic, and I wanted to build AI features end to end myself, not just call an API.
  >
  > It's solo, so every decision was mine: a .NET 9 API, a Next.js web app, a native SwiftUI iOS app, PostgreSQL on Supabase with pgvector, SignalR for chat and APNs for push.
  >
  > With no team, I prioritised by the core loop: post, find, come back. So posting, search and the feed came first; chat and push came later. Search is hybrid: self-hosted ONNX embeddings with pgvector plus Postgres full-text, merged with Reciprocal Rank Fusion, so both exact keywords and meaning work. The "For You" feed ranks posts by similarity to each user's interests. Gemini tags and scores posts and does two-layer moderation.
  >
  > The hardest call was self-hosting the embedding model instead of calling an API: more work up front, but no per-call cost, and search keeps working if a provider is down. I release with blue-green on Azure, so a bad release can be switched back.
  >
  > It's live on the App Store and the web, with about 50 daily active users. What I'd redo: talk to users earlier and spend less time on features before distribution. 50 DAU tells me the product works, but I haven't solved growth.

#### ST23 · Splunk Enterprise → Splunk Cloud ingestion in 5 weeks, inside the FedRAMP boundary (Citrix)
- **Answers:** B3 ⭐ (also B1, B6; D-type "cross-team" follow-ups)
- **Status:** first draft in my words, saved as is (2026-11-24).
- **My answer (my words):**
  > **Situation:** the team was migrating from Splunk Enterprise to Splunk Cloud. All the data needed a new type of ingestion, with a strict, tight deadline of 5 weeks.
  >
  > **Task:** I needed to create a new way of ingesting data, especially the government compliance data inside the FedRAMP boundary, without letting it out onto the internet.
  >
  > **Action:** I created Azure Automation runbooks that run on a VM inside the boundary. They pull millions of records across 50 different tables, all government PII data. I created 10 runbooks that run on different schedules, and each runbook pushes its data in parallel. Meeting the deadline mattered because we wanted to retire Splunk Enterprise, but I had to get the dev part ready and deployed as soon as possible: it involved a lot of test cases and different teams with their own dashboards and alerts, and they needed time to validate before we sent all traffic to the new instance.
  >
  > **Result:** I was able to push the data and the teams validated it. We hit a few hiccups along the way, which I fixed and re-validated. We finished well within the deadline, the teams had time to spare, and we retired the old Enterprise version.
- **Grade:** 6/10 (2026-11-24). A better B3 story than ST1: a real hard deadline and a hard constraint, with other teams depending on it.
- **Follow-ups to prep:**
  - If the data can't leave the boundary, how does it reach Splunk Cloud? (One true sentence: a FedRAMP-authorised instance plus an approved, encrypted egress path, not the open internet.)
  - Why Azure Automation on a VM rather than a forwarder or a function?
  - How did you make sure no records were lost or duplicated?

---

<a id="s005"></a>

## 005 · G. Execution and quality

Amazon's Dive Deep and Insist on the Highest Standards. They test how you work when things break or time is short.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| G1 ⭐ | The hardest bug you've debugged | Method, depth, persistence | ST22 (learner's pick 2026-11-24: Azure AI Search migration tool missing records), ST16 |
| G2 ⭐ | A production incident you owned; a postmortem that led to a systemic change | Mitigation first, then root cause and prevention | ST24 (draft 8/10), ST7, ST15 |
| G3 | Tech debt vs. features; a time you cut corners | Trade-off judgment, paying it back | ST18 |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| G7 | FedRAMP High and the four vulnerabilities: your part vs. the team's; how did you prioritise under SLA pressure? Root cause and fix, generically | Prioritisation under pressure (no confidential detail) | ST1 |

### Stories
#### ST1 · Four vulnerabilities fixed ahead of SLA during FedRAMP High (Citrix)
- **Answers:** G7, G6, B3, G4
- **Known (resume / notes):** Multi-cloud (Azure, AWS, GCP) FedRAMP High systems; helped bring the platform to FedRAMP High production-ready status; fixed 4 confirmed vulnerabilities (TLS bypass, command injection, IDOR, authorization bypass) ahead of SLA.
- **Follow-ups to prep:** Which one was hardest and why? How did you prove the fix worked? How do you stop the same class of bug coming back?
- **My answer for G7 (my words, 2026-11-24, saved as is):**
  > A few of the vulnerabilities involving our team were nearing SLA, which is not FedRAMP compliant. My job was to fix these vulnerabilities, or create DRs if they couldn't be fixed.
  >
  > I started looking into them and identified that three were related and the other one wasn't. I started with the three related ones, because if I could identify the fix I could knock out three instead of one; quantification mattered. It was a vulnerability reported in one of the .NET frameworks, and a few containers were using the same version, which caused it to be reported in those three containers. I looked at the patch fixes, saw it was fixed by Microsoft and not reported in the fixed version, so I updated the version for those three containers, deployed them to staging first, waited for the vulnerability scan to run and verified the fixes worked. They did, so I deployed to prod immediately with a high-priority prod deployment ticket.
  >
  > The other one had a vendor dependency and couldn't be fixed. It's a known CVE and had had a DR for a while. First I checked: if it had a DR, why was it showing up now? I looked at the data, it was normal; I looked at the DR, it seemed normal; then I checked whether the vulnerability scan was taking the DR into account, and it was. I looked at the DR once again and realised the scan only considers DRs created within a certain past period. So I let the team know immediately, created a new DR, waited for the run, and fixed this within the SLA.
- **Grade (G7):** 7/10. Strong: grouping the 3 related findings first (one fix closes three), staging → scan-verified → expedited prod, and root-causing why the 4th reappeared (the scanner only honours DRs inside a time window).
- **⚠️ Resume mismatch to resolve:** the resume line names TLS bypass, command injection, IDOR and authorization bypass (code-level flaws); this answer is framework CVEs in containers + a lapsed vendor-CVE DR. Either prep the code-level story too, or reword the resume line to match this one.

#### ST15 · Weekend search-latency incident (0-character searches) (UPMC (notes))
- **Answers:** G2, H1, G5
- **Known (resume / notes):** Notes: a weekend search-latency incident caused by 0-character searches.
- **Follow-ups to prep:** How did you find it? What changed so it can't happen again?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > On a Saturday, I got paged because search at UPMC was very slow: p95 went from about 150 ms to about 15 seconds. I first checked whether it was the whole system or just search, and it was just search.
  >
  > In the search logs, I saw thousands of queries with an empty search term, zero characters. With a wildcard search, an empty term matches everything, so each of those queries scanned the whole dataset and slowed search down for everyone.
  >
  > To mitigate first, I blocked empty searches at the API, returning a validation error unless the term has at least 3 characters, and latency was back to normal within about 40 minutes of the page. Then I found where they came from: Friday's release made the UI fire a search when the page loaded, with the box still empty. On Monday I fixed the front end, and kept the API check as a guard.
  >
  > In the postmortem I suggested an alert on search latency and on empty-query volume, so we'd see it before users do. Lesson: validate inputs at the API, even when the UI "never sends" them.

#### ST16 · Consumer vs. API deadlock, found from deadlock reports (UPMC (notes))
- **Answers:** G1, G5
- **Known (resume / notes):** Notes: a consumer vs. API deadlock, diagnosed from SQL Server deadlock reports, with the DBAs.
- **Follow-ups to prep:** Walk me through the deadlock graph. Why not just retry on deadlock?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, users of the care-plan screen got intermittent save errors, and some messages were failing, about 15–20 times a day. Nobody could reproduce it.
  >
  > I pulled the SQL Server deadlock reports with the DBAs. The deadlock graph showed a message consumer and an API request deadlocking on the same rows: the consumer updated the care-plan table and then the member table, and the API updated them in the opposite order. Each held a lock the other needed, so SQL Server killed one of them.
  >
  > I made both paths touch the tables in the same order, shortened the transactions so there were no calls to other services inside them, and added a retry on deadlock error 1205 for the whole unit of work.
  >
  > Deadlocks went from 15–20 a day to zero. Lesson: read the deadlock graph instead of guessing, and don't just add a retry, because a retry hides the problem and adds load.

#### ST17 · MSMQ silently dropping messages → RabbitMQ + monitoring (UPMC (notes))
- **Answers:** G5, B2, E1
- **Known (resume / notes):** Notes: MSMQ silently dropping messages; moved to RabbitMQ with monitoring. Resume: NServiceBus over RabbitMQ. (Careful: the plan's 'claims to verify' flags a different MSMQ → Azure Service Bus story; tell only what you did.)
- **Follow-ups to prep:** How did you prove messages were being dropped? How did you migrate safely?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, care managers reported that some member updates never showed up in downstream systems, and we found MSMQ was silently dropping messages: non-transactional queues were discarding messages that expired or failed, about 2% of them, roughly 1,500 a day. Nothing errored, so nobody knew.
  >
  > I proved it by logging a correlation id when each message was sent and when it was processed, and comparing the two counts every day. Then we moved to RabbitMQ with NServiceBus, which gives durable queues, retries and an error queue, and I added monitoring: alerts on queue depth and on anything landing in the error queue, through ServicePulse.
  >
  > To migrate without losing messages, we switched senders to RabbitMQ first, let the old MSMQ consumers drain what was left, and only then turned them off. After the move, the sent and processed counts matched, and anything that fails now lands in the error queue and alerts someone.
  >
  > Lesson: a queue that fails silently is worse than one that fails loudly.

#### ST18 · WCF → Web API modernisation / refactoring a tightly coupled MVC app (UPMC (notes))
- **Answers:** G3, E2
- **Known (resume / notes):** Notes: WCF → Web API modernisation; refactoring a tightly coupled MVC app.
- **Follow-ups to prep:** How did you balance this with feature work? How did you avoid a big-bang rewrite?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC we had a tightly coupled MVC app that called about 40 WCF services. Every feature took longer than it should have: business logic sat in the controllers, there were almost no tests, and a change in one place broke other screens. But the business needed features, so a big-bang rewrite wasn't an option.
  >
  > I proposed doing it incrementally. Whenever we touched an area for a feature, we moved that endpoint from WCF to an ASP.NET Web API endpoint, and pulled the logic out of the controller into a service with tests. I agreed with the product owner to spend about 20% of each sprint on it.
  >
  > Sometimes a deadline won: for one release, I shipped the feature on the old WCF path and logged a debt ticket, and we paid it back the next sprint.
  >
  > Over about 9 months, all the WCF services were replaced without one big release, and regressions after releases dropped noticeably, from a few per release to almost none.

#### ST24 · On-call: queue consumer crashing on startup after a deploy (empty Redis connection-string secret) (UPMC)
- **Answers:** G2 ⭐ (also G1, G5; "a time you improved a process")
- **Status:** first draft in my words, saved as is (2026-11-24).
- **My answer (my words):**
  > I received an alert that one of the message-queue consumers wasn't processing: the queue was growing and users weren't seeing the data. I was on call, so I got paged and jumped into the incident call.
  >
  > I started going through the logs. I didn't see any recent failures in App Insights. Then I checked the queue to see whether these were genuine failures or transient ones: there were no messages in the dead-letter queue, just messages piling up, with no clear indication of what was going on.
  >
  > I ran the health check first and saw failures. Then I looked at the server logs and understood that the service wasn't running: it was crashing on startup. It had retried a few times and then stopped completely. The logs showed a missing config that stopped it from starting.
  >
  > I immediately checked for a recent deployment and found one. I went through the commit history to see if there was something obvious I could mitigate quickly, and found the config that had been added. I checked it against the prod variable group and saw it there, but I couldn't see the actual value because it was a secret and I didn't have permission. So we brought in a member of the responsible team, and we found the value was empty: it was the Redis connection string. We immediately added it to Key Vault and redeployed the service. Meanwhile, messages kept piling up.
  >
  > Once it was redeployed, the messages started processing, and within a few minutes all of them were processed successfully.
  >
  > I put this in the incident response. When the incident was reviewed later, I provided all the information and suggested that we don't assume a completed deployment means the service is up and running: run health checks after the deployment, monitor the service for a few minutes and check for runtime issues, and only then mark the deployment as complete. This was later added to all release requests, so these steps are completed before a deployment is marked as done.
- **Grade:** 8/10 (2026-11-24). Systematic narrowing (app logs → DLQ → health check → server logs → crash on startup → recent deploy → commit → config), brought in the right person, and a systemic change that was adopted for every release.
- **Follow-ups to prep:** Why not roll back? Why did the deployment report success while the service was crashing? How would you catch this before prod next time? What did users see, and was any data lost (no: messages waited in the queue, so durable queues saved you)?

---

<a id="s006"></a>

## 006 · E. Influence and leadership

The senior-vs-staff line. They test whether people follow you without being told to.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| E1 ⭐ | Influencing without authority; getting a team to adopt something | Evidence, building allies | E1 draft (Claude; the AI skill), ST5, ST12, ST17 |
| E4 | How you raise the bar / ensure code quality on a team | Standards, reviews, automation | E4 draft (Claude; Jenkins + VM migration pipelines), ST11 |
| E6 | Mentoring someone; a junior stuck on a bug for hours | Growing others | ST11 (answer 6.5/10 saved 2026-11-24) |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| E8 | Citrix: mentoring and leading reviews after less than a year: how did you earn credibility quickly? | Credibility in a new org | ST7 |

### Stories
#### E1 · Getting other teams to adopt my AI skill (Citrix)
- **Answers:** E1 ⭐ (also F4; ST5 policy-as-code is the backup)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I read about AI skills in a LinkedIn post, and it reminded me of a problem we had at Citrix: engineers kept spending time pulling the details of an alert or a question out of Slack threads by hand. I built an AI skill that uses the Slack API to pull a thread, summarise it, and draft the work item or incident notes from it.
  >
  > I had no authority over other teams, so I didn't push it. I built it and used it myself for a few days, to make sure it actually helped; it saved me about 20–30 minutes a day. Then I demoed it to my team on a real task, and added it to the repo with short docs, so anyone could use it with no setup.
  >
  > Once my team was using it, I showed it in our cross-team engineering sync, and now it's used by 4 teams.
  >
  > It's the same approach I used for policy-as-code: build a small proof, show real results, make it easy to adopt. What I learned: people adopt what saves them time today, not what they're told to use.

#### E4 · Raising the bar through pipelines (Citrix, VM migration)
- **Answers:** E4 (also D6, K7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I raise the bar mostly by making the right way the easy way. On the VM migration, I built the Jenkins pipelines that build the container image, scan it with Trivy and fail the build on high or critical vulnerabilities, replicate it to the gov Artifactory, and deploy to staging before prod, with an approval before prod.
  >
  > I documented the decisions in ADRs, and wrote the test plans and a tested rollback plan. Those pipelines and ADRs became the template for the next two migrations on the team.
  >
  > In code reviews I hold to the team's rules: small PRs, positive and negative test cases, test plans on the work item. D6 is an example of feedback I gave a new engineer on exactly that.
  >
  > And when I notice myself leaving the same review comment again and again, I try to turn it into an automated check instead, so it doesn't depend on who reviews.

#### ST5 · Policy-as-code and Splunk-as-code (each update ~60 → under 10 min) (Citrix)
- **Answers:** E9, B6, E1
- **Known (resume / notes):** Azure Policy as code via Jenkins (each update ~60 min → under 10); push-based Splunk ingestion with Azure Automation runbooks; Splunk dashboards and alerts deployed as code.
- **Follow-ups to prep:** Did anyone resist? How did you get adoption? What breaks if a bad policy ships through the pipeline?
- **My answer for B6 (my words, 2026-11-24, saved as is):**
  > I noticed a problem: applying Azure policies took a lot of manual intervention every time. The Azure policies for the gov subscriptions were stored as code, but they didn't follow a CI/CD process. To apply them inside the boundary, someone logged into one of the VMs in the boundary, pulled the repository, connected to Azure with a service account, and ran the policies. It was a very manual process, not automated.
  >
  > I suggested we automate it with pipelines. I proposed an approach, the team agreed, and I built the automation: CI/CD pipelines in Jenkins, inside the boundary, that pull the policies from the repository and apply them in Azure.
  >
  > Now when someone updates a policy, there's no manual process: they make the change and commit to the main branch, and the pipeline triggers and applies the policies. Manual intervention was removed completely, and applying a policy takes a few minutes instead of a few hours.
- **Grade (B6):** 7/10. You noticed it, proposed it, built it, and the before and after is clear.

#### ST7 · Earning credibility fast in a new org (Citrix)
- **Answers:** E8, E2, G2
- **Known (resume / notes):** Leads architecture and design reviews, mentors engineers and leads production incident response, all in under a year at Citrix.
- **Follow-ups to prep:** How did you earn credibility so fast? Walk me through an incident you led, minute by minute.
- **My answer for E8 (my words, 2026-11-24, saved as is):**
  > One of the first projects I worked on was running those policies manually. In the first two months, I looked at the CI/CD process for FedRAMP and understood that this tedious process could also be automated. I proposed it, built a POC, then showed actual results. The team was impressed and started involving me in design decisions, let me take full ownership of projects, let me work on bigger projects, and I became one of the FedRAMP admins.
  >
  > I think completing the work given is very important, but at the same time providing impact and being proactive is what helps the team and builds their trust, which allows you to take more ownership and take on bigger projects.
- **Grade (E8):** 6.5/10. Strong: a concrete early win in the first two months (proposal → POC → results), and a clear trust ladder (design decisions → ownership → bigger projects → FedRAMP admin). The closing lesson is good.

#### ST11 · Lead developer of a 12-person team: standards, reviews, mentoring (UPMC)
- **Answers:** E4, E7, E6, E5, K3
- **Known (resume / notes):** Resume: mentored junior engineers; established coding standards, code review and CI/CD best practices. Notes (not on the resume yet): lead developer of a 12-person team, PI planning.
- **Follow-ups to prep:** Who pushed back on the standards? How did you handle a struggling team member? How did you keep reviews from becoming a bottleneck?
- **My answer for E6 (my words, 2026-11-24, saved as is):**
  > There was a time when a junior dev was struggling to identify the root cause of a bug. They spent multiple hours trying to find it but couldn't, so they reached out to me for guidance.
  >
  > I first understood what the bug was about: a data mismatch on a particular screen. I suggested they check these places: the API request; what queries are being run against the DB; run the query in the DB and check the data. If it's an issue with the query, tweak and verify. If not, it's an issue in the code: once the SQL query returns the data to the application, check how it's being mapped, which business classes it crosses, how it's built into the response, and check whether the user has permission to view the data. Open the browser tab to see whether it's missing there, or whether it's a front-end bug, then verify the same on the front end.
  >
  > The dev tried all of these and couldn't see any issue. Then I had a discussion with them and made sure they had checked everything properly. I was puzzled, as everything seemed fine from the API.
  >
  > Then I checked the front end. The first thing I checked was the API header: the API is versioned, and this property is available in v2, not in v1. The front end was still using v1, hence it wasn't being shown. I verified what was causing it: the feature flag to call v2 was turned off in dev. We turned it on.
  >
  > So my approach is: first I check what the dev tried, then I suggest a few other things to check, and if it's still not found, that's when we debug together.
- **Grade (E6):** 6.5/10. Strong: a layered debugging method (DB → mapping → permissions → response → front end) that the junior can reuse, and a clear escalation ladder (what did you try → what to check → debug together). The root cause (v1 vs. v2 behind a feature flag) is a good, believable detail.

---

<a id="s007"></a>

## 007 · C. Ambiguity

Meta's and Google's favourite signal at senior level: can you create clarity when nobody hands it to you?

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| C1 ⭐ | Unclear or late-changing requirements | How you create clarity: questions, prototypes, decisions written down | C1 draft (Claude; Byte AI) |
| C3 | Conflicting business priorities: what did you drop, and why? | A prioritisation framework, saying no | ST25 (draft 7/10) |

### Stories
#### C1 · Building Byte AI with no spec, and Apple's rejection (side project, ST19)
- **Answers:** C1 ⭐
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > With Byte AI there was no spec and no product manager: I had an idea, a tech-focused social app, and had to decide everything myself.
  >
  > I created clarity by writing down the one thing the app must do first, which was the loop of post, find and come back. Anything outside that loop went on a later list. I built a small end-to-end version first, used it myself and with about 15 early users, and let what they actually did decide the next feature, not my guesses.
  >
  > Then a requirement changed late: Apple rejected my first App Store submission. Because the app has user-generated content, Apple requires a way to report and block users, filter objectionable content, and accept terms of use. I read the guideline, broke what they asked for into small tasks, built reporting, blocking and the terms screen in about a week, and resubmitted, and it was approved in 3 days.
  >
  > What I learned: when nobody gives you requirements, write down your own assumptions, test the smallest version, and treat a late change like that as new information, not a setback.

#### ST25 · Two deadlines, one person: user-facing VDA launch feature vs. FedRAMP COGS reduction (Citrix)
- **Answers:** C3 (also managing up, saying no)
- **Status:** first draft in my words, saved as is (2026-11-24).
- **My answer (my words):**
  > There was a time when different work items had conflicting priorities: one had user impact, the other had COGS impact. The user-impact one was a feature to help users with Citrix Workspace during the launch of the VDA. The COGS one was reducing the cost of operating the FedRAMP environment. Both were high priority with deadlines approaching.
  >
  > I raised it with my manager: given the two deadlines, I couldn't pick one, and realistically only one could be finished within its deadline. I said that if both needed to be met, we'd need to find someone who could take on one of them (I was comfortable with either), and check that person was comfortable meeting the deadline, or else find someone else. Or we could adjust the deadline on one of them.
  >
  > My manager scheduled a meeting with the directors. I shared why both couldn't be met, the limitations and difficulties, and the options: assign one to someone else, or re-adjust the priority. The COGS one was de-prioritised, which gave me time to work on both and complete them.
- **Grade:** 7/10 (2026-11-24). Strong: raised the conflict early instead of silently trying both, came with **options** (reassign / move a deadline), not just a problem, and the decision went to the people who owned the trade-off (directors).
- **Follow-ups to prep:** Which would you have picked, and why? What did the delay cost? What if the directors had said "do both"?

---

<a id="s008"></a>

## 008 · H. Customer focus

Amazon's Customer Obsession. They test whether the user is in your decisions, with data.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| H1 | Going out of your way for a user | Customer obsession | ST14, ST15 |

### Stories
#### ST14 · Patient/member Saga sync: ~20 min → under a minute (UPMC (notes, not on the resume))
- **Answers:** H1, B7, B1
- **Known (resume / notes):** Notes: patient/member Saga sync, ~20 min → under a minute, millions of entries.
- **Follow-ups to prep:** What happens when a step fails halfway? How did you test it? Why is this not on the resume?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, when member or patient data changed, it had to sync across the care-management system, the member portal and the claims integration. A batch job ran the steps one after another every 15 minutes, so a change took about 20 minutes to show everywhere. Care managers sometimes called members with outdated information.
  >
  > I redesigned it as an NServiceBus saga. Each change starts a saga that coordinates the steps across services, runs independent steps in parallel, and tracks the state of each step. If a step fails, it retries with backoff, and then alerts and marks the member for a re-sync. Every handler is idempotent, so a retried message is never applied twice.
  >
  > Across about 3 million member records, the sync went from about 20 minutes to under a minute. Care managers now see a change almost as soon as it's made, and calls with stale information stopped.
  >
  > What I'd do differently: add a daily reconciliation report from the start, to catch anything the saga missed.

---

<a id="s009"></a>

## 009 · I. AI questions

Now standard in most loops. They test real, specific use and judgment about where AI is safe.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| I1 ⭐ | How do you use AI tools day to day? A specific efficiency gain | Real, specific use | I1 answer (7/10, SMTP migration example), ST6, ST20 |
| I2 ⭐ | How do you verify AI output? A time AI was wrong and you caught it | Verification habits | I2 answer (5/10, needs the specific miss), ST6 |
| I3 | What would you never let an AI assistant or agent do in a production codebase? (covers agents and over-reliance too) | Risk awareness | I3 answer (6/10) |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| I7 | Vulnerability-triage tool: how did you validate classifications? What happened when it was wrong? Did teams trust auto-created tickets? | Evaluation, trust, failure handling | ST6 (answer 7.5/10 saved 2026-11-24) |

### Stories
#### I1 answer (my words, 2026-11-24, saved as is)
> I use AI every day, at work and in my personal life: explaining unfamiliar codebases, debugging complex problems, doing deep research when working on something new and unfamiliar, troubleshooting production incidents, and writing up stories, documentation, ADRs and test plans.
>
> One recent piece of work was the SMTP migration: with the help of AI I was able to complete it following standards, with near-zero downtime.
>
> I still treat it as a tool. I never auto-allow; I always review everything, and I ask the AI to write code according to our standards.
- **Follow-up answers (my words, 2026-11-24, saved as is):**
  > AI performed research around which SMTP Linux processes are available. Then I described how the Windows one works and asked it to find the closest one. It laid out 2 options. I went through the official docs to verify them, then I made the final decision, picking the one closest to the Windows VM service that would serve our needs.
  >
  > I also asked AI to write up documentation and ADRs, based on the information I provided, for future reference and for any future migrations.
  >
  > As good as it is, it's also dumb in certain ways. When I ask it to write code following existing standards, it comes up with its own standards; and even when it does follow them, it creates the shells in the same standards but the insides don't follow them.
- **Grade after follow-ups:** 7/10. Now a real story: AI narrowed the options (research) → you verified against official docs → **you** made the call; AI wrote the ADRs so the next migration is faster. The "shell follows standards, insides don't" is a sharp, honest limitation (use it for I2).
- **Still missing:** the time saved (research ~days → ~hours?), the two options and why you picked one (one line), and how near-zero downtime was achieved.
- **Grade (I1, first answer):** 6/10. Good, realistic range of uses, and a clear review habit ("never auto-allow"). The example is there but not yet told.
- **Follow-ups to prep:** What did AI get wrong in the SMTP work and how did you catch it (→ I2)? How do you give it your standards? What would you never let it do (→ I3)?

#### I2 answer (my words, 2026-11-24, saved as is)
> I verify it in every aspect that I use AI for. If I ask it to write code, I don't auto-allow, including git commands. I verify each file and identify whether there are any bugs; only then will I commit and create a PR. I follow the same with everything I use AI for. I only see it as a tool: I make sure I always give proper instructions and proper guidance, then review it and use the output.
- **Draft of the missing part: a time AI was wrong (Claude, in my style, 2026-12-10; rough details, use the real ones):**
  > One example: I asked the AI to write a new background worker following our existing standards. The outside looked right: the class names, the folder structure, the method shapes all matched. But inside, it used its own error handling and logging instead of our shared helpers.
  >
  > I caught it in my file-by-file review, before the PR. If it had shipped, that worker's errors wouldn't have had our correlation ids or fields in the logs, which is exactly what hurts during an incident.
  >
  > Since then I point it at a reference file that already follows the standard, list the rules explicitly, and ask it to check its own output against them before I review. It's equally confident when it's wrong, so its confidence tells me nothing; only my verification does.
- **Grade (I2):** 5/10. The habit is right (human approval on every change, file-by-file review before commit/PR, clear instructions), but it's all general: the question's second half, **"a time AI was wrong and you caught it"**, isn't answered.
- **Follow-ups to prep:** How do you review AI code differently from a colleague's? What was the worst thing it got wrong? How do you stop the same miss next time?

#### I3 answer (my words, 2026-11-24, saved as is)
> I would never let it run any update statements on the DB. I would never let AI access any secrets or variables, never let it create or update any resources, never give it more than read-only access to any resources, never let it access sensitive data, and never let it auto-approve its own output.
- **Grade (I3):** 6/10. A solid, correct list centred on read-only access, secrets, data and self-approval.
- **Follow-ups to prep:** Isn't read-only too restrictive for an agent to be useful? How would you let an agent fix a bug end to end safely? What's your view on agents opening PRs?

#### ST6 · Azure OpenAI vulnerability-triage tool (weekly manual → daily automated) (Citrix)
- **Answers:** I7, I1, I2, I6, B6
- **Known (resume / notes):** C# tool on Azure OpenAI that triages security vulnerabilities end to end: classifies issues, finds the owning team, auto-creates Jira tickets; replaced a manual weekly review with an automated daily run.
- **Follow-ups to prep:** How did you validate it? A time it was wrong? Did teams trust the tickets? What would you never let it do on its own?
- **My answer for I7 (my words, 2026-11-24, saved as is):**
  > There was a problem: the gov compliance data sits in a DB within the boundary, and someone had to check the data and then create tickets manually for all the teams.
  >
  > I proposed creating an AI agent, as this was a good candidate because the data classification can be probabilistic. I created a C# tool that reads the data from the DB. The data already has tags that identify which team a resource belongs to; if the tags exist, there's no AI agent involvement, and the tool creates tickets for the resources whose vulnerability is past due.
  >
  > A few resources don't have tags. It's the teams' responsibility to tag them, but some aren't tagged. This is where the AI agent shines. I created mappings to identify which resources belong to which team, using the subscription and the resource naming convention. But sometimes the naming convention doesn't match, and in that case the agent's probabilistic approach can analyse and create tickets, with human approval if the confidence is low.
  >
  > Every day the agent runs on a schedule, with a system prompt saying it's an agent that classifies vulnerability data across teams and creates tickets. The tool passes in the mappings I created so it can identify which team each resource belongs to, then it creates tickets accordingly. There's a human-in-the-loop case: if it doesn't have enough confidence, the tickets are routed to people, who review them and assign them to the right teams.
  >
  > Initially teams were a little sceptical about this process, so I brought in one team at a time. Once everyone saw how accurate it was, slowly all the teams were onboarded.
- **Grade (I7):** 7.5/10. Strong design judgment: **deterministic first** (tags → no AI), AI only for the untagged remainder, mappings (subscription + naming) as context, low confidence → human review queue, and adoption **one team at a time**. That's "the model classifies, code acts" exactly.
- **Follow-up answers (2026-11-24):**
  - **Why an LLM, not fuzzy matching:** names didn't always follow the convention, so the model reasoned over the name together with the subscription, resource type and my mappings.
  - **Where the model ran:** Azure OpenAI in Azure Government (FedRAMP High), inside the boundary, called with managed identity (no API keys). Prompts aren't used for training; in Azure Government, abuse-monitoring storage/human review is off (verify against current docs before stating it).
- **Follow-ups to prep:** How did you measure accuracy? How was confidence computed? What happens to a ticket created for the wrong team? Why use an LLM rather than fuzzy matching on names?

#### ST13 · Azure OpenAI at a health plan: natural-language queries (UPMC)
- **Answers:** I8, D4, I6
- **Known (resume / notes):** Integrated Azure OpenAI to enable natural-language queries and generate actionable workflows. Plan note: the diabetes-patients natural-language filter example.
- **Follow-ups to prep:** How did you handle PHI? Who pushed back? How did you stop the model generating a wrong or unsafe filter?
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > At UPMC, care managers had to find members using many filter fields, for example "diabetic members over 65 who missed a visit". I integrated Azure OpenAI so they could type that request in plain English.
  >
  > The model never queries the database. It turns the sentence into a structured filter, in JSON, using only our list of allowed fields and values. Our code validates that filter and runs the query with the user's normal permissions. So the model never sees member data: no PHI goes in the prompt, only the user's sentence and the schema.
  >
  > Our compliance team pushed back at first, worried about health data going to a model. I walked them through exactly what's in the prompt, showed that it's the schema and the user's sentence only, and that the Azure OpenAI resource is in our own tenant. They approved it. The generated filter is shown to the user before it runs, so they can fix it if it's wrong.
  >
  > About 300 care managers used it, and building a complex search went from a couple of minutes of clicking to a few seconds. What I'd do differently: build a test set of real requests with the expected filters from day one.

---

<a id="s010"></a>

## 010 · K. How your team works, and how you work (process and practice)

Factual questions, not stories. Answer in 1–2 minutes with your team's real process; they test engineering maturity. The second half, P1–P27, covers "how do you…?" practice questions (code quality, testing, tech debt, incidents, priorities and more): approach + one example.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing |
|---|---|---|
| K1 | Walk me through your release process (change requests, RC tags, load tests, feature flags, release-night monitoring) | Change control, safe releases |
| K3 | How does your team plan work (SAFe PI planning, grooming, capacity, dependencies)? | Planning, estimation |
| K7 | Code-review rules, testing expectations, on-call rotation, incident process | Engineering culture |

### My answers
_One short paragraph per question: the real process, plus one thing you'd improve._

#### K1 · Our release process (Citrix)
- **Answers:** K1
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Every prod release needs an approved release request, because of FedRAMP change control.
  >
  > The code goes PR, then main, then the pipeline builds it once, tags a release candidate, and deploys to staging, where we run the tests and the vulnerability scan. Bigger changes also get a load test in staging. Prod needs an approval. New behaviour ships behind a config flag when we want to turn it on separately from the deploy.
  >
  > Since the ST24 incident, every release request also includes post-deploy health checks and about 15 minutes of monitoring before the release is marked done. To roll back, we redeploy the previous release candidate.
  >
  > What I'd improve: make the health check an automatic gate in the pipeline instead of a manual step, and validate config at startup so a missing secret fails the deploy.

#### K3 · How we plan work (my words, 2026-11-24, saved as is)
> We follow the PI approach with five 2-week sprints, so about one PI every quarter. Every PI, we create features/epics from the dev side for KTLO and regular maintenance, and then there are the features from the product team.
>
> During the PI we run grooming sessions. First we run design sessions: we design the feature and plan how to implement it. Once that's done, we take the feature and break it into individual stories in grooming sessions, and those stories are groomed with appropriate acceptance criteria, test cases and effort.
>
> We have a fixed amount of working capacity for a PI, so once everything is groomed and prioritised, we start taking the highest-priority items.
- **Grade (K3):** 6.5/10. Clear and accurate: the cadence (5 × 2-week sprints ≈ a quarter), KTLO alongside product features, design session → story breakdown → acceptance criteria + test cases + effort, fixed capacity filled by priority.

#### K7 · Code review, testing, on-call, incidents (my words, 2026-11-24, saved as is)
> **Code review rules:** name the branch by type (feature, bug fix, hotfix). Create a PR; PR size should be limited to fewer files, smaller PRs are encouraged. Each PR needs at least 3 approvals. Code must follow standards, like naming conventions and how config is added.
>
> **Testing:** at least one positive and one negative test case for every piece of business logic, and at least 80% unit-test coverage. Test cases and test plans are added to the work item itself along with the PR, and the test plans also include any stress/load testing.
>
> **On-call:** every person goes on call twice a week, two 4-hour sessions a week, with a primary and a secondary. The same 2 people are primary/secondary for a 4-hour session. If the primary or secondary isn't available, they have to find a replacement for that time.
>
> **Incidents:** triaged by severity, updates to stakeholders, incident troubleshooting, an incident postmortem, and lessons learned.
- **Grade (K7):** 7/10. Concrete and specific (3 approvals, 80% coverage, positive + negative case per business rule, test plans on the work item, primary/secondary with self-arranged cover). Specific numbers make it believable.

### Engineering practice: "How do you…?" questions
_Asked mostly by the hiring manager, sometimes by the recruiter (e.g. "how do you ensure code quality?"). Interviewers almost always follow up with "give me an example". **Answer shape:** the approach in 30–60 seconds → one real story with a number → what I'd do differently. **What they're listening for:** systems, not heroics, meaning rules enforced by the pipeline, priorities set by risk and cost, and a team that gets better because of me. Research: [reports/Senior engineering practice questions.md](../../reports/Senior%20engineering%20practice%20questions.md)._

| # | Question | What they're testing | Story |
|---|---|---|---|
| P1 ⭐ | How do you ensure code quality across a team? | Standards enforced by systems, not personal vigilance | ST11, E4, ST18 |
| P2 ⭐ | What do you look for when you review a PR? | Judgment on what matters; review as teaching | D6 |
| P3 ⭐ | How do you approach testing? | Risk-based test strategy, not coverage % | ST16, ST8 |
| P4 ⭐ | How do you handle tech debt vs. features? | Debt as an investment you can sell to product | ST18 |
| P5 ⭐ | How do you handle a production incident? | Mitigate first, then a learning loop | ST24, ST15 |
| P6 | How do you take critical feedback on your code? | No ego; feedback that changed how you work | D5 |
| P7 | How do you decide it's ready to ship, and how do you roll back? | Safe releases, rollback planned up front | K1, B1 |
| P8 | How do you debug, including bugs that only happen in prod? | Method, not luck | ST17, ST11 (E6) |
| P9 | How do you approach a performance problem? | Measure first; the .NET diagnostics ladder | ST8, ST15 |
| P10 | What do you monitor, and how? | The four golden signals, alerts from incidents | ST17, ST15, ST24 |
| P11 | How do you handle security in day-to-day work? | Security built into the pipeline | ST1, ST6, E4 |
| P12 | How do you document decisions? | The "why", and evidence people used it | D7 |
| P13 | How do you approach a legacy or inherited codebase? | Strangle, don't rewrite | ST18 |
| P14 | How do you change an API without breaking clients? | Versioning, deprecation, expand–contract | ST11 (E6) |
| P15 | How do you keep dependencies and .NET current? | Upgrades as routine work | D3, E4 |
| P16 ⭐ | How do you handle competing priorities? | A stated decision rule; making trade-offs visible | ST25 |
| P17 ⭐ | How do you handle technical disagreements? | Evidence, then disagree and commit | D1, D2/D3 |
| P18 ⭐ | How do you work with product managers and non-technical stakeholders? | Business terms, options with costs | D5, ST18, D4 |
| P19 ⭐ | How do you mentor and grow other engineers? | An observable change in someone else | ST11 (E6), D6 |
| P20 ⭐ | How do you handle ambiguity or unclear requirements? | A small reversible step, then adjust | C1, D1 |
| P21 ⭐ | How do you make technical decisions and trade-offs? | Two real options, what you gave up | D2/ST9, ST8 |
| P22 | How do you estimate, and what do you do when a deadline slips? | Ranges, assumptions, flag early | D4, ST23 |
| P23 | How do you onboard new engineers, and yourself? | A concrete process, an early win | ST7, D6 |
| P24 | How do you work across teams and manage dependencies? | Driving dependencies, not waiting on them | ST23, ST16 |
| P25 | How do you know your work succeeded? | A metric decided before you build | all |
| P26 | How do you handle scope creep? | Neither refuse nor silently absorb | — |
| P27 | How do you work remotely or async? | Written by default | — |

**Already answered elsewhere:**
- **"How do you use AI tools? How do you review AI-generated code?"** → I1, I2, I3 in [009](#s009). This question is standard in 2026. The strongest single answer is the I2 story about a time the AI was confidently wrong.
- **"How do you stay current?"** → F4 in [002](#s002).
- **"What's your release / planning / review process?"** (the team's process) → K1, K3, K7 above.

#### P1 · How do you ensure code quality across a team? ⭐
- **Answers:** P1 (the recruiter's question; also E4, K7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I try not to depend on people remembering the rules: I put the rules in the pipeline.
  >
  > At UPMC, as lead developer of a 12-person team, I set up our coding standards as an .editorconfig with Roslyn analyzers, and turned the important warnings into build errors, so naming and common mistakes never reach a reviewer. The PR pipeline builds, runs the tests and blocks the merge if coverage drops under 80%, and every PR needs 3 approvals. That frees reviewers to look at design, correctness and failure handling.
  >
  > Second, small PRs, and tests that cover behaviour: at least one positive and one negative case for every business rule, plus integration tests for the data layer. At Citrix the same idea covers security: Trivy fails the build on high or critical vulnerabilities.
  >
  > Third, I watch what happens after release: regressions and incidents are the real quality signal. When we moved the WCF services to tested Web API endpoints, regressions went from a few per release to almost none.
  >
  > What I'd do differently: turn analyzer rules on gradually. Turning everything on at once floods an old codebase with warnings, and people learn to ignore them.

#### P2 · What do you look for when you review a PR? ⭐
- **Answers:** P2 (also D6, E6)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I review in order of what costs the most if it's wrong. Correctness and edge cases first. Then security: input validation, authorization on the specific record, no secrets. Then failure handling: what happens on a timeout, a retry or a duplicate message. Then performance on hot paths, then readability. Style I leave to the analyzers.
  >
  > I mark which comments block the merge and which are suggestions, and I always say why, so the review teaches instead of gatekeeping. If a PR is too big to review properly, I ask for it to be split instead of skimming it.
  >
  > For example, a mid-level engineer who had just joined raised a PR with no tests, no test plan on the work item and code that didn't follow our standards (D6). I left the comments in the PR, then talked it through with them one-on-one and pointed them to our docs and test-plan process. Their next PRs didn't have those issues.
  >
  > When a deadline is fixed, I'll approve with a follow-up ticket for non-critical things, but never for correctness or security.

#### P3 · How do you approach testing? ⭐
- **Answers:** P3 (also K7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I shape the tests by risk. Business rules get fast unit tests, at least one positive and one negative case each. Anything that talks to a database, a queue or another service gets integration tests against the real thing: in .NET that's WebApplicationFactory for the API and Testcontainers for SQL Server or RabbitMQ. A few end-to-end tests cover only the critical user flows, because they're slow and flaky.
  >
  > Coverage is a floor, not the goal: 80% coverage with everything mocked can still miss the bug that matters.
  >
  > For example, the consumer-versus-API deadlock at UPMC (ST16) never showed up in unit tests, because it only happened when both ran at the same time against a real database. After the fix, I added an integration test that runs both paths in parallel against SQL Server. And for the search migration (ST8), performance was the requirement, so we load-tested at 200 requests a second before cutover.
  >
  > What I'd do: track flaky tests and fix or delete them. A flaky test teaches people to ignore a red build.

#### P4 · How do you handle tech debt vs. features? ⭐
- **Answers:** P4 (also G3, ST18)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I treat tech debt like an investment: I pay down the debt that costs us the most, not the ugliest code. The signals are repeat incidents, code that slows down every feature that touches it, and patterns new code keeps copying. Stable code that nobody touches, I leave alone.
  >
  > I make the case in terms the product owner cares about: delivery time, incidents and risk. And when we take a shortcut on purpose, I log a debt ticket with when we'll pay it back.
  >
  > For example, at UPMC an MVC app calling about 40 WCF services slowed down every feature and caused regressions every release (ST18). Instead of a rewrite, we moved each endpoint to Web API when a feature touched it. I agreed about 20% of each sprint with the product owner, and we finished in about 9 months without a big-bang release. Regressions went from a few per release to almost none.
  >
  > The 20% was the budget; what we spent it on was decided by cost and risk.

#### P5 · How do you handle a production incident? ⭐
- **Answers:** P5 (also G2, K7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Mitigate first, then diagnose. When I'm paged, I check the blast radius: which users, which service, since when. I look at dashboards and recent changes before digging into logs, because most incidents start with a deploy or a config change. If a rollback or a flag can stop the damage, I do that first. And I post updates to stakeholders on a fixed schedule, even when there's nothing new.
  >
  > For example (ST24), a queue consumer at UPMC stopped processing after a deploy. The app logs showed nothing and the dead-letter queue was empty, but the health check failed, and the server logs showed it crashing on startup with missing config. The deploy had added a Redis connection string whose prod value was empty. We set it in Key Vault and redeployed, and no messages were lost because the queue was durable.
  >
  > The postmortem was blameless, and the goal was to prevent that kind of failure, not only this one. My suggestion was added to every release: post-deploy health checks and about 15 minutes of monitoring before a deploy is marked done.
  >
  > What I'd add now: validate required config at startup, so the deploy itself fails instead of the service failing later.

#### P6 · How do you take critical feedback on your code?
- **Answers:** P6 (also D5, A7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I keep my ego out of it: the comment is about the code, and the reviewer usually saw something I didn't. If I disagree, I ask for their reasoning first, and if we still disagree we settle it with data or the team standard, not by who's more senior.
  >
  > One piece of feedback that changed how I write code: early at UPMC, a senior reviewer pointed out that I was calling another service inside a database transaction. It worked fine in testing, but under load it would hold locks for the whole network call. Since then I keep transactions short and never make outside calls inside them, which is part of what fixed the deadlocks in ST16 later.
  >
  > Outside code it's the same habit. My manager told me I was too technical with non-technical teams (D5). I asked for examples, and changed how I run PI planning: scope and delivery there, technical detail in design reviews.

#### P7 · How do you decide it's ready to ship, and how do you roll back?
- **Answers:** P7 (also K1, B1)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > For me, ready to ship means: tests green, a clean scan, it has run in staging, and I know exactly how I'd roll it back. The release process itself is K1.
  >
  > The rollback is planned before the deploy. For code, we redeploy the previous release candidate. For database changes I use expand–contract: add the new column first, deploy code that writes both, backfill, switch the reads, and drop the old column in a later release, so every step can be undone. New behaviour goes behind a flag, so turning it off doesn't need a deploy.
  >
  > For example, for the SMTP move from Windows VMs to Postfix on AKS (B1), callers used a domain name, so cutover was a DNS change. I tested the rollback before prod: brought the containers down, switched DNS back to the VMs and confirmed mail still went out. Then I cut over, monitored for 2 weeks, and only then retired the VMs.
  >
  > When I hold back: if the rollback isn't tested or the change can't be reversed, it doesn't go out before a weekend or a holiday.

#### P8 · How do you debug, including bugs that only happen in prod?
- **Answers:** P8 (also G1, E6)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Reproduce, narrow it down layer by layer, fix it, then add a test or a check so it can't come back. I change one thing at a time and write down what I've ruled out.
  >
  > For bugs that only happen in prod, I don't wait for a local repro; I make prod tell me. Correlation ids through every hop, structured logs, and comparing what went in with what came out.
  >
  > For example, at UPMC member updates were going missing with no errors (ST17). I logged a correlation id when each message was sent and when it was processed, and compared the counts every day. That proved MSMQ was silently dropping about 2%, around 1,500 messages a day.
  >
  > Another one: a junior couldn't find a data mismatch on a screen (E6). We went through the DB, the mapping, permissions, the response and then the front end, and found the front end was calling v1 of the API because the feature flag for v2 was off in dev.
  >
  > What I avoid: "add more logging and wait".

#### P9 · How do you approach a performance problem?
- **Answers:** P9 (also B10, ST8)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Measure first, then fix the biggest thing. Before I change anything, I find where the time goes: p95 and p99, not averages, and which dependency is slow.
  >
  > In .NET I start with the cheap tools and escalate: Application Insights for dependency timings, then dotnet-counters for thread pool, GC and exception rates, then dotnet-trace for a CPU profile, and dotnet-dump for a hang or a memory leak. On the database side: the query plan, missing indexes and wait stats.
  >
  > For example (ST8), wildcard search over about 20 million records at UPMC took about 10 seconds at p95, because a wildcard match over large text can't use a normal index, so every query scanned. No index tweak fixes that, so we moved search to Azure AI Search, and p95 went to about 150 ms, confirmed by a load test at 200 requests a second.
  >
  > And sometimes the fix is the input, not the hardware: the weekend slowdown in ST15 was empty search terms, fixed with validation at the API.

#### P10 · What do you monitor, and how?
- **Answers:** P10 (also G5)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I want to know something is wrong before users tell us. For each service I watch four things: request rate, error rate, p95 and p99 latency, and saturation. For .NET, saturation includes the thread-pool queue; for workers, queue depth and the age of the oldest message. Plus the latency of each dependency.
  >
  > Logs are structured and carry a correlation id, so I can follow one request across the API, the queue and the worker. Alerts go on symptoms users feel, not on every CPU spike, so people don't learn to ignore them.
  >
  > Every incident should leave an alert behind. After ST17, we alerted on queue depth and on anything landing in the error queue. After ST15, on search latency and empty-query volume. After ST24, a health check after every deploy.
  >
  > If logs are huge but useless, the fix is structure and tracing, not logging less.

#### P11 · How do you handle security in day-to-day work?
- **Answers:** P11 (also ST1, ST6)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I treat security as part of normal work, not another team's job. Secrets live in Key Vault, never in code or appsettings, and services use managed identities where they can. Every query is parameterised, and every endpoint checks that the user can access that specific record, not only that they're logged in. In the pipeline, dependency and container scans fail the build: at Citrix, Trivy blocks high and critical vulnerabilities.
  >
  > Working in FedRAMP High made this daily: least-privilege access, change control, and a 30-day SLA on vulnerabilities.
  >
  > For example, I fixed four vulnerabilities about a week ahead of their SLA (ST1). And I built the Azure OpenAI triage tool (ST6) that classifies about 400 vulnerabilities a week, so teams see theirs daily instead of weekly.
  >
  > When something can't be fixed quickly, I document the risk and the mitigation in place, instead of leaving it silent.

#### P12 · How do you document decisions?
- **Answers:** P12 (also D7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I document the why, not only the what. Decisions go in ADRs: the context, the options, what we chose and what we gave up. Changes get a runbook and a rollback plan. I keep the docs in the repo next to the code, so they get reviewed in PRs and stay current.
  >
  > For example, on the VM migration at Citrix (D7), I wrote ADRs for each decision, plus test plans and a rollback plan, and had them reviewed before implementing. They became the template for the next two migrations on the team, and new people on the project start from them.
  >
  > How I know it works: people link to the ADR instead of asking me the same question again.
  >
  > When it's overkill: a small change that's easy to undo needs a good PR description, not an ADR.

#### P13 · How do you approach a legacy or inherited codebase?
- **Answers:** P13 (also ST18)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > First I learn why it is the way it is; odd code usually has a reason. I read the main flows, run it locally, look at the incident history and talk to the people who've been there longest.
  >
  > Then I add tests around the part I need to change, put a boundary around the old design so new code stops copying it, and replace it piece by piece. I don't propose a rewrite: a v2 usually takes twice as long, and the old system keeps changing underneath it.
  >
  > For example (ST18), the MVC app on about 40 WCF services at UPMC. We moved one endpoint at a time to Web API whenever a feature touched it, pulled logic out of controllers into tested services, and finished in about 9 months with no big-bang release.
  >
  > And sometimes the right call is to leave stable legacy code alone.

#### P14 · How do you change an API without breaking clients?
- **Answers:** P14
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > First I sort the change. Additive changes, like a new optional field, are safe and go into the current version. Changing behaviour or removing something is breaking, so it goes into a new version, and both versions run side by side while clients move.
  >
  > Then deprecate before removing: announce it, track who still calls the old version from the logs, and remove it only when that traffic is zero. Clients should ignore fields they don't know. For data changes, expand–contract, same as releases.
  >
  > For example, at UPMC our APIs were versioned, with v1 and v2 side by side, and the front end moved to v2 behind a feature flag. That's also how we got the bug in E6: the v2 flag was off in dev, so a field was missing.
  >
  > Lesson: a version switch behind a flag needs the same flag state in every environment, or a check that shows which version you're on.

#### P15 · How do you keep dependencies and .NET current?
- **Answers:** P15
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I treat upgrades as regular maintenance, not a project. Central package management so every project uses the same versions, Dependabot raising PRs, and the container scan flagging anything vulnerable. For a major .NET upgrade, I read the breaking-changes list, upgrade one service first, and watch it in prod for a full traffic cycle before doing the rest.
  >
  > The cost of falling behind is real: at UPMC, keeping Solr's Java versions and patches current cost us about 2–3 days a month (D3), which was part of why we moved to a managed service. And at Citrix, the Trivy scan fails the build on an old base image, so we can't drift for long.
  >
  > If an upgrade breaks prod while the tests pass, it usually means the tests mocked the dependency that changed, so I add an integration test against the real one.

#### P16 · How do you handle competing priorities? ⭐
- **Answers:** P16 (also C3, ST25)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > My rule is impact, risk and deadline, and I make the trade-off visible instead of quietly trying to do everything. If two things can't both be done, I bring options to the people who own the trade-off: reassign one, move a deadline, or cut scope.
  >
  > For example (ST25), at Citrix I had a user-facing feature for the VDA launch and a FedRAMP cost reduction, both high priority with close deadlines. I told my manager early that realistically only one could make its date, and gave the options. In a meeting with the directors, the cost reduction was moved, and I delivered both.
  >
  > Day to day: production issues and incidents come first, then committed sprint work, then everything else. And when I say no, I give the reason and an alternative.

#### P17 · How do you handle technical disagreements? ⭐
- **Answers:** P17 (also D1, D2, D3)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I start from the goal we share and make sure I understand their reasoning. Then I try to settle it with evidence: numbers, a prototype, or criteria we both agree on. Once we decide, I commit fully, even if it wasn't my option.
  >
  > For example (D1), on the VM migration I proposed Windows containers and a teammate suggested Linux. We agreed the goal was the same, so I built a prototype in staging. It showed Linux worked with no downtime and few code changes, so I changed my proposal.
  >
  > Another (D2/D3): Solr vs. Azure AI Search at UPMC. We put about 2–3 days a month of Solr maintenance next to about 6 weeks of migration effort, and the decision made itself.
  >
  > If evidence can't settle it, I timebox it and escalate cleanly, with both options written down.

#### P18 · How do you work with product managers and non-technical stakeholders? ⭐
- **Answers:** P18 (also D4, D5)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I try to get involved early, on the problem and not only the ticket. I ask what the user is trying to do and how we'll know it worked, then come back with options and the cost and risk of each, in business terms: time, money, user impact.
  >
  > With non-technical people I keep to scope, dates and risks. That came from feedback (D5): I was too technical in PI planning, so I keep the detail for design reviews now.
  >
  > For example, on the WCF modernisation (ST18) I got the product owner to agree to about 20% of each sprint by showing how much the old code slowed every feature. And at Citrix, when a director's Splunk deadline wasn't realistic (D4), I laid out the scope and the compliance risk and proposed a date, which we then met.
  >
  > When I disagree with a requirement, I say so with data and an alternative. If they still want it, I build it.

#### P19 · How do you mentor and grow other engineers? ⭐
- **Answers:** P19 (also E6, D6)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I mentor mostly through real work: code reviews where I explain why, pairing on hard bugs, and giving people ownership of something a bit bigger than they're used to. Before I help, I ask what they've tried, then suggest where to look, and only debug together if that's not enough. That way they learn the method, not just the answer.
  >
  > For example (E6), a junior at UPMC was stuck on a data mismatch. I gave them a path, DB, mapping, permissions, response, front end, and when that didn't find it we debugged together and found the v1/v2 flag. They used the same path on their next bugs, and about a year later they owned the releases for one of our workers end to end.
  >
  > And with the new mid-level engineer's PR (D6): feedback in the PR, then one-on-one, and their later PRs didn't have those issues.
  >
  > How I know it's working: they need me less, and they start reviewing others.

#### P20 · How do you handle ambiguity or unclear requirements? ⭐
- **Answers:** P20 (also C1, C2)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I write down what I know, what I don't, and what I'm assuming. Then I take the smallest step that's easy to undo to learn more: a prototype, a spike, or a conversation with a user. And I set a checkpoint to adjust based on what I learn.
  >
  > For example (C1), Byte AI had no spec at all. I shipped a small version, watched how about 50 daily users used it, and changed the feed based on that. When Apple rejected it over user-generated content, I added report, block and terms, and it was approved in 3 days.
  >
  > At work (D1), the VM migration had an open question, Windows or Linux containers, and a prototype in staging answered it in days instead of weeks of debate.
  >
  > What I avoid: scheduling more meetings instead of driving a decision.

#### P21 · How do you make technical decisions and trade-offs? ⭐
- **Answers:** P21 (also D2, ST9)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I compare at least two real options against the constraints that matter for this case: cost, risk, effort, the team's skills, and what it does to operations later. I write it down as an ADR, including what we're giving up, and get it reviewed. Later I check whether the decision held.
  >
  > For example (D2/ST9), Solr vs. Azure AI Search at UPMC. Solr worked and the team knew it; Azure AI Search meant about 6 weeks of learning and migration. But keeping Solr up cost about 2–3 days a month, so we picked the managed service, and search went from about 10 seconds to about 150 ms at p95.
  >
  > A decision I'd make differently: I'd build the reconciliation check into the sync tool from day one (ST8), instead of adding it after we found records missing in the migration.

#### P22 · How do you estimate, and what do you do when a deadline slips?
- **Answers:** P22 (also D4, E3)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I break the work into pieces small enough to estimate, compare them with similar work we've done, and give a range with the assumptions written down, not a single date. Unknowns get a short spike first. And I add the time people forget: testing, reviews, change approvals and other teams.
  >
  > If it's slipping, I say so as soon as I know, with the reason and the options: cut scope, add help, or move the date. Not on the deadline day.
  >
  > For example (D4/ST23), a director set a deadline for the Splunk Cloud migration that didn't account for a new ingestion method, PII, dozens of tables, and every team validating its own data. I laid out the scope, proposed a realistic date, and we delivered in about 5 weeks.

#### P23 · How do you onboard new engineers, and yourself?
- **Answers:** P23 (also E8, ST7)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > For a new person: a written starter doc (how to run it locally, how we deploy, who owns what), a named buddy, a small real ticket in the first week that goes all the way to prod, and check-ins at weeks 1, 2 and 4. Each new person fixes whatever was out of date in the doc, so it stays current.
  >
  > For myself: at Citrix I read the docs and ADRs, shadowed on-call, asked a lot of questions, and looked for one small, useful win. In my first two months I automated the manual Azure Policy deployments (ST7/ST5), which built trust fast and got me into design decisions.
  >
  > And onboarding gaps show up in reviews: the new engineer's PR in D6 showed our onboarding didn't explain test plans, so I added that to the starter doc.

#### P24 · How do you work across teams and manage dependencies?
- **Answers:** P24 (also E2)
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Most of my work depends on other teams: platform, security, DBAs. I find out early who owns what, agree what I need from them and by when, and write it down. And I make their part easy: a clear ask, the context, and a ready PR or script when I can.
  >
  > For example (ST23), the Splunk Cloud migration touched every team that sent data, and each had to check its own data and dashboards. I gave them a checklist and a timeline and tracked it to the end. And for the deadlocks (ST16), I worked through the deadlock reports with the DBAs.
  >
  > If a dependency slips, I raise it with both leads, with the impact, not only the new date.

#### P25 · How do you know your work succeeded?
- **Answers:** P25 (often a follow-up: "what happened six months later?")
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I decide what success looks like before I build: a metric, a baseline and a target. Then I check it after launch, and again a few weeks later.
  >
  > For example: search p95 from about 10 seconds to about 150 ms. Deadlocks from 15–20 a day to zero. Policy updates from about 60 minutes to under 10. About $20K and $34K a year in cloud savings. Vulnerability triage from weekly and manual to daily, with about 95% agreement with the security team.
  >
  > And if the number doesn't move, that's useful too: it means I picked the wrong fix.

#### P26 · How do you handle scope creep?
- **Answers:** P26
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I agree on scope early and write it down as acceptance criteria. When something new comes in, I don't refuse it and I don't quietly absorb it: I say what it costs, and the product owner decides whether it goes in this release, swaps with something else, or waits.

#### P27 · How do you work remotely or async?
- **Answers:** P27
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I write things down by default: design docs, clear PR descriptions, and decisions recorded in the ticket, so nobody waits for a meeting. Status stays visible on the board. And when a thread goes back and forth more than twice, I move it to a short call and write up the outcome.

---

<a id="s011"></a>

## 011 · A. Openers and motivation

The first 5 minutes and the 'why' questions. They test whether you have a clear, forward-looking story about your career.

⭐ = asked in almost every loop. **Story** = the story id that answers it. Back to [001-start-here](#s001); technical "defend this line" questions are in [012-resume-deep-dive](#s012).

### General questions
| # | Question | What they're testing | Story |
|---|---|---|---|
| A1 ⭐ | Tell me about yourself / walk me through your resume (90 s and 2 min versions) | A clear arc: who you are, what you're best at, why you're here | A1 draft (Claude) |
| A2 ⭐ | Why this company? Why this role? | You researched them; your goals fit what they need | A2 template (Claude) |
| A3 ⭐ | Why are you leaving / why now? (incl. "why leave Citrix after about a year?") | Forward-looking, no blame | A3 draft (Claude) |
| A4 | What are you looking for next? Where in 3–5 years? | Direction (staff engineer / architect: make it concrete) | A4 draft (Claude) |
| A7 ⭐ | Strengths, and a real weakness | A current weakness + what you're doing about it (no 'perfectionist') | A7 answer (5.5/10) |

### From my resume
| # | Question | What they're testing | Story |
|---|---|---|---|
| A13 | How do you balance a full-time job with three side products? Are you going full-time on TrueSpend? | Focus, burnout, commitment to the day job | A13 draft (Claude) |

### Stories
#### A1 · Tell me about yourself (90 s)
- **Answers:** A1 ⭐
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I'm a senior engineer with about 9 years in .NET and Azure, and lately a lot of generative AI.
  >
  > Right now I'm at Citrix on the FedRAMP High cloud platform. I fixed four vulnerabilities ahead of SLA, cut cloud costs by moving Windows VMs to Kubernetes and cleaning up orphaned images, about $20K and $34K a year, automated our policy deployments, and built an Azure OpenAI tool that triages vulnerabilities daily instead of weekly.
  >
  > Before that I spent about 8 years at UPMC Health Plan, where I grew to owning 10 microservices, 25 workers and 8 databases, and led our search migration to Azure AI Search, which cut latency by more than 98%. I started at Accenture in 2017, after a master's in electrical engineering.
  >
  > Outside work I build AI products end to end: Byte AI is live on the App Store with hybrid search and a personalised feed, and I'm co-founding TrueSpend.
  >
  > Now I'm looking for a senior backend and AI engineering role where I own a system end to end, and that's why this role caught my eye.

#### A2 · Why this company? Why this role? (template: swap in the company)
- **Answers:** A2 ⭐
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > What draws me to [company] is [one specific thing: their product, a recent launch, an engineering blog post I read].
  >
  > The role is [backend / AI on team X], and that's what I've been doing: distributed .NET services at UPMC, Azure OpenAI tools at Citrix, and hybrid search in Byte AI.
  >
  > And I want to work on AI in production, closer to the product and at a bigger scale, which this role offers.

#### A3 · Why are you leaving, after about a year at Citrix?
- **Answers:** A3 ⭐
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > I've learned a lot at Citrix: FedRAMP High, cost work, and shipping an AI tool to production.
  >
  > Most of my work there is compliance and platform work, and the part I enjoyed most was building the AI triage tool. I want to build product backends and AI features that users touch directly, full time.
  >
  > I'm not running from anything; I'm looking for a role where AI and backend engineering are the core of the job, not a side project.

#### A4 · What are you looking for next? Where in 3–5 years?
- **Answers:** A4
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > Next, a senior role where I own a system end to end, with AI as part of the product.
  >
  > In 3–5 years, a staff engineer: setting technical direction across teams, the way I started to at Citrix with policy-as-code and the AI skill other teams now use.

#### A13 · Balancing a full-time job with side products
- **Answers:** A13
- **Draft answer (Claude, in my style, 2026-12-10; numbers are rough placeholders, use the real ones in interviews):**
  > The side projects are on my own time, evenings and weekends, on my own equipment, and separate from work.
  >
  > They make me better at my day job: Byte AI is where I learned hybrid search and SwiftUI, and that carried into my AI work at Citrix.
  >
  > I keep the load small: Byte AI is live and mostly in maintenance, Infinity Finances is live, and TrueSpend is in development with a co-founder.
  >
  > I'm not going full-time on TrueSpend; it's a side project, and my focus is this role.

#### A7 answer (my words, 2026-11-24, saved as is)
> **Strengths:** communication. I'm open to change, I like change, I like working on new things, and I like taking on more ownership and building bigger projects.
>
> **Weaknesses:** I tend to take too much on myself. I've started not doing that, and if it ends up happening, I've started delegating. Also, sometimes I try to find the optimal solution for a problem that doesn't have one, when sometimes simple solutions just work.
- **Grade (A7):** 5.5/10. Both weaknesses are real and senior-appropriate (not clichés), and the first has an action. The strengths are adjectives without proof.
- **Follow-ups to prep:** Give me an example of when that weakness hurt. How do you know the fix is working? What would your manager say your weakness is?

---

<a id="s012"></a>

## 012 · Resume deep dive: defend every line

Interviewers pick any line and drill in: "how exactly?", "how did you measure that?", "what went wrong?". For each line: a 60-second explanation, then answers to the questions below. A line you can't defend gets cut in M31. Story ids (ST…) link to the STAR versions in the section docs; back to the [index](#s001).

**Three questions that apply to every line:**
1. What was **your** part, and what was the team's?
2. How did you **measure** the number (before and after, what tool, what load)?
3. What **went wrong**, and what would you do differently?

### Headline and summary
| Line | Questions to expect |
|---|---|
| Headline: Senior Cloud Engineer · Full-Stack · Generative AI & DevOps | Which one are you? Which role are you applying for? (Four identities read as unfocused; M31 picks one per resume variant.) |
| "Senior Software Engineer, 9+ years" | Titles differ across the resume (Senior Cloud Engineer / Senior Software Engineer / Senior Cloud Development Engineer): which is accurate? |
| Expertise: C#, .NET, Terraform, React, GenAI across Azure, AWS, GCP | Where did you use Terraform at work (it appears only on TrueSpend)? What exactly did you run on AWS and GCP? |
| Two production apps built independently + co-founded TrueSpend | How do you balance this with a full-time job? Are you planning to leave for TrueSpend? (Check IP and moonlighting policies first.) |

**Answers (draft, Claude, in my style; rough numbers):**

- **Which one are you?**
  > I'm a senior backend engineer: .NET and Azure, with generative AI as my focus. Cloud and DevOps are how I ship, not a separate identity. For each role I lead with the side that matches it.
- **Which title is accurate?**
  > My title at Citrix is Senior Cloud Development Engineer. At UPMC it was Senior Full-Stack .NET Web Developer. "Senior Software Engineer" is the general level I'm applying at.
- **Where did you use Terraform at work? What did you run on AWS and GCP?**
  > At work, most of our infrastructure was Azure, deployed through pipelines and Azure Policy as code; I've used Terraform mainly on TrueSpend, for Container Apps. On AWS and GCP at Citrix, my part was the FedRAMP work across the clouds: vulnerability fixes, inventory and compliance, not building the infrastructure from scratch.
- **How do you balance side projects with a full-time job?**
  > They're on my own time and separate from work, and they make me better at it. I'm not leaving for TrueSpend; it's a side project (see A13).

### Citrix: Senior Cloud Development Engineer (Oct 2025 – present)
| Line | Questions to expect |
|---|---|
| Multi-cloud infra for FedRAMP High; helped reach production-ready status | What is FedRAMP High, in one sentence? Which controls were hardest? What did *you* change? What's the difference between Moderate and High? |
| 4 vulnerabilities fixed ahead of SLA (TLS bypass, command injection, IDOR, authorization bypass) — ST1 | Explain each class and its fix generically. How do you prevent IDOR systematically (ownership checks in one place, tests)? How did you verify each fix? How did you prioritise? |
| 4 Windows VMs → Linux Kubernetes pods, ~$20K/yr — ST2 | What ran on them? How did you port Windows-only parts? Show the $20K math. Rollback plan? Why pods and not Container Apps? Resource limits, health probes? |
| TeamCity cleanup jobs: managed images $2.1K → $62/month, ~$34K/yr combined — ST3 | How do you decide an image is orphaned? How do you make deletion safe (dry run, retention, tags)? What's in the "combined" $34K? |
| Python inventory of ~14K Azure resources on Windows Task Scheduler — ST4 | Why Task Scheduler and not Azure Automation / Functions? How do you handle API throttling and partial failures? Who notices if it doesn't run? (M31: lead with the outcome, not the scheduler.) |
| Azure Policy as code via Jenkins (~60 → under 10 min), Splunk ingestion runbooks, dashboards as code — ST5 | What's slow about a manual policy update? How do you test a policy before it applies? What stops a bad policy from locking resources? Push vs. pull ingestion: why push? |
| C# + Azure OpenAI tool: classifies vulnerabilities, finds the owner, creates Jira tickets; weekly → daily — ST6 | How did you validate classifications? Accuracy? What happens on a wrong owner? Prompt design, structured output, cost per run? Duplicate tickets (idempotency)? Data sent to the model: anything sensitive? |
| Architecture and design reviews, RegScale POC (~14K resources), mentoring, incident response — ST4, ST7 | How do you run a design review? Build vs. buy for RegScale: what tipped it? An incident you led, minute by minute? |
| Tenure | Why leave after about a year? (Forward-looking, no blame.) |

**Answers (draft, Claude, in my style; rough numbers):**

- **What is FedRAMP High, and what did you change?**
  > FedRAMP is the US government's security authorisation for cloud services; High is the level for the most sensitive unclassified data, about 400 controls compared with about 325 for Moderate. The hardest parts for us were vulnerability SLAs, boundary rules (no internet from inside) and change control. My part: fixing vulnerabilities, the asset inventory, policy as code, and cost work inside the boundary.
- **The 4 vulnerabilities: each class, its fix, and how you prioritised**
  > I tell it generically. TLS bypass: a client that skipped certificate validation; the fix is to always validate, with no override in prod. Command injection: user input reaching a shell command; the fix is no shell, and passing arguments as a list with an allow-list. IDOR: an endpoint that returned a record by id without checking the caller owns it; the fix is an ownership check in one shared place, plus a test for it. Authorization bypass: a route missing the policy; the fix is deny by default. I prioritised by exploitability and blast radius, and verified each fix with a test that reproduces the attack, then a clean rescan. The SLA was 30 days, and all four were fixed about a week early.
- **Windows VMs to Linux pods, ~$20K a year**
  > They were SMTP relays for outbound mail from inside the boundary; nothing needed Windows, so I moved them to Postfix containers on AKS. The $20K is the Windows licences and the VM compute we removed: 4 VMs at roughly $400 a month each. Rollback was a DNS switch back to the VMs, which I tested. Pods instead of Container Apps because we already ran AKS inside the boundary. Each pod has resource limits and liveness and readiness probes.
- **TeamCity cleanup jobs: orphaned images**
  > Orphaned means not used by any VM or scale set, not one of the latest 5 versions, and older than 30 days. It ran in dry-run mode for two weeks first. The $34K is about $24K from managed images and about $10K from old Compute Gallery versions (ST3).
- **Python inventory of ~14K resources on Task Scheduler**
  > Task Scheduler because that was the approved way to run it inside the boundary at the time; today I'd use Azure Automation. It handles Azure API throttling with retries and backoff, and writes results per subscription, so one failure doesn't lose the whole run. The gap is that nobody is alerted if it doesn't run; I'd add that. The outcome is a daily FedRAMP inventory instead of a manual monthly one.
- **Azure Policy as code via Jenkins**
  > Before, someone logged into a VM in the boundary, pulled the repo and ran the policies by hand, about an hour each time. Now a merge to main runs the pipeline, under 10 minutes. A bad policy is stopped by PR review and a what-if check in the pipeline before it applies; new policies start in audit mode before deny. Splunk ingestion is push because the data can't be pulled from outside the boundary.
- **Azure OpenAI triage tool**
  > Validated by running it side by side with the manual review for 2 weeks: it agreed on about 95% of about 400 vulnerabilities a week. Tagged resources skip the model entirely; the model only handles the untagged 15%, and low-confidence results go to a human queue. A wrong owner gets reassigned, and that fix goes back into the mappings. Structured JSON output, a few cents per daily run. No duplicate tickets: it checks for an open ticket with the same vulnerability and resource first. It runs on Azure OpenAI in Azure Government, inside the boundary (ST6).
- **Design reviews, RegScale, incidents**
  > I run a design review from a one-page doc: the problem, 2–3 options with trade-offs, and my recommendation; the review is about the trade-offs, not the details. RegScale: I recommended it for the long term because it maps assets to controls with an audit trail we'd otherwise have to build (ST4). Incident: ST24, minute by minute.
- **Why leave after about a year?**
  > See A3: I want product-facing backend and AI work full time; nothing negative.

### UPMC Health Plan: Senior Full-Stack .NET Web Developer (Jan 2018 – Sep 2025)
| Line | Questions to expect |
|---|---|
| Led platform initiatives through the full SDLC | Pick one and walk me through it end to end. |
| Owned 10 microservices, 25 workers, 8 databases (C#, .NET 8, ASP.NET Core) — ST10 | What does "owned" mean? Service boundaries: why 10? How do services talk? On-call? What broke worst? |
| On-prem wildcard search → Azure AI Search, >98% latency cut, load-tested — ST8 | From what to what (p50/p99)? Why was wildcard search slow (leading wildcards, no index)? Index design, analyzers? How did you keep the index in sync? How did you load-test? Why not Azure Data Factory? Vector/NLP re-index: what model? (Deep dive #1 in M30.) |
| Mentored juniors; coding standards, code review, CI/CD practices — ST11 | Who pushed back? How did you enforce standards (analyzers, PR templates)? How did you know it worked? |
| Azure OpenAI for natural-language queries and actionable workflows — ST13 | What exactly did users ask? How did you stop it generating a wrong or unsafe filter? PHI: what left your boundary? Which model, and why? |
| Azure DevOps YAML pipelines to App Service, deploys ~8–10 → under 2 min — ST12 | What made them slow? Deployment slots? Rollback? |
| Angular and React front-ends with Redux | Redux with Angular, or NgRx? (Make sure the line is accurate.) Which app used which? |
| SQL Server, Cosmos DB, Redis; NServiceBus over RabbitMQ — ST16, ST17 | Why Cosmos for some data and SQL for others? Cache invalidation? NServiceBus: outbox, retries, error queue? How did you handle duplicate messages? |
| Solr Cloud on OpenShift with Docker; multi-client SaaS microservices — ST9 | Why move from Solr to Azure AI Search? Tenant isolation in the SaaS design: shared DB, schema per tenant, or DB per tenant? |
| Tenure | ~8 years at one employer: how did your role grow? Why stay, and why leave? |

**Answers (draft, Claude, in my style; rough numbers):**

- **Led platform initiatives: pick one**
  > The search migration to Azure AI Search, end to end: the Solr vs. Azure decision, the index design, the sync tool, the data load, load tests and the rollout (ST8).
- **10 microservices, 25 workers, 8 databases**
  > Owned means built, deployed, on call and the roadmap, with 2 other engineers. The services split by business area: members, care plans, search, integrations. They talk over REST for queries and NServiceBus events for changes. On-call was a weekly rotation. The worst break was the consumer vs. API deadlock (ST16).
- **Wildcard search to Azure AI Search, >98%**
  > From about 10 seconds at p95 to about 150 ms, at 200 requests a second in load tests. Wildcard search was slow because leading wildcards over large text can't use an index. The index uses standard analyzers on names and a custom one on notes. A custom sync tool keeps it in step with the database, rebuilding the whole document from its 10 tables on each change, with a version check. Not ADF because it copies in batches. The vector re-index used Azure OpenAI embeddings (deep dive 013).
- **Mentoring and standards**
  > Some senior engineers pushed back on stricter PR rules as slower; I agreed on a 24-hour review turnaround and kept PRs small, so it wasn't slower. Standards were enforced with analyzers in the build and a PR template, not just by asking. It worked: fewer bugs found by QA, about a third fewer over two PIs.
- **Azure OpenAI natural-language queries**
  > Users typed things like "diabetic members over 65 who missed a visit"; the model returned a JSON filter from an allow-list of fields, validated by our code, then shown to the user before running. No member data in the prompt, only the sentence and the schema. GPT-4o, for reliable structured output (ST13).
- **Azure DevOps pipelines, 8–10 to under 2 minutes**
  > Slow because every environment rebuilt from scratch with no caching. Now: build once, deploy the same artifact everywhere. Rollback is redeploying the previous artifact; slots were the next step.
- **Angular and React with Redux**
  > Be accurate: the React app used Redux; the Angular app used services with RxJS (or NgRx, if that's what it was).
- **SQL Server, Cosmos DB, Redis; NServiceBus over RabbitMQ**
  > SQL Server for relational member and care-plan data with transactions; Cosmos DB for high-volume event and audit documents that don't need joins; Redis as a cache-aside layer with TTLs, invalidated on update events. NServiceBus gave us retries, the error queue and the outbox, and handlers are idempotent because messages can be redelivered.
- **Solr on OpenShift; multi-client SaaS**
  > We moved off Solr because of the operations work (D2). The SaaS services used a shared database with a tenant id on every row, enforced in one place in the data layer.
- **~8 years at one employer**
  > I grew there from developer to senior to owning a platform and leading a 12-person team; the role kept growing, so I stayed. I left for FedRAMP and cloud scale at Citrix.

### Accenture: Full-Stack .NET Web Developer (2017)
| Line | Questions to expect |
|---|---|
| SQL Server queries and stored procedures, +75% performance | 75% of what, measured how? What was the fix (indexes, plans, parameter sniffing)? |
| WCF (SOAP) services | Would you use WCF today? What replaces it (gRPC, REST)? |
| WPF / MVVM desktop apps | Why MVVM? (Short answers; this is early career.) |
| jQuery + InRule business rules | What is InRule, and why a rules engine? |
| Tenure | Why only one year? |

**Answers (draft, Claude, in my style; rough numbers):**

- **Stored procedures, +75% performance**
  > A report query went from about 8 seconds to about 2. I measured it with the execution plan and SET STATISTICS TIME, then fixed it with a covering index and by rewriting a cursor as a set-based query.
- **WCF today?**
  > No: for new services I'd use REST with ASP.NET Core, or gRPC between services. WCF only for maintaining old systems.
- **WPF and MVVM**
  > MVVM keeps the UI logic in a view model you can unit test, separate from the XAML.
- **InRule**
  > A business rules engine: business analysts change rules like eligibility without a code release.
- **Why only one year?**
  > It was my first job; I moved to UPMC for a bigger, longer-term product to own.

### Projects
| Line | Questions to expect |
|---|---|
| Byte AI (~50 DAU), .NET 9 + Next.js + SwiftUI + Supabase, SignalR chat, APNs — ST19 | Why build it? Architecture in 2 minutes. SignalR scale-out (backplane)? What's ~50 DAU telling you? (Never inflate the number.) |
| Hybrid search: self-hosted ONNX embeddings (nomic-embed-text) + pgvector + full-text, RRF | Why self-host embeddings? pgvector index (HNSW?) and filters? Why RRF over score blending? How did you judge search quality? (Deep dive #2 in M30.) |
| "For You" feed: cosine similarity to per-user interest embeddings | How is the interest vector built and updated? Cold start? Avoiding a filter bubble? |
| Gemini tagging, quality scoring, two-layer moderation | What are the two layers? False positives? Cost per post? Prompt injection in user content? |
| Azure blue-green releases; GitHub Actions for .NET, Vercel, TestFlight | How does blue-green work with database migrations? |
| Infinity Finances: Monte Carlo, tax-optimised withdrawals, Gemini extraction — ST20 | Monte Carlo assumptions (returns, sequence risk)? How do you validate Gemini's extracted inputs? |
| TrueSpend (co-founder): React Native + .NET 9, background geolocation, Plaid, Stripe tiers, Azure OpenAI nightly insights, Container Apps + Terraform — ST21 | Battery and privacy with background location? Plaid data security? Stripe entitlements: where's the source of truth? Who owns what between the co-founders? |

**Answers (draft, Claude, in my style; rough numbers):**

- **Byte AI architecture, SignalR, ~50 DAU**
  > SwiftUI iOS and Next.js web, calling a .NET 9 API, with Postgres on Supabase plus pgvector, SignalR for chat and APNs for push. One API instance today, so no SignalR backplane yet; with more instances I'd add Redis as the backplane. About 50 DAU tells me people use it, but growth is the unsolved part.
- **Hybrid search**
  > Self-hosted embeddings so there's no per-call cost and nothing leaves my server. pgvector with an HNSW index, filters applied in SQL alongside it. RRF instead of score blending because vector and keyword scores aren't on the same scale. I judged quality with a set of about 50 test queries and checked the top 5 results.
- **"For You" feed**
  > Each user's interest vector is a weighted average of the embeddings of posts they liked or read, with older interactions counting less. New users pick topics at signup to start. To avoid a filter bubble, about 1 in 5 posts in the feed is from outside their interests.
- **Gemini tagging and moderation**
  > Two layers: a fast keyword and pattern check first, then Gemini classifies anything that passes. Flagged posts go to review instead of being deleted, so false positives can be undone. Under a tenth of a cent per post. Against prompt injection, the post text is passed as data, not instructions, and the output must match a fixed JSON schema.
- **Blue-green with database migrations**
  > Migrations are backward compatible (expand, then contract later), so both the blue and green versions can run against the same database during the switch.
- **Infinity Finances**
  > Monte Carlo with historical return and volatility assumptions, 5,000 runs, including sequence-of-returns risk. Gemini's extracted inputs are validated against a schema and shown to the user to confirm.
- **TrueSpend**
  > Background location uses significant-change updates, not constant GPS, to save battery, and only with the user's permission. Plaid tokens are stored encrypted server-side, never on the device. Stripe webhooks are the source of truth for which tier a user has. My co-founder owns product and the mobile app; I own the backend and infrastructure.

### Skills and education
| Line | Questions to expect |
|---|---|
| Long skills list (HL7, Trivy, AppDynamics, OAuth/OIDC, SignalR, …) | Anything listed can be asked. Be ready to say where you used each, or cut it (M31 trims per role). |
| M.S. Electrical Engineering → software | Why the switch? (One clear sentence.) |

**Answers (draft, Claude, in my style; rough numbers):**

- **Skills list: where did you use each?**
  > For each skill, one line: where and what. For example: HL7 at UPMC for health-data integrations, Trivy for container scanning in the Citrix pipelines, AppDynamics for monitoring at UPMC, OAuth/OIDC with Azure AD for our APIs, SignalR in Byte AI chat. Cut anything I can't back with a line like that.
- **Why the switch from electrical engineering?**
  > I enjoyed the programming side of my degree most, so I moved into software, and the systems thinking came with me (F6).

### Consistency risks to fix before applying (carry into M31)
- **Three different titles** (headline, summary, Citrix role): pick one per resume variant.
- **"Angular and React … with Redux":** confirm it's accurate (Angular usually uses NgRx).
- **Terraform as "expertise"** appears only on TrueSpend: add work evidence or move it down.
- **Lead developer of a 12-person team** and the **Saga sync** (ST11, ST14) are in your notes but not on the resume: add them if true, or don't claim them.
- **Plan section 10, "Claims to verify":** some note answers claim things the resume doesn't support (micro-frontends, LaunchDarkly, ARM/Bicep, Prometheus/Grafana/ELK, ZooKeeper, an OAuth server, an MSMQ → Service Bus migration, a destructive EF migration, "3× throughput", SSIS/ADF). Tell only what you did.

---

<a id="s013"></a>

## 013 · Deep dive 1 (backend): on-prem search → Azure AI Search

A 20-minute walkthrough of your own system, like an HLD round where you're the expert. The interviewer pushes on "why", scale, cost, failures and alternatives. The 3-minute STAR version is ST8 in [004-ownership-impact](#s004). Back to [001-start-here](#s001).

**Done when:** you can give it in 20 minutes with a diagram, and it survives five levels of "why?".

### "Why" ladders to prepare (each goes five levels deep)
- Why was wildcard search slow? → why didn't an index fix it? → why not full-text search in SQL Server? → why a separate search engine? → why Azure AI Search over Solr?
- Why a custom sync tool? → why not Azure Data Factory? → how do you know the index matches the database? → what if an event is lost? → how do you rebuild from scratch?
- How do you order events across tables? → what if two updates race? → what if one is delayed? → is the index eventually consistent? → how stale can it be, and who noticed?

### Follow-ups (from the plan)
- **Scale 10×:** partitions and replicas in Azure AI Search; the sync throughput; the database load from rebuilding documents.
- **Cost:** the search tier and its cost vs. the old servers.
- **Monitoring:** index lag, failed syncs, query latency.
- **Security:** health data (PHI) in the index; who can search what (security trimming).
- **Alternatives:** Elasticsearch / OpenSearch, Postgres full-text search, Cosmos DB integrated search.

### My walkthrough (draft, Claude, in my style; rough numbers)
1. **Problem and baseline:** about 1,500 care managers and customer-service staff searched about 20 million member records by name, id and free-text notes. The old on-prem wildcard search took about 10 seconds at p95 and sometimes timed out at 30.
2. **Goal and constraints:** under 1 second at p95; health data, so it stays in our Azure tenant with encryption and access control; a team of 4; done in about 4 months.
3. **Options:** tuning SQL Server full-text (didn't help leading wildcards), staying on Solr (worked, but 2–3 days a month of operations), Azure AI Search (managed, the platform team's pick). For sync, Azure Data Factory or our own tool.
4. **Architecture:** source SQL Server databases → change events on NServiceBus → my sync worker rebuilds the search document → Azure AI Search index (2 partitions, 3 replicas) → the search API → the UI.
5. **Hardest part:** one document comes from about 10 tables, and events arrive concurrently and out of order. On any event, the worker re-reads all 10 tables and rebuilds the whole document, then writes it only if its version (the highest row version among the tables) is newer than the one in the index. So order doesn't matter, and a late event can't overwrite newer data.
6. **Re-index:** for the vector re-index we added Azure OpenAI embeddings of the notes. I built a new index next to the old one, filled it, compared results, then switched the API's index name in config, with no downtime.
7. **Validation:** Azure Load Testing at 200 requests a second, about 4 times peak: p95 about 150 ms, from about 10 seconds (more than 98% faster). A reconciliation job compares keys between the database and the index every night.
8. **What broke, what I'd redo:** the initial load missed about 3,000 records because of a bug in my tool's counts (F1). I'd build the reconciliation from day one.

### Answers to the "why" ladders (draft)
- **Why was it slow?** Leading wildcards (`*smith`) can't use a B-tree index, so every query scanned large text columns. → An index didn't fix it, because a B-tree only helps with prefixes. → SQL Server full-text tokenises words but doesn't do partial matches inside words well, and it added load to the main database. → A separate search engine builds an inverted index made for this and takes the load off the database. → Azure AI Search over Solr because it's managed, and Solr cost us 2–3 days a month of operations.
- **Why a custom sync tool?** One document comes from 10 tables that change through events. → ADF copies in batches on a schedule, so the index would be minutes behind and could join half-updated rows. → To know the index matches, a nightly job compares keys and versions. → If an event is lost, the nightly job finds the missing or stale document and rebuilds it. → To rebuild from scratch, I run the same tool over all keys into a new index and switch over.
- **How do you order events?** I don't rely on order: each event triggers a full rebuild from current data. → If two updates race, both rebuild, and the version check keeps the newer one. → A delayed event just causes one extra rebuild with the same or newer data. → Yes, the index is eventually consistent. → Usually 2–5 seconds behind; an alert fires if lag passes 1 minute.

### Answers to the follow-ups (draft)
- **10× scale:** add partitions for data size and replicas for query load; scale the sync workers out, partitioned by member id; cache the hot lookups to protect the database from rebuild reads.
- **Cost:** about $2K a month for the search service, against the servers and the 2–3 days a month of operations we stopped spending.
- **Monitoring:** index lag, failed rebuilds in the error queue, query latency p95, and the nightly reconciliation count.
- **Security:** encrypted at rest and in transit, private endpoint only, and security trimming: the API adds a filter for what each user is allowed to see.
- **Alternatives:** Elasticsearch or OpenSearch (more control, more operations), Postgres full-text (fine for small data), Cosmos DB search (if the data already lived there).

Related concepts: M7 (search engines, inverted index), M10–M11 (event ordering, outbox), M22 (vector search).

---

<a id="s014"></a>

## 014 · Deep dive 2 (AI): Byte AI hybrid search and "For You" feed

A 20-minute walkthrough of the AI side of Byte AI. The 3-minute STAR version is ST19 in [004-ownership-impact](#s004). Back to [001-start-here](#s001).

**Done when:** you can give it in 20 minutes with a diagram, and it survives five levels of "why?".

### "Why" ladders to prepare
- Why self-host embeddings? → why ONNX? → why nomic-embed-text? → what does it cost vs. an API? → what if you need to change models (re-embed everything: M22)?
- Why hybrid and not vector only? → why RRF and not score blending? → how did you measure that it's better? → what queries still fail? → how would you fix them (reranker)?
- Why cosine similarity for the feed? → how does the interest vector change after a like? → how do you avoid showing only one topic? → what about new users? → what at 1M users (precompute vs. compute on read)?

### Follow-ups (from the plan)
- **Scale 10× / 1000×:** pgvector limits, when to move to a dedicated vector store, SignalR backplane, precomputed feeds.
- **Cost:** Gemini calls per post, embedding compute, hosting.
- **Monitoring:** search latency, moderation false positives, feed engagement.
- **Security:** prompt injection in user posts sent to Gemini; abusive content that slips past moderation.

### My walkthrough (draft, Claude, in my style; rough numbers)
1. **Product and scale:** a tech-focused social app on iOS and the web: post, search, follow topics, chat. About 50 daily active users and about 3,000 posts.
2. **Architecture:** SwiftUI iOS app and Next.js web → .NET 9 API → PostgreSQL on Supabase with pgvector. SignalR for chat, APNs for push, Gemini for tagging and moderation, the embedding model running inside the API.
3. **Hybrid search:** each post is embedded with nomic-embed-text (768 dimensions) through ONNX on my server and stored in pgvector with an HNSW index. A query runs a vector search and a Postgres full-text search, top 50 from each, then I merge them with Reciprocal Rank Fusion (k = 60). I judged quality with about 50 test queries, checking the top 5 results.
4. **"For You" feed:** each user has an interest vector, a weighted average of the embeddings of posts they liked or read, with older ones counting less. The feed ranks recent posts (last 7 days) by cosine similarity to it, mixes in about 20% from other topics for variety, and new users start from the topics they pick at signup.
5. **Gemini pipeline:** when a post is created, Gemini returns tags and a quality score as JSON. Moderation has two layers: a fast keyword and pattern filter, then Gemini's classification. Failures retry in the background, and the post stays hidden until it passes. Under a tenth of a cent per post.
6. **Release and ops:** blue-green on Azure: deploy to the idle slot, test it, switch traffic, switch back if needed. Migrations are backward compatible so both versions work with the same database. GitHub Actions for the API, Vercel for the web, TestFlight for iOS. Monitoring with Application Insights.
7. **What I'd redo:** start with Postgres full-text only and add vectors once I had users, and spend more time on distribution than on features.

### Answers to the "why" ladders (draft)
- **Why self-host embeddings?** No per-call cost and no dependency on a provider for every search. → ONNX runs the model fast on a CPU inside .NET, with no Python service. → nomic-embed-text is small, open and good on short English text. → Compute I already pay for, against a few dollars a month for an API at my scale; the bigger win is latency and independence. → To change models I'd re-embed all posts into a new column, switch queries over, then drop the old one.
- **Why hybrid, not vector only?** Vectors miss exact terms like library names and version numbers; keyword search misses meaning. → RRF uses ranks, so I don't have to make cosine and full-text scores comparable. → On my 50 test queries, hybrid had the right post in the top 5 more often than either alone. → Very short or very new jargon still fails. → A re-ranker on the top 20 would fix most of those.
- **Why cosine similarity for the feed?** It's simple, fast in pgvector, and works with the same embeddings as search. → After a like, the post's embedding is added to the user's interest vector with a high weight. → Variety: about 20% of the feed comes from outside the user's interests. → New users start from the topics they pick. → At 1M users, I'd precompute each user's feed in the background instead of computing it on every read.

### Answers to the follow-ups (draft)
- **10× / 1000×:** pgvector is fine to a few million posts; beyond that a dedicated vector store. Several API instances need a Redis backplane for SignalR. Feeds get precomputed and cached.
- **Cost:** about $30 a month for hosting and under $5 for Gemini at today's volume.
- **Monitoring:** search latency, moderation false positives (posts restored after review), feed click-through.
- **Security:** user posts go to Gemini as data with a strict JSON output schema, so instructions hidden in a post can't change what the model does; anything that slips past moderation can be reported, and reported posts are hidden for review.

Related concepts: M22 (embeddings, HNSW, hybrid search, RRF), M25 (guardrails, cost), build 1 `Phase4.Rag` (the same hybrid search, in code).

---

<a id="s015"></a>

## 015 · Leveling and technical-leadership signals

What separates mid-level, senior and staff, so your answers sound like the level you're applying for. Back to [001-start-here](#s001). Answers question F5 in [002-growth-mistakes](#s002).

### The three levels in one table
| | Mid-level | Senior | Staff |
|---|---|---|---|
| **Scope** | A feature or a task | A system or a project, end to end | Several teams or a whole area |
| **Autonomy** | Given a clear problem | Given a vague problem; turns it into a plan | Finds the problems nobody assigned |
| **Influence** | Their own code | Their team: reviews, standards, mentoring | Other teams: direction, shared standards |
| **Ambiguity** | Asks for clarity | Creates clarity for the team | Creates clarity for the org |
| **Typical story** | "I built X" | "I led X, chose Y over Z because…, and it cut A by B%" | "I saw teams kept hitting X, proposed Y, and got 4 teams to adopt it" |

### Leadership signals interviewers listen for
For each one, have one example (a story id) ready.

| Signal | What it sounds like | My example |
|---|---|---|
| Writing design docs | "I wrote a one-page design with options and trade-offs, then ran the review" | B1 (SMTP migration: design doc + ADRs, reviewed before the POC) |
| Prioritising tech debt | "I put a cost on the debt (incidents, slow deploys) and traded it against features" | ST18 (WCF → Web API, one endpoint at a time, ~20% of each sprint) |
| Build vs. buy | "I compared building, the vendor and doing nothing, on cost, risk and time" | ST4 (RegScale) |
| Estimating a project | "I broke it down, added a buffer for unknowns, and said what would change the estimate" | D4 (Splunk migration: broke down the scope, proposed a realistic date, met it) |
| Raising failure modes before anyone asks | "Before launch I asked what happens if the sync falls behind, and we added an alert" | B1 (tested rollback + alert before cutover), ST8 (index-lag alert), ST24 (post-deploy health checks) |
| Raising the bar | Standards, reviews, automation | ST11 |
| Growing others | Mentoring with a concrete result | ST11 |

### Quick check (answer in your own words, then we grade)
1. In one sentence each: what's the difference between senior and staff?
2. Pick one of your stories and say what would make it sound staff-level instead of senior.

---

<a id="s016"></a>

## 016 · Resume rewrite and positioning

Rewrite the resume itself, once the stories (002–011) and deep dives (013–014) are done, so every line matches a story you can tell. Back to [001-start-here](#s001). (The resume file itself is never stored in this repo.)

**Done when:** 2–3 resume variants are reviewed by 2–3 people, and profiles match.

### 1. Pick 2–3 target lanes
| Lane | Headline | Lead with | Status |
|---|---|---|---|
| Senior Backend / .NET | Senior Backend Engineer · .NET · Distributed Systems · Azure | Distributed systems at UPMC (ST8, ST10, ST14), Citrix cloud work | ⬜ |
| AI Engineer | Senior AI Engineer · .NET · Azure OpenAI · RAG and Agents | Azure OpenAI tools (ST6, ST13), Byte AI hybrid search and feed (ST19), the Phase 4 builds | ⬜ |
| Cloud / Platform (optional) | Senior Cloud Engineer · Azure · Kubernetes · FedRAMP High | FedRAMP High, cost savings, Kubernetes, policy-as-code (ST1–ST5) | ⬜ |

One headline per variant: the current one mixes four identities.

### 2. Fixes (from [012-resume-deep-dive](#s012))
- [ ] One title per variant (now: Senior Cloud Engineer / Senior Software Engineer / Senior Cloud Development Engineer).
- [ ] Add what's true but missing: lead developer of a 12-person team (ST11), the patient/member Saga sync (ST14).
- [ ] Lead with outcomes: e.g. the ~14K-resource inventory leads with what it fed (FedRAMP inventory), not "Windows Task Scheduler".
- [ ] Add numbers to UPMC bullets without any (front-end, Azure OpenAI, mentoring): requests/day, members served, team size.
- [ ] Shrink Accenture to 1–2 bullets; fix "two production applications — including…".
- [ ] Byte AI "~50 DAU": frame it honestly (solo build, live on the App Store); never inflate.
- [ ] "Angular and React … with Redux": make it accurate.
- [ ] Terraform as expertise: add work evidence or move it down.
- [ ] Trim skills per lane; match keywords to each job description.
- [ ] Add a portfolio repo under Projects (the Phase 4 builds: RAG service, agents, production AI).
- [ ] Plan section 10, "Claims to verify": add a claim only if it's true and you can defend it; otherwise drop it from your answers.

### 3. Checks
- [ ] ATS: single column, standard headings, the PDF text extracts cleanly.
- [ ] Defend every line: 60-second explanation + "how exactly?" + "what went wrong?" (012). Cut anything you can't defend.
- [ ] 2–3 reviewers, ideally engineers at target companies.
- [ ] LinkedIn, GitHub pinned repos (strongest first) and personal site match the resume.

---

<a id="s017"></a>

## 017 · Job search logistics

Start once the resume variants are ready ([016](#s016)). Applications take 2–6 weeks to reach an onsite, so send warm-up applications early and run the Phase 7 mocks in parallel. Back to [001-start-here](#s001).

**Done when:** a target list exists, referrals are requested, and the first applications are sent.

### 1. Target companies (tiered)
| Company | Tier (dream / target / warm-up) | Lane | Referral contact | Status |
|---|---|---|---|---|
| | | | | |

Apply to warm-up companies first, so the dream-company interviews come after practice.

### 2. Referral message (template)
> Hi <name>, I'm a senior engineer (.NET, distributed systems, Azure, GenAI) looking at the <role> role on <team>. <One line on why this team>. Would you be open to referring me, or to a 15-minute chat about the team? Resume attached. Thanks either way!

### 3. Application tracker
| Company | Role | Applied | Referral? | Stage (screen / loop / offer / rejected) | Next step | Date |
|---|---|---|---|---|---|---|
| | | | | | | |

### 4. Recruiter screen
- [ ] **Pitch:** the 90-second "tell me about yourself" from [011](#s011).
- [ ] **Salary expectations:** a range based on level data, or deflect ("I'd like to learn more about the level first; what's the band?"). See [018](#s018).
- [ ] **Timeline:** when you can start; other processes in flight (creates urgency, never lie).
- [ ] **Why are you looking, and why now?** A real reason tied to the role (A3); "open to new things" is a soft reject.
- [ ] **Current stack and day-to-day role:** C#/.NET version, Azure, databases, what I own (one line each).
- [ ] **Target level:** senior; what I'm looking for next (A4).
- [ ] **Work authorization and sponsorship:** now and in the future; have the answer ready.
- [ ] **Remote / hybrid / onsite:** office days, relocation, time-zone overlap.
- [ ] **Notice period** and earliest start date.
- [ ] **Quick craft check:** a recruiter may ask "how do you ensure code quality?" or similar; give the 30-second version of P1–P5 in [010](#s010).
- [ ] **Ask:** which rounds the loop has (AI-assisted coding? code review? product architecture? behavioral?), and the level they're hiring for.

---

<a id="s018"></a>

## 018 · Compensation and negotiation basics

Needed at the recruiter screen (expectations) and again at the offer. Back to [001-start-here](#s001).

### The parts of an offer
| Part | What it is | Negotiable? |
|---|---|---|
| **Level** | Senior vs. staff; sets the band for everything below | Yes, and it matters most: argue it with your scope stories ([015](#s015)) |
| **Base salary** | Fixed yearly pay | Yes, within the band |
| **Bonus** | Yearly target % | Sometimes |
| **Equity** | RSUs (public companies) or options (startups), vesting over ~4 years | Often the most room |
| **Sign-on bonus** | One-time cash | Often, especially to cover a bonus or equity you'd lose by leaving |

### Rules
1. **Don't name a number first** if you can avoid it; ask for the band. If you must, give a researched range (levels.fyi, peers) with your target at the bottom of it.
2. **Get everything in writing,** with the total yearly value (base + bonus + equity per year).
3. **Competing offers are your strongest lever.** Time your processes so offers land close together.
4. **Ask, don't demand:** "Is there flexibility on the equity? Company X is at <number>."
5. **Negotiate once, on everything together** (level, base, equity, sign-on), not one item at a time.
6. **Timing:** ask for a few days to decide; don't accept on the call.
