# Senior backend/cloud technical questions: Cloud/Azure, Containers & Kubernetes, CI/CD & DevOps, AI/LLM engineering

**How the frequency labels work.** I didn't find a survey that counts how often each question comes up. Labels are based on how many independent compilations, guides or primary docs I checked that contain the question:
- **Very common:** in 3 or more sources, or used as the opening question of a section.
- **Common:** in 2 sources.
- **Occasional:** in 1 source.

Treat the labels as relative signals, not measured rates. Most sources are prep sites (DataCamp, Second Talent, techinterview.org, Toptal, GitHub cheat sheets). Microsoft Learn and OWASP are the primary sources. I found no usable firsthand reports from Reddit or Blind for these topics.

---

## Which questions recur most (A: Cloud/Azure, B: Containers & Kubernetes, C: CI/CD & DevOps, D: AI/LLM)

### Takeaway
Some questions appear in almost every source:
- **Cloud:** "Which compute service and why", managed identity instead of secrets, private endpoints, and multi-region DR driven by RPO/RTO.
- **Kubernetes:** liveness vs readiness, how a zero-downtime rollout works, and Service types/Ingress.
- **DevOps:** deployment strategies, zero-downtime database migrations (expand/contract), and Terraform state.
- **AI (2025–2026):** the RAG pipeline (chunking, embeddings, hybrid search, re-ranking), evals, hallucinations, prompt injection, and tool calling and agents.
- **Newer AI topics:** MCP, agent cost budgets, and how you use AI coding assistants.

### Cited Findings

#### A. Cloud / Azure

