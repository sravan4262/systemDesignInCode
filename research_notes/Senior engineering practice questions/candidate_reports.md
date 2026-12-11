# Candidate & recruiter reports: "how do you..." practice questions in recruiter / hiring-manager screens (senior backend / .NET / cloud, 2025–2026)

Research date: 2026-12-10. About 17 searches and fetches. **Main caveat up front:** Reddit, Glassdoor full pages and most Blind threads could not be reached, so very few verbatim candidate transcripts that use "how do you..." wording turned up. Most of the material comes from (a) a few first-person candidate write-ups (Medium, PracHub, LeetCode, Jointaro), (b) hiring-manager posts (LeadDev, IEEE Spectrum), and (c) prep-vendor syntheses (techinterview.org, Formation, PracHub guides, Karat). Prep vendors sell interview prep, so their question lists and percentages are claims, not audited data.

Frequency legend (my count of how many *distinct* sources reached in this research mention the question or theme. This is not a statistical survey):
- **[High]** 4+ sources
- **[Med]** 2–3 sources
- **[Low]** 1 source

---

## Q1. Which "how do you..." questions do candidates report from recruiter / hiring-manager screens?

### Takeaway
Recruiter screens hardly ever ask "how do you..." engineering-practice questions. They cover motivation, background or level fit, compensation, timeline and work authorization. The "how do you..." practice questions (code quality, tech debt, working with PMs, AI use) come up in the **hiring-manager screen**. They are often asked as a hypothetical ("how do you handle X?") and then followed by "do you have a story like that?"

### Cited Findings

**Recruiter screen (20–30 min, usually a non-engineer).** It has about 4–5 yes/no boxes: interest/motivation, level/background fit, comp alignment, timeline, work authorization and communication. A "light technical check" is usually resume verification ("the posting is heavy Go, how much have you written?") and "rarely decides the outcome on its own." (Sep 5, 2026) — [techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)
- Typical recruiter questions: "Why are you looking? / Why this company?", "Walk me through your background", "What are your expectations?", "When could you start? Other processes?", "Are you authorized / need sponsorship?" — [techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/) **[High: also Formation, tekrecruiter, kindatechnical]**
- Recruiters assess role alignment, narrative coherence, "decision clarity" (why now, why this kind of role) and whether complex experience is explained simply. (Feb 2, 2026) — [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews)

**Hiring-manager screen:** behavioral, covering scope and ownership, prioritization and trade-offs, how technical decisions are communicated, cross-functional partnership, and growth and influence. Seniors are judged more on leadership, conflict resolution, influencing direction, tying work to business goals, mentorship and feedback. (Feb 2026) — [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews)

**"How do you..." questions reported or recommended (excluding "tell me about a time", system design and DSA):**

| Question (as reported or close paraphrase) | Freq | Where it showed up |
|---|---|---|
| How do you work with / disagree with a PM? ("If a PM proposes a requirement and you clearly disagree, how do you handle it? Do you have a story like that?") | **[Med]** | Docker Senior SWE hiring-manager chat, Nov 13, 2026, first-person — [PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed). Cross-functional partnership listed as a core hiring-manager dimension — [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews) |
| How do you use AI tools in your work? / How do you decide when to use AI vs. write it yourself? | **[High]** | [techinterview.org, May/Jun 2026](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/); [IEEE Spectrum, Feb 2026](https://spectrum.ieee.org/ai-tools-interviews); [LeadDev, Oct 2025](https://leaddev.com/ai/why-expect-candidates-ai-hiring-process); [Interview Guys](https://blog.theinterviewguys.com/?p=10683); [Formation, May 2026](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers) |
| How do you review AI-generated code? ("Walk through how you reviewed an AI-generated PR last week") | **[Med]** | [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/) ("increasingly common"); [Formation, May 2026](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers) ("how you decide what to trust, what to verify, and how closely to review AI-assisted work"); [PracHub guide](https://prachub.com/resources/how-to-review-ai-generated-code-in-a-technical-interview-bugs-tests-security-and-trade-offs) |
| How do you manage / handle technical debt? / How do you balance tech debt vs. features? | **[Med]** | Blind FAANG hiring-manager AMA asked "How do you manage tech debt?" (2017, old) — [Blind](https://www.teamblind.com/post/ama-request-fang-hiring-managers-vq37pdwq); hiring-manager prompt on balancing debt vs. features — [Fishbowl](https://www.fishbowlapp.com/post/how-do-you-evaluate-a-candidates-ability-to-balance-addressing-technical-debt-with-delivering-new-features-i-find-this); "How do you balance short-term deliverables with long-term technical strategy?" — [daily.dev](https://daily.dev/blog/technical-debt-considerations-hiring-software-engineers/); SocialTalent senior question bank has a "Trade-off decision-making (tech debt, build vs buy)" dimension — [SocialTalent](https://www.socialtalent.com/?p=95562) |
| How do you ensure code quality (across multiple projects / in a team)? | **[Med]** | "How do you ensure you maintain high-quality coding while working on various projects at once?" — [Indeed](https://ca.indeed.com/career-advice/interviewing/senior-developer-interview-questions); "Code quality & review" dimension — [SocialTalent](https://www.socialtalent.com/?p=95562); .NET-specific: unit testing practices, API versioning and security management asked at a Senior .NET panel (Glassdoor, May 2025, via search snippet only) — [Glassdoor](https://static.glassdoor.de/Interview/senior-net-developer-interview-questions-SRCH_KO0,20_IP49.htm) |
| How do you test / what does your CI/CD look like (Azure App Service / AKS, blue-green, health checks)? | **[Low]** | Senior .NET guide (vendor) — [startup.jobs](https://startup.jobs/interview-questions/senior-net-developer) |
| How do you handle production incidents / on-call? | **[Low]** | "Production operations & incident response" dimension — [SocialTalent](https://www.socialtalent.com/?p=95562) |
| How do you mentor / influence without authority? | **[Med]** | [SocialTalent](https://www.socialtalent.com/?p=95562); [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews) (senior expectations) |
| How do you think about cost (incl. the cost of running AI-assisted code / inference)? | **[Low]** | Claimed in a 2026 prep-site roundup ("hiring managers now ask candidates to estimate the cost of running AI-assisted code in production"). Single, unverified — surfaced via search on [techinterview.org](https://www.techinterview.org/post/3233475366/domain-expertise-vs-ai-fluency-senior-interview-2026/) / [dev.to](https://dev.to/contextual_e058ba21d87c47/how-to-prepare-for-a-senior-developer-interview-in-2026-584p) results |

**Hiring-manager screen formats from first-person reports:**
- Workday Senior SWE (Jul 2025): the hiring-manager round was a behavioral interview with a director, "centered around situational challenges and decision-making." Topics included conflict handling and tight deadlines; the candidate used STAR. — [Medium](https://medium.com/@vigneshwiki07/workday-senior-software-engineer-interview-experience-2025-full-stack-engineer-1725db3aed8d)
- Microsoft Senior (Dec 2025, L64 offer): the first screen was with the hiring manager and was "mostly background and product questions." — [PracHub](https://prachub.com/interview-experiences/microsoft-senior-software-engineer-interview-experience-a-level-64-offer-that-still-fell-short)
- Motive Senior (Oct 2025): the hiring manager unexpectedly asked for an LLD problem partway through a behavioral round. — [LeetCode Discuss](https://leetcode.com/discuss/post/7304625/)
- Docker Senior (Nov 2026): a 1-hour hiring-manager call with "a lot" of behavioral questions and deep dives into past experience, followed by a rate-limiter coding round where AI was allowed. — [PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)
- PracHub company guides tell candidates to bring 3–4 project stories and to *ask* about tech debt, deployment frequency and how AI features are judged. The hiring-manager conversation is "conversational." — [PracHub API Group guide](https://prachub.com/interview-guide/api-group-software-engineer-interview-questions-guide-2026)

### Inferences
- In practice, "how do you X?" in a hiring-manager screen is a doorway to a story. The Docker report shows a hypothetical immediately followed by "do you have a story like that?" Candidates should answer with their *process* (2–3 sentences) plus *one concrete example*.
- The most commonly reported practice areas are: working with PM/stakeholders, tech debt vs. features, code quality/review, and (new) AI tool use and review of AI output. Incidents/on-call and mentoring follow.
- For .NET/enterprise shops, the screens seem to lean more on concrete practices (unit testing, API versioning, security, CI/CD to Azure) than on abstract philosophy. This rests on thin evidence: one Glassdoor snippet and vendor guides.

### Gaps
- No Reddit or full Glassdoor/Blind threads could be read, so there is no real frequency count from candidate reports. The frequencies above count sources, not interviews.
- No first-person report was found that quotes "How do you ensure code quality?" or "How do you handle technical debt?" as asked verbatim in a 2025–2026 screen. These appear mostly in question banks and hiring-manager guidance.
- No .NET-shop-specific (Microsoft partner / enterprise consultancy) hiring-manager-screen transcripts were found.

---

## Q2. What do recruiters / hiring managers say they listen for, and what made answers fail?

### Takeaway
They listen for scope and ownership stated concretely (with a number), clear trade-off reasoning, and the ability to explain decisions. On AI questions in particular, they listen for judgment and verification, not speed. Answers fail when they are vague or generic, list responsibilities instead of impact, mix up "I" and "we", rely on process ("we have code review"), or (for AI) can't explain the code that was accepted.

### Cited Findings
**Recruiter screen:**
- The background pitch should take 90 s–2 min, lead with current work and include one result with a number. "I led the migration off a monolith" alone is "forgettable." — [techinterview.org, Sep 2026](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)
- Red flags: trashing an employer; comp far outside the band; "can't separate personal contributions from the team's"; vague about why leaving; rambling, interrupting or being defensive. "I'm open to new things" is a soft reject. — [techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)
- Comp misalignment is "one of the most common reasons a screen ends in a reject." Refusing to give any number "reads as difficult." — [techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)
- Recruiters ignore titles and listen for scope (owning a service end to end, on-call, a measurable outcome), not "senior for 3 years." — search summary of [techinterview.org](https://www.techinterview.org/post/3233476085/what-recruiters-score-on-the-phone-screen/)
- Failure modes: listing responsibilities instead of impact; going into technical detail too early; underselling leadership; "safe but empty" motivation answers; assuming recruiters don't understand senior work; "jumping between details without a throughline." — [Formation, Feb 2026](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews)

**Hiring-manager screen:**
- "Strong interviews feel like working sessions. Weak ones feel like performances." "Vague or generic answers create uncertainty, even if everything else looks strong." Rehearsed answers signal the wrong kind of preparation. — [Formation](https://formation.dev/blog/a-guide-to-swe-recruiter-screens-and-hiring-manager-interviews)
- Tech debt: the "strong" sample treats debt as an investment, with a dedicated backlog reviewed regularly and a fixed share of each sprint. The "poor" sample is "We rely on our senior developers to maintain quality standards during code reviews" (process or people alone, no system). — [SocialTalent](https://www.socialtalent.com/?p=95562) (employer-side question bank, undated)
- Tech debt vs. features: strong answers show how the candidate communicated risk to stakeholders. — [Fishbowl](https://www.fishbowlapp.com/post/how-do-you-evaluate-a-candidates-ability-to-balance-addressing-technical-debt-with-delivering-new-features-i-find-this)
- Working with a PM: the Docker candidate froze because their team had no PM, and the interviewer skipped the question. The lesson was to prepare a PM/stakeholder-disagreement example in advance, even from an adjacent role. — [PracHub, Nov 2026](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)

**AI-usage questions:**
- Hiring manager Dennis Nerush asks "Looking back at this solution, where could AI have been used effectively?" and has candidates explain how they decided to use AI in their take-home. He listens for iteration and refinement (not accepting the first output), understanding generated boilerplate well enough to modify it, and explained decisions (e.g., improving AI-suggested error handling for rate limits and timeouts). Red flags: "the AI wrote that part," over-engineering because the AI suggested it, hardcoded secrets, missing error handling. (Oct 1, 2025) — [LeadDev](https://leaddev.com/ai/why-expect-candidates-ai-hiring-process)
- Interviewers asked "why he accepted or rejected certain AI suggestions and how he decided when AI helped versus added work." About 1 in 5 candidates couldn't explain their working solutions. Blind acceptance is "the fastest way to fail," and refusing AI on principle "may signal rigidity." The underlying question is "Would I trust this person to make good decisions when things get messy?" (Feb 11, 2026) — [IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews)
- "Speed alone doesn't tell an interviewer much." Interviewers want to hear how you scale review to risk and catch architecture drift and missed edge cases. "Saying 'we'll validate the output' isn't specific enough." (May 21, 2026) — [Formation](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers)
- "Strong answers cite specific examples with technical detail." The failure categories to name are plausible-but-wrong code, hallucinated APIs, missed edge cases (null, off-by-one, concurrency), unneeded defensive code, and stale framework patterns. — [techinterview.org, May 2026](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)
- Career-coach advice: name 2–3 specific tools with concrete examples and describe outcomes. "I use AI for everything" signals inexperience. Show you can work without AI and that you never push AI code without testing and manual review. — [Interview Guys](https://blog.theinterviewguys.com/?p=10683) (coaching blog; one unsourced "70%" stat in it should be ignored)
- The reviewer owns what they approve, in production, incidents, audits and postmortems. Run tests and static analysis first, then check edge cases and fit with the architecture. Review generated tests too, because they can share the code's mistakes. — [GitHub Docs](https://docs.github.com/en/copilot/tutorials/review-ai-generated-code); [Formation](https://formation.dev/blog/reviewing-ai-generated-code); [Addy Osmani](https://addyosmani.com/blog/treat-ai-generated-code-as-a-draft/)

### Inferences
- One answer shape works across all the "how do you..." questions: **principle → concrete mechanism → one real example with a number → trade-off or when you'd break the rule.** Process-only answers ("we do code reviews", "we allocate 20%") without a decision or example are the common failure.
- For AI questions, the winning signal is *calibrated trust*: where you use AI, where you don't, how you verify, and that you own the result. The losing signals are "speed", "everything", and being unable to explain accepted code.

### Gaps
- No recruiter-authored LinkedIn posts with first-hand "what I listen for" quotes were retrieved (LinkedIn content was not fetchable).
- The SocialTalent and Indeed sample answers are employer or career-site illustrations, not reported real answers.

---

## Q3. What's new or trending in 2025–2026?

### Takeaway
The clear new theme is **AI usage and the review of AI output**. It now appears as its own hiring-manager question ("how do you use AI / when do you not / how do you review AI-generated PRs") and in AI-allowed coding rounds (Meta, Rippling, Google, Docker, Zapier, Canva). Secondary trends, with weaker evidence: judgment and ownership over speed, product judgment around AI features, and cost awareness (including inference cost).

### Cited Findings
- Meta, Rippling and Google have begun allowing AI assistants in technical sessions. (Feb 2026) — [IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews). Meta and Factory permit AI use. — [IEEE Spectrum](https://spectrum.ieee.org/technical-interview-ai-arms-race)
- Docker's Senior SWE loop (Nov 2026) included a rate-limiter coding round "with AI allowed." — [PracHub](https://prachub.com/interview-experiences/docker-senior-software-engineer-interview-experience-hiring-manager-chat-then-a-rate-limiter-coding-round-with-ai-allowed)
- Policies are split. Zapier expects transparent AI use while interviewing ([Built In](https://builtin.com/articles/zapiers-guide-using-ai-during-interview-process)). Sonar treats AI coding as a skill but bans AI during the hiring-manager call ([Sonar](https://www.sonarsource.com/de/legal/ai-use-guidelines-for-interviewing/)). Canva publishes guidance ([Canva](https://www.canva.dev/blog/engineering/ai-interview-success/)).
- Contrast with late 2024: Woven reported that "fewer than 5%" of customers allowed GenAI in live coding or final rounds, and 7–25% of candidates used GenAI where it was banned. (Dec 3, 2024) — [Pragmatic Engineer](https://newsletter.pragmaticengineer.com/p/how-genai-changes-tech-hiring). This shows how quickly the shift happened between 2024 and 2026.
- Karat (survey of 400 engineering leaders) says interviews must assess "judgement, adaptability, and AI fluency," not only correct answers. — [Karat, 2026 trends](https://karat.com/engineering-interview-trends-2026/)
- New AI-era hiring-manager prompts: "Walk through how you reviewed an AI-generated PR last week", "Show me a time AI-generated code looked correct but was wrong", "How do you decide when to use AI vs write it yourself?" — called "increasingly common." (May 2026) — [techinterview.org](https://www.techinterview.org/post/3233475092/reviewing-ai-generated-code-skills/)
- Senior expectations are shifting toward product judgment (what the model should and shouldn't own), AI-shaped failure modes, and "review and judgment as leverage." (May 2026) — [Formation](https://formation.dev/blog/5-ways-ai-is-changing-what-interviewers-expect-from-senior-engineers)
- Counterweight: one 2026 guide argues domain depth still dominates for senior ICs (roughly 50/50 with AI fluency) and says over-performing AI fluency to cover shallow depth backfires. — [techinterview.org](https://www.techinterview.org/post/3233475366/domain-expertise-vs-ai-fluency-senior-interview-2026/)
- A prep vendor claims 68% of new onsite rounds involve AI collaboration or AI-system debugging (methodology unverified). — via search of [dev.to/prachub](https://dev.to/prachub/we-analyzed-2500-tech-interviews-in-2026-here-is-exactly-what-faang-is-asking-now-4a7l)
- About 65% of hiring managers say AI-enhanced applications make skills harder to verify. This came from a survey cited in a search summary; the primary source was not retrieved, so treat it as unconfirmed.
- Cost awareness: one 2026 prep source claims hiring managers ask candidates to estimate the cost of running AI-assisted code in production. It is single-source and unverified (see Q1 table).

### Inferences
- Expect at least one AI question in nearly every 2026 hiring-manager screen. Prepare a 60-second answer covering: tools used, where they help (boilerplate, tests, exploration), where you don't trust them, how you verify (tests, static analysis, reading every line, scaling review to risk), plus one concrete "AI was confidently wrong" catch.
- "Ownership" is increasingly framed as "you own what you approve, including AI-generated code," which merges the code-quality and AI-review questions into one theme.
- For cloud/.NET roles, cost awareness (Azure spend, right-sizing, LLM token cost) is plausible but thinly evidenced. Prepare a short answer without overinvesting.

### Gaps
- No hard data on how often AI-usage questions appear in hiring-manager screens specifically, as opposed to coding rounds.
- No evidence was found on whether enterprise/.NET shops (banks, consultancies, Microsoft partners) ask AI-usage questions as often as big tech and startups.
- No first-person 2025–2026 candidate report was found in which "cost awareness" or "how do you handle cloud cost" was asked in a screen.