Questions (as an interviewer phrases them):
- **Very common:** "How do you choose between App Service, Container Apps, Functions and AKS?"
  - Sources: [Second Talent (Oct 2026)](https://www.secondtalent.com/interview-guide/azure/); [golinuxcloud](https://www.golinuxcloud.com/azure-developer-interview-questions/); [Final Round AI](https://www.finalroundai.com/blog/azure-cloud-engineer-interview-questions). Primary reference: [MS Learn compute decision tree (updated 2026-11-13)](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree).
  - Microsoft Learn's framing is the control vs. operational overhead trade-off:
    - App Service: low overhead, deployment slots.
    - Functions: very low overhead, event-driven, Consumption/Flex Consumption plans.
    - Container Apps: Kubernetes-based but no access to the Kubernetes API; scale rules and revisions.
    - AKS: full Kubernetes API, high overhead, at least 6 nodes in production (3 system + 3 user).
    - Source: [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree).
  - Follow-ups:
    - "Which Functions hosting plan for a new app?" Senior note: default to Flex Consumption. [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
    - "What concrete reason would make you move to AKS?" [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Very common:** "What are managed identities? When do you use user-assigned over system-assigned?" and "How should a pod in AKS authenticate to Azure services?"
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
  - Senior answer: use managed identity so nothing secret is stored. Use user-assigned identity when resources are recreated, so role assignments survive.
  - AKS: Workload Identity, where the service account token is exchanged for an Entra token. Pod-managed identity is deprecated: mentioning it "signals outdated knowledge" (deprecated 2022; add-on supported until Sept 2025).
  - Sources: [Second Talent](https://www.secondtalent.com/interview-guide/azure/); search summary of the same guide.
- **Common:** "How should an app get secrets from Key Vault?"
  - Senior answer:
    - Grant the narrowest data-plane role.
    - Azure RBAC is the default for new vaults from API version 2026-02-01.
    - Switching from access policies to RBAC can cause an outage if role assignments are missing.
    - Best of all, remove secrets entirely.
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Occasional:** "What is the difference between an app registration and an enterprise application (service principal)?" and "How does mandatory MFA affect automation/pipelines?"
  - Answer: move pipelines to a service principal or managed identity with workload identity federation.
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Common:** "Private endpoint vs service endpoint?" and "An App Service must call a DB with no public access and also be private itself. What do you configure?"
  - Senior answer: inbound uses a private endpoint on the app; outbound uses VNet integration. Private DNS zones are required, and a missing zone is the usual cause of failure.
  - Sources: [Second Talent](https://www.secondtalent.com/interview-guide/azure/). VNet basics also appear in [Toptal](https://www.toptal.com/developers/devops/interview-questions) ("What is a VPC or VNet?").
- **Occasional:**
  - "How do NSGs, Azure Firewall and hub-and-spoke fit together?"
  - "Why can a new VM no longer reach the internet by default?" (default outbound access was removed).
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Common:** "How does Container Apps scale, and what is a revision?" Answer: KEDA scale rules, scale to zero, revisions.
  - Sources: [Second Talent](https://www.secondtalent.com/interview-guide/azure/); [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- **Very common** (in senior loops): "How would you design an Azure app to survive a region outage?" and "Availability sets vs availability zones?"
  - Senior answer:
    - Start from the RTO/RPO targets, because they drive cost.
    - Choose active-passive or active-active, and match the data layer to that choice.
    - A failover you haven't tested is not a design.
    - Zones protect against datacenter failure; availability sets protect against rack and maintenance failures.
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
  - Fact worth quoting: every Azure compute platform is regional, so multi-region needs an external router (Front Door or Traffic Manager) in front of multiple deployments. [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
  - Follow-up: "Compare Load Balancer, Application Gateway, Front Door and Traffic Manager." [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Common:** "How would you cut the Azure bill for a running system?"
  - Senior answer: measure first (Cost Management, budgets), then apply reservations, Spot, auto-pause, lifecycle rules and Hybrid Benefit. Watch egress and NAT gateway charges.
  - Follow-up: "DTU vs vCore for Azure SQL?"
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Occasional** (adjacent, but asked):
  - "Service Bus vs Event Grid vs Event Hubs?"
  - "Peek-lock / dead-letter queue?"
  - "Azure RBAC vs Azure Policy?"
  - "How do you instrument with Application Insights?"
  - "What happens to in-process .NET Functions?"
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Senior expectation:** push back on bad patterns (for example, long-lived connection strings in app settings) and propose managed identity, private endpoints and IaC. Senior loops also cover landing zones, cost governance and cross-team standards. [Second Talent, via search summary](https://www.secondtalent.com/interview-guide/azure/)

#### B. Containers & Kubernetes

- **Very common:** "What's the difference between liveness and readiness probes?"
  - Sources: [DataCamp (updated 2026-06-03)](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org 2026](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/); [Plain English 35 scenarios](https://aws.plainenglish.io/kubernetes-interview-questions-and-answers-35-production-scenarios-senior-backend-engineers-should-dd5aba4a9caa) (search snippet; the page returned 403); [roadmap.sh](https://roadmap.sh/questions/kubernetes)
  - Follow-ups:
    - "A slow-starting app keeps getting killed. Why?" Fix: a startup probe.
    - "Should liveness check the DB?" No. If the DB is down, the pod restarts forever instead of leaving rotation.
    - Source: Plain English snippet, via search.
- **Very common:** "How do you perform rolling updates and rollbacks?" and "How do you implement zero-downtime deployments in Kubernetes?"
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
  - Follow-up: "How do maxSurge/maxUnavailable affect capacity?" Senior answer: pair readiness probes with the rollout; know `rollout undo`. [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Very common:**
  - "What is a Service and why is it needed? What Service types exist?"
  - "What is an Ingress?"
  - "Gateway API vs Ingress?" (newer)
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Very common:** "What are the core objects? Pod vs Deployment? Deployment vs StatefulSet?"
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Common:** "How does Kubernetes autoscaling (HPA) work?"
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); senior scenario from the Plain English snippet: "metrics-server down during a traffic spike."
  - On AKS, the HPA works alongside the cluster autoscaler. [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- **Common:** "What's the role of ConfigMaps and Secrets?" and "How do you handle secrets?"
  - Senior signal: Secrets are only base64-encoded, not encrypted at rest by default. Mitigate with etcd encryption or an external secrets manager plus an operator (on Azure, Key Vault via the CSI driver or Workload Identity).
  - Sources: [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/); [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions) ("How do you encrypt Kubernetes secrets in etcd?")
- **Common:** "Requests vs limits? What happens if a pod exceeds its memory limit?" (OOMKilled)
  - Senior signal: set memory limit equal to request; CPU limit can be above request for burst.
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Common:** "Name three typical pod errors and how you fix them" (CrashLoopBackOff, ImagePullBackOff, Pending) and "How do you debug a pod?"
  - Scenario questions:
    - "Deployment fails after an upgrade."
    - "URL fails to connect."
    - "Pods stuck Pending."
  - Source: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions)
- **Common:** "Image vs container? CMD vs ENTRYPOINT? What is a multi-stage build and why?"
  - Expected points: layer caching (put rarely changing layers first) and smaller images with less attack surface.
  - Source: [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Common:** "How would you do blue-green or canary deployments in Kubernetes?"
  - Sources: [Toptal](https://www.toptal.com/developers/devops/interview-questions) ("Describe some deployment patterns"); search hit on a K8s question list.
  - None of the K8s sources I read gave a substantive canary answer. The usual answer (an ingress or service mesh splitting traffic by weight, Argo Rollouts or Flagger) is general knowledge, not sourced here.
- **Occasional:**
  - Sidecars and native sidecars, init containers, PodDisruptionBudgets/HA, taints/tolerations, network policies, multi-tenancy (namespaces, ResourceQuota).
  - "How do you upgrade an AKS cluster without downtime?"
  - Sources: [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions); [Toptal](https://www.toptal.com/developers/devops/interview-questions); [Second Talent](https://www.secondtalent.com/interview-guide/azure/)

#### C. CI/CD & DevOps

- **Very common:** "Describe deployment patterns: rolling vs blue-green vs canary" and "How do you achieve zero-downtime releases?"
  - Sources: [Toptal](https://www.toptal.com/developers/devops/interview-questions); [DataCamp DevOps](https://www.datacamp.com/blog/devops-interview-questions); [KodeKloud 2026](https://kodekloud.com/blog/devops-interview-questions/)
  - Azure angle: App Service and Functions use deployment slots; Container Apps uses revisions (traffic split); AKS uses rolling updates. [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- **Very common** (as a follow-up to deployments): "How do you change the DB schema without downtime?" and "What challenges exist when creating pipelines?"
  - Toptal's answer: database migrations and new features are the main risks. Use backward-compatible migrations and feature flags so app rollback doesn't depend on the DB, and use migration tools that support rollback. [Toptal](https://www.toptal.com/developers/devops/interview-questions)
  - Expand/contract (parallel change): expand (add new structures, nothing removed), migrate/backfill, contract (remove the old structure only once no clients use it). Each phase can be rolled back on its own.
    - Sources: [MS Azure SQL devblog, Sept 2026](https://devblogs.microsoft.com/azure-sql/schema-change/); [Prisma docs](https://www.prisma.io/docs/orm/prisma-migrate/workflows/expand-and-contract); [Encore, Nov 2026](https://encore.dev/articles/expand-contract-migrations)
  - Follow-ups:
    - "Rename a column live. Walk me through it."
    - "How do you know no readers remain before contracting?"
    - "Dual writes vs backfill?"
    - These are inferred from the expand/contract sources; I found no interview list that phrases them verbatim.
- **Common:** "CI vs continuous delivery vs continuous deployment?" [Toptal](https://www.toptal.com/developers/devops/interview-questions); [DataCamp DevOps](https://www.datacamp.com/blog/devops-interview-questions)
- **Common:** "What is IaC? How do you manage Terraform state?"
  - Senior answer: separate state per environment, remote state with locking, workspaces only for short-lived environments, `plan` in CI, and policy checks.
  - Sources: [startup.jobs DevOps Architect](https://startup.jobs/interview-questions/devops-architect); [KodeKloud](https://kodekloud.com/blog/devops-interview-questions/) ("interviewers often probe Terraform state beyond basics"); [Toptal](https://www.toptal.com/developers/devops/interview-questions)
- **Occasional** (Azure-specific): "Bicep, ARM templates or Terraform?" [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Common:** "How do you roll back a bad release?" and "What are feature flags for?"
  - Expected answer: decouple deploy from release, and use flags as a kill switch. Flag hygiene (removing stale flags) is a senior touch.
  - Source: [Toptal](https://www.toptal.com/developers/devops/interview-questions). Phrasing of flag hygiene is my inference.
- **Occasional:** "Describe a centralized logging solution" and "Design a self-healing service." [Toptal](https://www.toptal.com/developers/devops/interview-questions)

#### D. AI/LLM engineering for backend engineers (2025–2026 sources)

- **Very common:** "Explain how RAG works" and "Why RAG instead of fine-tuning?"
  - Strong answer: walk through ingest, retrieve, augment, generate. Freshness favors re-indexing over retraining. Evaluate retrieval and generation separately.
  - Sources: [UPenn Career Services 2026 guide](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/) (asked at Sierra); [GitHub AI-eng cheat sheet](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); [DataCamp RAG](https://www.datacamp.com/blog/rag-interview-questions)
- **Very common:** "What chunking strategies exist? How do you choose chunk size? Fixed vs semantic vs recursive?"
  - Sources: [GitHub cheat sheet](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); AI-engineer guides via search ([levelup](https://levelup.gitconnected.com/the-ai-engineer-interview-guide-i-wish-i-had-fca327c7e212))
  - Follow-up: "Overlap causes redundant results. What do you do?" [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **Very common:** "What is an embedding? What does semantic similarity mean?"
  - Follow-ups:
    - "Cosine vs dot product vs Euclidean?"
    - "How does ANN/HNSW work?"
    - "HNSW vs IVF vs flat?"
  - Sources: [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/); [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **Common:** "What is hybrid search, and why is it better than pure vector search?" and "What does re-ranking add?" [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **Occasional:** "How do you handle embedding drift or a new embedding model with different dimensions?" Expected answer: re-embed and dual-index. [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **Very common:** "How do you improve poor retrieval quality?" and "Vector search returns irrelevant results despite high similarity. Why?"
  - Debugging rule: most wrong answers come from broken retrieval, so isolate each stage first.
  - Sources: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); a candidate's LinkedIn post (via search); levelup guide (via search)
- **Very common:** "What are hallucinations, and how do you mitigate and measure them?" and "The RAG system hallucinates despite having the right context. How do you fix it?"
  - Strong answer: separate confidence from correctness. Layer mitigations: retrieval with citations, abstention ("I don't know"), verification, routing to a human. Then re-run the eval to confirm the error rate dropped.
  - Sources: [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/) (asked at Anthropic for ML engineers); [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
  - Follow-up: "How do you handle questions the knowledge base can't answer?" (LinkedIn candidate report, via search)
- **Very common:**
  - "How would you evaluate an LLM feature when there's no single correct answer?"
  - "How do you catch regressions when you change a prompt or swap a model?"
  - "How do you evaluate RAG (faithfulness, relevance, context precision/recall)?"
  - Sources: [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/); [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); levelup (via search)
  - Follow-up: "What does LLM-as-a-judge do, and what are its failure modes?" Strong answer: validate the judge against human labels. [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/)
- **Very common:** "What is prompt injection? Direct vs indirect? How do you defend against it?" and "Your agent reads untrusted emails or web pages and can call tools. How do you defend it?"
  - Sources: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); levelup/dev.to guides (via search)
  - OWASP LLM01:2025 defenses:
    - Constrain model behavior in the system prompt.
    - Enforce output formats with deterministic code.
    - Filter inputs and outputs.
    - Least-privilege credentials, with privileged functions run in code rather than exposed to the model.
    - Human approval for high-risk actions.
    - Separate and label untrusted content.
    - Adversarial testing.
    - Source: [OWASP GenAI LLM01:2025](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
- **Common:** "What are guardrails? How do you implement input/output guardrails and guardrails for agent actions?"
  - Strong answer: frame it as risk management, not a list of filters.
  - Sources: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/) ("How do you approach GenAI safety?")
- **Very common:**
  - "What is an AI agent, and how does it differ from a single LLM call?"
  - "What is tool use / function calling?"
  - "Structured output vs function calling?"
  - "How does the agent loop decide when to stop?"
  - Source: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions). UPenn reports agent design as "now a standard prompt" at agent-focused companies. [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/)
  - Follow-ups (all from [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)):
    - "The agent picks the wrong tool. Fix it."
    - "It picks the right tool but passes the wrong parameters."
    - "It's stuck in an infinite loop."
- **Common** (rising): "What is MCP and what problem does it solve?" and "How does MCP differ from function calling?"
  - Answer: function calling is how the model chooses and formats a call; MCP is the standard for how the app connects to and discovers external tools and data.
  - Follow-ups:
    - "Tools vs resources vs prompts?" ("tools act, resources inform, prompts guide")
    - "MCP vs A2A?"
    - "How do you secure and auth an MCP server?"
  - Sources: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); [DataCamp MCP questions (updated July 2026)](https://www.datacamp.com/blog/mcp-interview-questions); [hirist](https://www.hirist.com/blog/top-mcp-interview-questions-answers-ai-agents-tool-calling/) (via search). Backend developers get the server/API side of MCP; AI engineers get agent questions (via search summary).
- **Very common:** "Your LLM costs are too high. Reduce them without hurting quality" and "How do you estimate the cost of an AI feature?"
  - Related questions:
    - "Why does token count drive both cost and context limits?"
    - "p99 latency doubled after a deploy. Diagnose."
    - "How do you enforce per-task token budgets for agents?"
  - Sources: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/)
  - Expected topics: model routing, fallbacks, rate limiting, graceful degradation, provider redundancy. (Search summary of AI-engineer guides.)
- **Common:** "How do you use AI coding assistants in your work? How do you make sure the output is correct and secure?" (also asked live in AI-allowed coding rounds)
  - What evaluators look for:
    - Decision-making process, not only correctness ([IEEE Spectrum](https://spectrum.ieee.org/ai-tools-interviews)).
    - Whether you understand the generated code ([Elicit](https://elicit.com/blog/coding-assistants-and-interviews)).
    - Canva now allows AI in interviews ([Canva](https://canva.dev/blog/engineering/yes-you-can-use-ai-in-our-interviews)).
    - Critical thinking, not completion ([WashU McKelvey, May 2026](https://mckelveyconnect.washu.edu/blog/2026/05/13/tips-for-using-ai-tools-in-technical-interviews-todays-interviews-are-about-critical-thinking-not-completion/)).
  - Strong answer: state the plan first, read and explain all generated code, handle edge cases, write at least one test. [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/)

### Inferences
- For a .NET/Azure senior backend role (not a dedicated AI-engineer role), the AI questions most likely in a screen are: explain RAG, chunking and embeddings, hallucination mitigation, prompt injection, how you evaluate, tool calling and MCP at a conceptual level, cost control, and AI coding assistant habits. Deep ANN-index internals (HNSW vs IVF), GraphRAG and Self-RAG are more likely in AI-engineer loops.
- Zero-downtime DB migration acts as the bridge question between C and B: interviewers move from rolling or blue-green deploys to "but what about the schema?"
- Azure questions in 2026 reward knowing what has been deprecated or recently changed: pod-managed identity, Key Vault RBAC default, in-process Functions, default outbound access, Kubenet retirement. Citing an outdated mechanism is called out as a negative signal.

### Gaps
- No quantitative frequency data exists. The labels are source counts across about 12 sources, not measured rates.
- I found no firsthand r/ExperiencedDevs, r/devops or Blind threads; the searches returned only prep-site content.
- The Plain English "35 production scenarios" page returned 403. Its content is known only from search snippets.
- Canary on Kubernetes (Argo Rollouts, Flagger, mesh traffic split) and HPA internals had thin coverage in the sources I read.
- Verbatim phrasings for feature flags and rollback questions come mostly from Toptal; no 2025–2026 primary source compiled them.

---

## Typical follow-ups after each core question

### Takeaway
Follow-ups almost always move from "what is it" to "it broke in production, now what" (failure mode, debugging, trade-off). Prep a failure scenario and a trade-off for every core question.

### Cited Findings
- **Compute choice:** "Which Functions plan?", "What would push you to AKS?", "How does Container Apps scale / what's a revision?" [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Managed identity:**
  - "System vs user-assigned?"
  - "How does a pod get an Entra token?" (Workload Identity)
  - "How do pipelines authenticate now that MFA is mandatory?" (workload identity federation)
  - Source: [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **Private networking:** "Inbound vs outbound privacy?" and "Why does name resolution fail?" (private DNS zone). [Second Talent](https://www.secondtalent.com/interview-guide/azure/)
- **DR:** "What are your RPO/RTO?", "Active-active vs active-passive and what happens to data?", "Have you tested failover?", "Front Door vs Traffic Manager?" [Second Talent](https://www.secondtalent.com/interview-guide/azure/); [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- **Probes:**
  - "Slow-start app in a restart loop?" Answer: a startup probe.
  - "Should liveness hit the DB?" No.
  - "How do readiness probes enable zero-downtime rollouts?"
  - Sources: Plain English (via search); [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Secrets:** "Are Kubernetes Secrets encrypted?" Base64 only by default; use etcd encryption or an external secrets store. [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/); [DataCamp](https://www.datacamp.com/blog/kubernetes-interview-questions)
- **Kubernetes failures:** "What happens when a node goes down?" and "How do you stop one team affecting another?" (namespaces, ResourceQuotas, NetworkPolicies) [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/)
- **Deployment strategies / DB:** "How do you roll back if the migration already ran?" Answer: backward-compatible, expand/contract migrations so the app can roll back independently. [Toptal](https://www.toptal.com/developers/devops/interview-questions); [Prisma](https://www.prisma.io/docs/orm/prisma-migrate/workflows/expand-and-contract)
- **Terraform:** "Where does state live, how is it locked, one state per environment?" and "How do you validate plans in CI?" [startup.jobs](https://startup.jobs/interview-questions/devops-architect)
- **RAG:**
  - "Retrieval is poor. Debug it."
  - "Hallucinates despite correct context."
  - "Fails on multi-hop questions."
  - "Too slow on a large corpus."
  - "Duplicate results."
  - Source: [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **Evals:** "LLM-as-judge failure modes?" and "How do you catch regressions on a model swap?" [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/)
- **Prompt injection:** "System-prompt leak?" and "Agent reads untrusted content and can call tools?" [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions); [OWASP](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
- **Agents:** "Wrong tool, wrong params, infinite loop, over budget. How do you fix each?" [GitHub](https://github.com/amitshekhariitbhu/ai-engineering-interview-questions)
- **MCP:** "MCP vs function calling vs REST?", "Tools/resources/prompts?", "Auth and security of MCP servers?" [DataCamp MCP](https://www.datacamp.com/blog/mcp-interview-questions); search summary

### Inferences
- A good prep format: for each core question, have (1) a one-line definition, (2) one production failure story, and (3) the trade-off or alternative.

### Gaps
- Follow-up chains come from prep sites' scenario sections, not recorded interviews. Real ordering varies by interviewer.

---

## What differentiates a senior-level answer (one line per area)

### Takeaway
Senior answers start from requirements and constraints (SLOs, RPO/RTO, risk, cost), name failure modes and how to verify, prefer secretless and least-privilege defaults, and know current versus deprecated mechanisms.

### Cited Findings
- **Cloud/Azure:** Start from RTO/RPO and team operating capacity, default to managed identity plus private endpoints plus IaC, push back on stored secrets, and say "an untested failover is not a design." [Second Talent](https://www.secondtalent.com/interview-guide/azure/); [MS Learn](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- **Containers/K8s:** Explain why probes, requests/limits and rollout settings interact (readiness gates traffic, liveness must not depend on downstream services, memory limit equals request), and name the Secrets-at-rest gap with a concrete fix. [techinterview.org](https://www.techinterview.org/post/3233460376/kubernetes-and-docker-interview-questions-2026/); Plain English (via search)
- **CI/CD:** Decouple deploy from release (flags), make every schema change backward-compatible (expand/contract) so app rollback is always safe, and treat Terraform state isolation and locking as first-class. [Toptal](https://www.toptal.com/developers/devops/interview-questions); [MS Azure SQL blog](https://devblogs.microsoft.com/azure-sql/schema-change/); [startup.jobs](https://startup.jobs/interview-questions/devops-architect)
- **AI/LLM:**
  - Measure before fixing (an eval set; retrieval evaluated separately from generation).
  - Treat the model as an untrusted user (least privilege, human approval for risky tool calls).
  - Make token and latency budgets explicit.
  - With coding assistants: plan first, read every line, test.
  - Sources: [UPenn](https://careerservices.upenn.edu/blog/2026/06/25/45-ai-engineer-interview-questions-answers-2026-guide/); [OWASP](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
- Seniors "impose more habits and rules on the LLM" when using coding assistants. [The Hustling Engineer](https://thehustlingengineer.substack.com/p/coding-interviews-will-never-be-the) (via search summary)

### Inferences
- A cross-cutting senior signal: tie every answer to a trade-off (cost vs. resilience, control vs. operational overhead, latency vs. quality) and to how you would verify it works (drills, evals, metrics).

### Gaps
- No hiring-manager rubric from a named company was found for these areas. The senior signals above are synthesized from prep guides' "senior notes" and model answers.
