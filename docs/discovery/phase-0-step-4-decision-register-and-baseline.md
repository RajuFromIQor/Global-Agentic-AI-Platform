# Phase 0 – Step 4: Decision Register and Baseline Approval

**Register state:** Prepared for review. This document is not itself approval. No Phase 1 implementation is authorized by its creation.

## 1. Purpose and scope

Consolidate the source specification’s Q-01–Q-15, the technology baseline in the execution plan, proposed additional technologies and Azure deployment options, model/orchestration choices, security constraints, P0/MVP scope, and a 15-day target outline. The register distinguishes source requirements, source-documented baselines, proposals, open stakeholder matters, and decisions that need the user’s confirmation.

This is planning documentation only. A subsequent owner instruction approves the Q-03 identity direction recorded below. This register does not select a final cloud service, model endpoint, permission matrix, API contract, or MVP boundary; it does not provision Azure resources, modify original source documents, or begin Phase 1.

## 2. Sources reviewed

### Authoritative source documents

- `C:\Users\ashmi\Downloads\vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx`, especially Document Control, §§1–3, 4–8, 9, 11–14, Appendix C.
- `C:\Users\ashmi\Downloads\vGPT_Agentic_AI_Development_Execution_Plan_Final.docx`, especially §§1–3, 4–9, 11–15.

### Existing project/discovery records

- `vGPT/README.md`.
- `vGPT/docs/discovery/phase-0-step-2-project-foundation.md`.
- `vGPT/docs/discovery/phase-0-step-3-api-capability-inventory.md`.
- `docs/discovery/phase-0-step-1-requirements-review.md` and `docs/discovery/phase-0-step-2-repository-assessment.md` in the parent task workspace. The Step 1 and repository assessment reports were not copied into `vGPT/`.

### Source-status note

The specification’s cover describes it as a draft submitted for technical review and its §13 checklist/sign-offs are pending/blank. The execution plan calls itself final and says the specification is the source of truth. The files supplied do not show completed sign-off evidence. The project brief treats the documents as authoritative; that does not make each proposal or every baseline choice independently Approved under the status rules below.

## 3. Decision status definitions

Use these exact statuses:

- **Open** — information or stakeholder input is still missing.
- **Proposed** — a recommendation is available but has not been approved.
- **Needs User Decision** — explicit confirmation from the user is required.
- **Approved** — explicit approval evidence exists.

Approval evidence is recorded for every Approved item. A source recommendation, a status label such as “Final,” or a report being created is not by itself approval evidence. At original Step 4 preparation, Q-01 and Q-05 were approved only as narrow greenfield facts. The project owner later confirmed the technology directions recorded in §5.1; that technology confirmation alone did not approve routes, database schema, identity provider/session flow, exact permission grants, cloud services or the Phase 0 exit gate. A subsequent owner instruction approved Q-03's identity direction as set out below, as well as ARCH-01 through ARCH-06 and Q-04, Q-09, Q-10 and Q-11; exact grants/details for those other Q decisions remain open.

**Subsequent owner approval instruction:** the project owner explicitly identifies ARCH-01 through ARCH-06 and Q-03, Q-04, Q-09, Q-10 and Q-11 as approved. Q-03's exact identity direction is recorded in its closure report. Q-04 approves five baseline roles—Platform Admin, Company Admin, Project Admin, Project Member and Viewer—the mandatory tenant/project/resource authorization boundaries, and support for configurable resource-level grants with explicit scope and least-privilege enforcement. Specific grant values and resolution semantics remain open. The specified details for Q-09/Q-10/Q-11 also remain open. See the Architecture Decision Register and Q-03/Q-04 closure reports.

## 4. Q-01 to Q-15 complete decision register

Exact question text is transcribed from Specification §12. The “available options” column only lists alternatives expressly supported by the source/context; it does not expand them into new solutions. Owners remain Unassigned where no named decision owner is recorded.

| ID | Exact question (Specification §12) | Current evidence / source | Available options in evidence; recommendation and reason | Impact and decision owner | Status; approval evidence / outstanding information |
|---|---|---|---|---|---|
| Q-01 | Is the current repository partially implemented or is this frontend greenfield? | User’s Step 2 task states this is a completely new project and there is no existing application repository. `vGPT/` contains the foundation scaffold only. The earlier candidate repository assessment explicitly did not establish that the unrelated Enterprise Order Management repository is vGPT. | Source alternatives: partially implemented repository or greenfield frontend. Evidence supports greenfield vGPT project. Recommendation: keep `vGPT/` as the new project root; do not reuse unrelated candidate code. | Architecture, reuse, effort, and API discovery. Owner: **Unassigned**. | **Approved** for the narrow fact that the new vGPT project is greenfield. Evidence: explicit user instruction in Step 2 (“completely NEW project,” “There is no existing application repository”) and created scaffold. This is not approval of a technology or API contract. |
| Q-02 | Are React 19 and Next.js 15 fixed versions? | Specification Document Control and Execution Plan §§2/10 record React 19/Next.js 15; the spec asks the question and its approval checklist is pending. Project README records the baseline, not a separate approval. | Keep the recorded versions, or confirm that they are not fixed (no alternative version is specified). Recommendation: retain the documented versions for planning until the user confirms; no upgrade/substitution. | Frontend compatibility, packages, routes and delivery. Owner: **Unassigned**. | **Needs User Decision**. No explicit version lock approval evidence. |
| Q-03 | What identity provider and authentication flow are approved? | Specification §§7–8 requires approved provider and secure session handling; Execution Plan §3.4 says confirm identity. The project owner's later explicit Q-03 instruction selects the provider and protocol/flow. | Approved direction: Microsoft Entra ID; OpenID Connect Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core API access-token validation and authorization; provider-neutral OIDC integration for possible additional providers; separate user and project workload identities. No licence is assumed. | Auth/session design, protected routes/APIs, token validation, user/workload identity separation. Owner: **Unassigned**. Deployment requires verification of Entra licensing and required tenant capabilities; exact Q-04 grants and remaining implementation details are separate. | **Approved** for the stated direction by explicit owner instruction, “Record Q-03 Identity Architecture Decision.” Entra licensing/capability verification is a deployment prerequisite; Q-04 grants remain open. See `outputs/q-03-identity-decision-closure.md`. |
| Q-04 | What exact roles and permissions are required? | The project owner approved the five baseline roles and mandatory rules in “Record Q-04 Authorization Decision,” then approved support for configurable resource-level grants with explicit scope and least-privilege enforcement in “Close vGPT MVP Database Design Gaps.” | Approved roles: Platform Admin (global platform administration); Company Admin (company and tenant administration); Project Admin (project administration); Project Member (authorized project operations); Viewer (read-only access). Approved boundaries: users may belong to multiple companies; company membership alone gives no access to every project; project membership alone gives no access to every resource; ASP.NET Core APIs enforce authorization; agents/MCP tools cannot self-grant; protected actions need authorized human approval; Platform Admin has no automatic customer project data access. Support explicit scoped resource-level grants under least privilege. | All protected APIs, tenant/project/resource scope, navigation, approvals, administration and audit. Owner: **Unassigned**. | **Approved** for roles, rules and scoped-grant capability. Specific permission keys, grant values, role/action/scope mappings and grant resolution remain **Needs User Decision**. See `outputs/q-04-authorization-decision-closure.md`. |
| Q-05 | Which API endpoints and schemas already exist? | User’s Step 3 task states there is no existing backend implementation, FastAPI application, OpenAPI definition, database schema or API contract. The new `vGPT/` scaffold contains no backend/API. The earlier repository assessment did not verify an authoritative vGPT backend. | Current vGPT inventory: none implemented. Future route contracts must be reviewed from source proposals; the spec says illustrative routes/examples require verification. | API screen mapping, DTOs, auth, frontend integration, estimates. Owner: **Unassigned**. | **Approved** for the narrow greenfield fact that there are no existing vGPT API/schema artifacts. Evidence: explicit Step 3 user instruction plus the current scaffold. No proposed route or DTO is thereby approved; contract decisions remain open. |
| Q-06 | What design system and branding are approved? | Specification §§4–5 recommends clean light enterprise UI and lists Tailwind CSS + shadcn/ui with “confirm existing design system first.” No brand guide or sign-off evidence is in the project. | Source direction: align to screenshot references; light theme baseline; Tailwind/shadcn is a recommendation conditional on existing-system review. No other design option is specified. | Shared components, styling, screen alignment and visual approval. Owner: **Unassigned**. | **Needs User Decision**. Branding/design tokens and component system confirmation outstanding. |
| Q-07 | Which screens are mandatory for MVP? | Specification §3 assigns P0/P1 to screens; Approvals is P0/P1 “confirm.” Execution Plan §3.4 says confirm P0 MVP boundary; no final cut exists. | Use source priorities and execution sequence as a proposal; do not remove screens. The P0/P1 inventory is in §10 below. | Scope, API work, security/QA effort and 15-day target. Owner: **Unassigned**. | **Needs User Decision**. Mandatory MVP screen list and P0/P1 boundary outstanding. |
| Q-08 | Which file types and upload limits are supported? | Specification §3.10 requires file type/size validation; §6.1 says define limits, scanning, upload and status; no values or types are given. | No options/values in source. Recommendation: leave values unset until approved upload/security requirements exist. | Upload DTO/transport, validation, storage, scanning, cost, ingestion retry. Owner: **Unassigned**. | **Needs User Decision**. File types, size/count limits and policy outstanding. |
| Q-09 | Is Mermaid-only workflow authoring acceptable for MVP? | Specification §3.9 and §5.2 says Mermaid or structured definition initially; full drag-and-drop editor is out of scope unless separately approved. Execution Plan §6 repeats Mermaid/structured initial scope. A later owner instruction says Q-09 is approved but does not identify the selected mode. | Source options: validated Mermaid or structured workflow definition initially; complete drag-and-drop editor is separately approved/out of scope. Do not assume Mermaid-only is accepted. | Workflow representation, validation/publish API, estimates. Owner: **Unassigned**. | **Needs User Decision** for exact authoring mode. Owner approval of Q-09 is stated; the approved choice and execution mapping require clarification. |
| Q-10 | Which MCP servers/tools are in first release? | Specification §§1.3/3.14 requires controlled MCP integration but lists no first-release servers/tools; §7 requires explicit backend allowlists. A later owner instruction says Q-10 is approved but provides no server/tool list. | No server/tool choices in source. Recommendation: approve a minimal named allowlisted inventory before contracts; no integration added here. | MCP transport/config schema, discovery, bindings, permissions, credential needs, security testing. Owner: **Unassigned**. | **Needs User Decision** for exact inventory. Owner approval of Q-10 is stated; server/tool list, transport and first-release scope require clarification. |
| Q-11 | Which actions require human approval? | Specification §§1.1/3.16–3.17/7–8 requires protected actions and durable checkpoints; exact set is absent. The owner has approved the principle that protected actions require human approval, but no action list/rules are specified. | No action list in source. Do not infer protected actions; resolve policy-owner inventory before defining the approval API. | Apply mode, workflow nodes, approval queue/decision, resume/terminate and audit. Owner: **Unassigned**. | **Needs User Decision** for exact policy. The human-approval principle is approved; protected-action list, approver rules, comments, expiry and checkpoint/resume conditions require clarification. |
| Q-12 | What are retention, audit and export requirements? | Specification §3.18 requires append-only auditing according to retention and makes export conditional; §7 requires approved retention/deletion rules. The owner has now approved the baseline below. | Approved policy baseline: mandatory authentication/authorization, tenant/project administration, membership/role, grant/revocation, security configuration and administrative events; controlled append-only writes; normal DB identity cannot update/delete; protected backups/monitoring; no hash chaining; secret prohibition and allowlist/redaction; configurable retention per category/stream with provisional 365-day default subject to legal/regulatory/contractual requirements; separate streams and explicit deny-by-default access; no automatic Platform Admin customer audit access; export deferred from MVP; controlled expiry/deletion and legal-hold exceptions; human/system/service/workload actor categories; run/session IDs and correlation retained without deferred tables; protected-action audit disabled until Q-11 approval. | Retention/deletion legal review, category-specific schedules, exact event field catalog and operational owners remain. No grant values or schema changes are inferred. | **Approved for Q-12 policy baseline.** The 365-day default is provisional and subject to applicable obligations. Legal/contractual validation and implementation evidence remain; overall schema/database approval is separate. |
| Q-13 | What are target environments and deployment targets? | Specification Appendix C says no specific cloud/hosting/CI product; Plan §8.4 says use target approved during discovery. The Step 4 user brief states an Azure subscription exists or is intended and names Azure as intended direction to verify; it does not identify an approved target configuration. | Azure is the user-supplied proposed direction; specific services and environments remain undecided. | Hosting, endpoints, identity, networking, upload, monitoring, release and cost. Owner: **Unassigned**. | **Needs User Decision**. Confirm environment(s), Azure subscription/access, service region and target deployment. |
| Q-14 | What are expected concurrency and performance SLAs? | Specification §6.1 requires documented pagination/filtering/retry/concurrency; §11 flags performance unknown. No numeric SLA/load target exists. | No numeric options in source. Recommendation: leave quantitative targets open until expected users/workload are supplied. | Capacity, timeouts, pagination, SSE, model quota/cost, worker/runtime sizing. Owner: **Unassigned**. | **Needs User Decision**. Expected concurrency, latency, availability and streaming targets outstanding. |
| Q-15 | Who owns product, UX, security and release sign-off? | Specification §12 lists TBD. §13 names approval roles but no people/owners/signatures. | No owner options supplied. Use role owner only after named assignment; otherwise Unassigned. | All decisions and Phase 0 exit/sign-offs. Owner: **Unassigned**. | **Open**. Named decision owners and target sign-off dates required. |

## 5. Technology baseline

The table records the source baseline as it stood when this register was prepared, together with the current status after the owner confirmation in §5.1. Approval applies only to the explicitly confirmed technology direction. Versions, service selections, and implementation contracts remain open unless stated otherwise.

| Area | Documented baseline | Source | Confirmation during baseline approval | Status |
|---|---|---|---|---|
| Frontend framework | Next.js 15 | Execution Plan §2; Specification Document Control/§5 | Confirm fixed under Q-02. | Proposed |
| UI framework | React 19 | Execution Plan §2; Specification Document Control | Confirm fixed under Q-02. | Proposed |
| Language | TypeScript | Execution Plan §2; Specification Document Control and project-owner confirmation, 2026-12-18 | Language direction confirmed. Toolchain versions and configuration remain open. | Approved |
| Styling | Tailwind CSS | Execution Plan §2; Specification §5.2 | Confirm design system/branding under Q-06. | Proposed |
| UI components | shadcn/ui | Execution Plan §2; Specification §5.2 | Confirm existing design system first (Q-06). | Proposed |
| Server state | TanStack Query | Execution Plan §2; Specification §5.2 | Confirm as part of typed API/state baseline. | Proposed |
| Forms | React Hook Form | Execution Plan §2; Specification §5.2 | Confirm during baseline approval; schemas remain contract-led. | Proposed |
| Validation | Zod | Execution Plan §2; Specification §§5.2–5.3 | Client feedback only; backend remains authoritative. Confirm baseline. | Proposed |
| Tables | TanStack Table | Execution Plan §2; Specification §5.2 | Confirm server pagination/filter integration. | Proposed |
| Icons | Lucide React | Execution Plan §2; Specification §5.2 | Confirm baseline. | Proposed |
| Backend framework and language | ASP.NET Core Web API, C# | Project-owner confirmation, 2026-12-18 | Backend technology direction confirmed. Exact .NET version, API contracts, and deployment remain open. | Approved |
| Data access | Entity Framework Core | Project-owner confirmation, 2026-12-18 | Data-access direction confirmed. Exact version, provider configuration, and model mapping remain open. | Approved |
| Relational database | PostgreSQL | Execution Plan §2 and project-owner confirmation, 2026-12-18 | Database technology confirmed. Hosting, version, extensions, and logical schema remain open. | Approved |
| Agent framework | Microsoft Agent Framework in the planned agent implementation phase | Project-owner confirmation, 2026-12-18 | Framework and phase confirmed. Agent contracts, orchestration semantics, runtime, and package version remain open. | Approved |
| Project execution boundary | Isolated project-specific execution environments | Project-owner confirmation, 2026-12-18 | Isolation direction confirmed. Trust boundary, workspace mechanism, provisioning, lifecycle, and network controls remain open under ARCH-02/ARCH-03. | Approved |
| Workflow authoring | Validated Mermaid or structured workflow definition initially | Execution Plan §2/§6; Specification §§3.9, 5.2 | Confirm choice under Q-09; full drag-and-drop designer requires separate approval. | Proposed |

No package manifest or dependency installation was added in the foundation task. The existing source plan requires confirming compatibility with any already-approved repository packages before changing versions (Plan §2).

### 5.1 Owner-confirmed technology direction

On 2026-12-18 the project owner confirmed Next.js, React, and TypeScript for the frontend; ASP.NET Core Web API and C# for the backend; Entity Framework Core with PostgreSQL for data access; Microsoft Agent Framework for the planned agent implementation phase; and isolated project-specific execution environments.

On 2026-12-19 the owner separately approved Microsoft Entra External ID for Production registration/authentication through linked decision AUTH-01. This refines the Entra product selection under Q-03 without changing Q-03's original approved identity direction. Local environment-variable username/password authentication remains Development-only. External ID tenant/app configuration and its capabilities, pricing, user flows and claims remain to be verified; the Step 4 technology status counts are not an approval of those settings.

The backend rationale recorded for this decision is to establish the owner-selected C# control-plane implementation while retaining PostgreSQL and keeping agent-framework integration in the phase already assigned to agent implementation. Project-specific isolation remains a required boundary. This confirmation does not select exact package versions, alter the approved delivery sequence, or define API, database, identity, orchestration, cloud, or runtime contracts.

## 6. Additional technology recommendations requiring approval

These options are supplied by the Step 4 brief, not prescribed by the authoritative specification. Each remains **Proposed**; the listed benefits are rationale for review, not established project requirements. Free/trial availability is not verified and must not be assumed. Costs are qualitative because no subscription, region, workload, configuration, or quote was checked.

| Area | Proposed recommendation | Purpose / possible benefit | Dependencies | Risks / cost considerations | Needed for first demo? | Status |
|---|---|---|---|---|---|---|
| Cloud provider | Microsoft Azure | Candidate cloud direction; could align platform services under one provider. | Verify actual subscription, tenant, access, region, quotas and target environment. | Recurring service, network, storage, logs and egress charges; provider lock-in. Free/credits not verified. | Only if first demo must be Azure-hosted; not required for local foundation. | Proposed |
| Agent orchestration | LangGraph | Historical candidate, superseded as the selected framework by the owner-confirmed Microsoft Agent Framework direction in §5.1. | No longer the selected framework; Microsoft Agent Framework remains subject to contracts and runtime decisions. | Do not add both frameworks without a separately approved need. | Not selected. | Not selected |
| LLM integration framework | LangChain where useful | Optional integration abstraction where it demonstrably helps. | Identify use case and compatibility; no blanket adoption. | Extra abstraction/dependency and version coupling. | Not required by source; optional. | Proposed |
| Local development model | Ollama | Local development/testing model endpoint. | Local Windows machine resources and local developer setup. | Model quality/speed and hardware constraints; local service not automatically reachable by cloud backend. No public exposure shortcut. | Optional for local experimentation; not a cloud-demo model. | Proposed |
| Future enterprise LLM | Azure OpenAI through Azure AI Foundry | Candidate managed model endpoint for a cloud backend. | Model availability in subscription/region, access approval, quota, network, security and cost validation. | Not assumed free; token/deployment charges and quota/region constraints. | Only if verified endpoint is selected for cloud demo; not established. | Proposed |
| Vector storage | PostgreSQL with pgvector | Candidate vector capability alongside the PostgreSQL baseline. | Verify PostgreSQL service/extension support, version, dimensions/index and workload compatibility. | Extension/service constraints; storage, compute and vector-query cost/performance. Source does not mandate pgvector. | Only if approved RAG demo needs vector retrieval; source requires knowledge capability but does not mandate this technology. | Proposed |
| Identity | Microsoft Entra ID; Microsoft Entra External ID for Production per linked AUTH-01 | Q-03 initial identity direction; AUTH-01 owner approval dated 2026-12-19. | Verify External ID tenant and app registration, user flows, claims, redirect/logout URLs, subscription capabilities/licensing, pricing and deployment configuration. | Tenant setup, identity integration, email/custom-domain and usage charges require verification; no tier or cost is assumed. | Production provider direction approved; configuration, implementation and capability/cost verification are incomplete. | Approved direction; deployment prerequisites open |
| Container hosting | Azure Container Apps | Candidate hosting for a containerized backend workload; Azure remains unapproved. | Azure subscription/region, image, network, secrets, health, identity, database connectivity, runtime isolation review. | Compute/replica/network/log charges; scale settings and ingress need design. | If the first demo is cloud-hosted; not required for a local-only demo. | Proposed |
| Containers | Docker | Package service for container hosting. | Validate image, isolation, resource limits and approved runtime design; execution plan does not choose a container platform. | Image/build/registry operations and container security maintenance. | Only if chosen hosting requires container images. | Proposed |
| Container registry | Azure Container Registry | Store images if selected deployment requires a registry. | Hosting/deployment design and access controls. | Registry tier, storage and transfer costs. | Only if required by selected deployment; otherwise defer. | Proposed |
| File storage | Azure Blob Storage | Candidate storage for uploaded documents/artifacts. | File/upload policy, access scope, retention, scanning and network design. | Capacity, operations, redundancy, egress and retention costs. | If first demo includes cloud document upload; service selection is not source-mandated. | Proposed |
| Secrets | Azure Key Vault | Candidate vault for secret references and service identity access. | Identity provider/service identity, access policies, rotation and deployment wiring. | Secret operation/tier/network costs and configuration complexity. Secret values remain write-only. | Secure secret handling is required; this provider is not. | Proposed |
| Messaging | Azure Service Bus | Conditional async messaging option. | Confirm asynchronous messaging is required for approved MVP and design delivery semantics. | Namespace/tier/throughput and message costs; unnecessary complexity if not required. | No, unless approved MVP requires it. | Proposed |
| Monitoring | Azure Monitor and Application Insights | Candidate telemetry, traces and service health. | Define telemetry/correlation, privacy, retention, sampling, access and deployment. | Ingestion/retention/query charges; sensitive data must be redacted. | Basic observability requirements exist; these specific services are optional for first demo. | Proposed |
| CI/CD | Azure DevOps Pipelines | Candidate pipeline service for build/test/release. | Select organization/project, agents, secret handling, environments and approvals. | Parallelism/hosted capacity, storage and maintenance costs; availability/tier must be checked. | Not necessary for local demo; source requires CI/release checks before release. | Proposed |
| Infrastructure as Code | Azure Bicep | Candidate declarative Azure provisioning language. | Azure deployment model and resource ownership/approval. | Learning/maintenance and change-control burden; no resource should be provisioned before approval. | No for local demo; useful only if Azure resources are approved. | Proposed |

## 7. LLM and model strategy

### Constraints stated in the Step 4 user brief

- The brief says the user has an Azure subscription or intends to use one. This is user-supplied context, not independently verified subscription access.
- Initial demo should prefer free-tier, trial, or available credits where possible; no eligibility is asserted here.
- The brief states there is no current paid OpenAI model subscription.
- Do not assume Azure OpenAI access is free.
- Ollama may be used locally for development, but a model running on the Windows machine is not automatically reachable from an Azure-hosted backend.
- Do not expose a local Ollama endpoint publicly as a shortcut.
- A cloud demo requires a model endpoint securely reachable by the Azure backend.
- Any no-paid/trial cloud model option must be verified for actual availability, terms, quotas, region and cost before selection.

### Current decision

**Cloud demo model: Needs User Decision.** No model/provider is selected. Azure OpenAI through Azure AI Foundry is only a Proposed option; availability, permission, region, quota, pricing and terms have not been verified. Ollama is only a Proposed local-development option and does not solve cloud backend reachability. There is no source-approved fallback model strategy or model name.

| Topic | Current record | Status / dependency |
|---|---|---|
| Model provider | Specification calls for provider/deployment reference as exposed by approved contracts (§3.16); no provider is selected. | Needs User Decision; Q-03/Q-13/Q-14 and subscription verification. |
| Local development | Ollama recommendation is optional, local only; secure cloud connectivity is not presumed. | Proposed; no service exposure/configuration performed. |
| Cloud demo model | Must be securely reachable from Azure backend; free/trial terms and quotas need live verification before selection. | Needs User Decision; verify actual offer, region, access, limits and cost. |
| Paid OpenAI subscription | User brief states none currently; do not rely on one. | User-provided constraint; not a provider selection. |
| Model budgets/timeouts/fallback | Listed as project AI settings only as exposed by approved backend contracts (Specification §3.16). | Contract/policy not defined; Q-05/Q-14. |

## 8. Azure cloud and deployment decisions

### Classification

- **Required by source:** control plane API boundary; approved identity/session handling; PostgreSQL baseline; safe document storage and ingestion requirements; secret references/write-only handling; monitoring/correlation and release verification. The source does not require Azure, name a cloud service, or prescribe CI/CD/IaC.
- **Recommended for project review:** Azure direction and service suggestions in §6. These are not source requirements or approved decisions.
- **Optional/conditional:** ACR if image delivery needs it; Service Bus only if approved MVP needs asynchronous messaging; Ollama local development; Azure OpenAI only after access/cost verification; particular monitoring/CI/IaC product choices.
- **Not yet decided:** frontend hosting product, managed PostgreSQL product/region/tier, actual Azure environment, service networking, model endpoint, deployment topology and service sizing.

### Proposed Azure deployment baseline (not selected)

“May be available” below means only that credits/trials/free offers might apply under some terms; no offer, pricing, SKU, quota, or eligibility was verified. Check current service terms and actual subscription before choosing. Every cloud service can incur recurring charges depending on configuration and usage; no cost estimate is provided.

| Component | Proposal / why | Free or trial / subscription checks | Potential recurring cost | First demo need |
|---|---|---|---|---|
| Frontend hosting | Hosting service is **not specified** in the source or recommendation list. Keep product selection Open; choose only after confirming Next.js hosting/runtime needs. | Check whether the chosen hosting is included in subscription credits/trial, supported region, quotas, outbound connectivity and custom domain/auth requirements. | Compute/build/runtime, bandwidth, logs and domain costs vary by service. | Needed only if demo is remote; exact host Needs User Decision. |
| ASP.NET Core API hosting | Azure Container Apps is a Proposed candidate for backend hosting, subject to container/network/security validation. | Verify subscription access, region, quotas, ingress, identity, private connectivity, scale-to-zero behavior and pricing. Do not assume a free allowance. | CPU/memory/replicas, requests, networking, logs, registry and egress. | If cloud demo; local demo does not require it. |
| PostgreSQL | PostgreSQL is the documented database baseline; specific Azure managed PostgreSQL service, region, version/tier and pgvector support are **not selected**. | Verify service availability, extension support, backup/restore, network access, quotas, trial/credit terms and required data location. | Compute, storage, backups, HA, I/O and network/egress. | Database likely required for the approved backend; remote managed Azure host only if cloud demo is approved. |
| Document/file storage | Azure Blob Storage is Proposed for uploaded documents/artifacts if suitable. | Check subscription/region, private access, lifecycle/retention, scanning integration, encryption, allowed file policy and credit eligibility. | Capacity, transactions, redundancy, retrieval, egress and retention. | Only if demo includes cloud document upload/artifacts. |
| Secrets management | Azure Key Vault is Proposed; supports review of the source requirement for vault references/write-only input, but the source does not name this product. | Verify tenant identity, service principal/managed identity, network access, policies, key/secret operations, region and billing. | Vault tier, operations, networking and dependent identity services. | Secure secrets are mandatory for real integrations; specific vault may be deferred for a no-secret mock-free demo, but no secret exposure is allowed. |
| Monitoring | Azure Monitor + Application Insights Proposed for metrics/traces/logs and correlation. | Verify workspace/resource availability, data retention, privacy/redaction, sampling and subscription offer. | Telemetry ingestion, retention and query. | Source observability/correlation requirements apply; specific service need depends on demo. |
| Container registry | Azure Container Registry if chosen container deployment requires it. | Check image pull auth, network, region, quotas, tier and whether another approved deployment path removes need. | Registry tier, storage, build/transfer and data egress. | Only if selected hosting requires image registry. |
| CI/CD | Azure DevOps Pipelines Proposed; source requires CI checks but names no product. | Verify organization, agent availability, parallel job limits, permissions, secret handling, environments and current plan. | Hosted/self-hosted agents, parallelism, artifacts and maintenance. | Not required to show a local demo; release pipeline needed before production release. |
| Infrastructure provisioning | Azure Bicep Proposed; no provisioning in this task. | Verify policy/permissions, resource naming/governance, deployment scopes and approval/change control. | Tool itself may not be the main cost; provisioned resources and operations generate cost. | No for local demo; for repeatable cloud deployment if approved. |
| Messaging | Azure Service Bus only if approved asynchronous messaging need exists. | First decide Q-07/Q-14 and delivery requirements; then check service tier, region, quotas and offer eligibility. | Namespace/tier, throughput, message and network costs. | Not required unless async messaging is approved for initial MVP. |

No cloud resource, application, subscription, or service configuration was created or changed. No exact pricing or free-tier claims are made.

## 9. Architecture and security baseline

### Source-stated principles to preserve

- Browser communicates with the ASP.NET Core control-plane API only; no browser-to-Docker, database, agent runtime, or MCP communication (Specification Executive Summary/§1.4; Execution Plan §1; owner-confirmed backend baseline §5.1).
- Control plane owns tenant/project authorization, policy decisions, orchestration/provisioning and job lifecycle; isolated agent runtimes must not be exposed directly to the browser (Specification Executive Summary; Plan §1).
- Backend authorization is the security boundary; frontend permission checks are UX only. Every project-scoped call must be authorized against tenant ownership (Specification §7; Plan §§1/11).
- Tenant/project/resource isolation must be checked server-side. RAG retrieval requires tenant/project metadata filtering (Specification §7).
- Secrets and privileged tokens must not appear in browser code, `localStorage`, normal API responses, logs or analytics. Secret entry is write-only; normal responses use vault references/metadata (Specification §§1.4, 3.15, 7; Plan §§1, 6).
- MCP tools need explicit project/agent allowlists enforced by backend; discovery is not authorization; diagnostics redact credentials (Specification §3.14/§7; Plan §6).
- Protected operations require durable human approval checkpoints; decision identity, action, outcome and correlation must be audited (Specification §§3.17, 7–8; Plan §7).
- Audit/retention/deletion rules, upload scanning/limits and event-stream replay/reconnect behavior must be approved and verified (Specification §§6–7; Plan §§3, 7).

### Unresolved security decisions

Identity implementation details (including Entra tenant capability/licence verification, claims/subject mapping, cookie lifecycle, token-validation configuration and workload-identity lifecycle; Q-03); exact role/resource matrix (Q-04); protected-action list and approval rights (Q-11); secret manager/provider/service identity (Azure Key Vault is only Proposed); Q-12 baseline approved; confirm applicable legal/regulatory/contractual retention and deletion requirements before deployment; upload validation/scanning and storage; MCP server/tool allowlists (Q-10); RAG tenant/project boundary; concurrency and replay/auth renewal (Q-14). The Q-03 provider/standard/flow direction is approved; these implementation details and authorization grants are not.

## 10. MVP/P0 scope decisions

### Source-defined priorities (Specification §3)

**P0:** Dashboard; Projects listing; Create Project wizard; Project overview; Sessions list; Session/chat workspace; Runs/work queue; Agents/runtime configuration; Knowledge documents; Playbooks; Project settings/policies.

**P1:** Workflows; Repositories; Skills; MCP integrations; Credentials; Audit logs.

**P0/P1 – confirm:** Approvals.

Global activity and Administration are named in §2/Execution Plan §9, but no separate §3 screen priority is assigned. Their priority is **Needs User Decision** under Q-07. No screen/capability is deleted or independently deferred by this register. Source-defined P1 is not automatically an exclusion from the initial MVP until the required cut is approved.

### Proposed MVP decision for review

The source plan’s stated approach is P0 functional workflow first, P1 advanced configuration/governance next (Specification decision D-10 and Execution Plan §3.4). The execution sequence starts with Dashboard, Projects, onboarding and overview in Phase 1; Sessions, chat, runs and agents in Phase 2; knowledge/repositories/playbooks/skills/MCP/credentials/workflows in Phase 3; settings/policies/approvals/audit in Phase 4. The screen priority labels and phase sequence are not a final MVP cut.

**Proposal:** retain all source P0 capabilities in the P0 candidate; do not silently remove P1/global screens; seek approval for which P1 and role-gated screens belong in the first user-facing demo. The 15-day planning option in §11 can target the Phase 1 exit only. This proposal is **Proposed**, not approved, and Q-07 remains **Needs User Decision**.

### Dependencies and non-skippable controls

- Project onboarding needs tenant selection, seed availability decision, repository/knowledge/agent selection support, draft/confirmation/provisioning boundaries, and safe partial-failure handling.
- Session/chat and runs depend on approved identity/authorization, session and work submission contracts, idempotency, backend status, SSE/event contract, runtime dispatch and safe log/artifact access.
- Knowledge features depend on file limits, upload/scanning/storage, ingestion status and tenant/project RAG isolation.
- Agents/workflows/MCP depend on allowed roles/executors, runtime lifecycle support, workflow authoring decision and server-enforced tool allowlists.
- Policies, protected actions, approvals and audit cannot be omitted where Apply/protected execution is in scope. Backend policy remains authoritative, approvals durable, secrets redacted, and tenant/project isolation mandatory.
- No Phase 1 implementation should begin until the execution plan’s Phase 0 exit gate is met: gap assessment and approved contracts, with repository/API/database/identity understanding, resolved decisions/owners, and approved MVP/security/estimate/sprint plan (Plan §3.4).

## 11. Proposed 15-day delivery outline

**Status: Proposed target schedule, not approved and not a commitment.** The source execution plan estimates Phase 0 at 1 week, Phase 1 at 2 weeks, Phase 2 at 2–3 weeks, Phase 3 at 3 weeks, Phase 4 at 1–2 weeks, and Phase 5 at 1–2 weeks. That totals roughly 10–13 weeks (about 50–65 working days if five-day weeks are assumed), before unresolved dependencies. Therefore a complete path through Phase 5 is not supported by the source estimates for a 15-day target.

The only 15-working-day outline that fits the source’s indicative durations without compressing later phases is a **Phase 1 exit/demo target**, conditional on Phase 0 decisions closing promptly. It does not claim the entire platform or production release is complete. If “initial project complete” means end-to-end agentic workflow or production release, the target needs rescope/re-estimation approval; the source phases may not be reordered or skipped.

| Proposed days | Source phase / work sequence | Dependencies and review gates |
|---|---|---|
| Days 1–5 | **Phase 0 – Discovery and architecture** (source estimate 1 week): complete Step 4 decisions, confirm repository/project baseline, reconcile screen/API inventory, resolve identity/roles/API/upload/streaming/security dependencies, obtain approved P0 boundary/contracts and estimate. | User reviews this decision register; named Product/Architecture/Backend/Security/QA owners and approvals needed. Do not enter Phase 1 if Phase 0 exit gate is unmet. Current open decisions are schedule risks. |
| Days 6–15 | **Phase 1 – Platform shell and project onboarding** (source estimate 2 weeks; tasks UI-001–UI-012): stack/layout/shared components/auth integration, Dashboard, Projects listing, create wizard, Project overview, verified API integration and required states/tests. | Requires Phase 0 approval, identity and verified project API contracts, environment/access. End gate: user can authenticate, create a project, reopen it and see saved configuration; CI build evidence (Execution Plan §4). |
| After Day 15 | Phase 2 → Phase 3 → Phase 4 → Phase 5, in the source order and at the source’s indicative durations. | Phase gates/tests/security checks/approvals remain required; no skipped gate implied. Further date/effort approval needed. |

**Not promised:** full agentic run lifecycle, configuration and integrations, governance, acceptance suite, or production deployment within 15 days. If the user intends a different 15-day endpoint (for example, a local prototype/demo versus Phase 1 exit), define that endpoint and acceptance criteria before scheduling. No scope reduction is assumed.

## 12. Decisions requiring my confirmation

1. Q-02: Are React 19 and Next.js 15 fixed for implementation?
2. Q-03/Q-04: Confirm Entra deployment tenant capabilities/licensing and remaining identity implementation details; define the exact role/action/scope permission matrix for Q-04.
3. Q-06: Is Tailwind + shadcn/ui the approved design system/branding baseline?
4. Q-07: Which screens/capabilities are mandatory for MVP, including Approvals and Global activity/Administration?
5. Q-08: Which file types and upload limits are approved?
6. Q-09: Is Mermaid-only authoring accepted, or is structured workflow definition also required?
7. Q-10: Which MCP servers/tools are in the first release?
8. Q-11: Which protected actions require approval and under what rules?
9. Q-12 baseline is approved; confirm applicable legal/regulatory/contractual requirements and operational ownership before deployment.
10. Q-13: Which environments/services/regions are approved for Azure deployment? Verify subscription/access.
11. Q-14: What concurrency, latency, availability and streaming targets apply?
12. Q-15: Who are the named decision owners and signatories?
13. Which cloud demo model can be securely reached from Azure and is acceptable after actual access/terms/quota/region/cost verification?
14. Does the 15-day target mean reaching the Phase 1 exit gate, or a different explicitly scoped endpoint?
15. Do you approve any additional recommendations in §6, including Azure services, LangChain, Ollama, pgvector and service choices? Entra ID is now approved under Q-03; other recommendations and service choices remain subject to separate decisions. LangGraph was removed as the selected agent framework by the owner confirmation in §5.1.

No item is marked Approved merely because it appears in this list or because the register was prepared.

## 13. Open questions and dependencies

- Q-01/Q-05 are resolved only as greenfield inventory facts based on explicit user instructions; this does not validate external repositories or approve API proposals.
- Q-02–Q-14 and owner assignment Q-15 remain open as recorded. Source screen priorities do not resolve Q-07 MVP scope.
- Azure subscription existence/access, selected region, product offers, quotas, credits, terms and costs are unverified. No service is described as free.
- Cloud model availability and secure reachability are unverified; local Ollama cannot be presumed reachable from Azure.
- PostgreSQL is a source baseline; hosting product and pgvector extension support are not decided.
- API routes remain Proposed or Contract Not Defined per Step 3 report. Contracts require endpoint/DTO/auth/status/error/pagination/idempotency/concurrency/SSE/upload review.
- Identity, authorization, secrets, MCP allowlists, durable approvals, audit/retention and RAG isolation are Phase 0 blockers for affected contracts and protected workflows.
- Phase 0 sign-off and the execution plan exit gate are not evidenced as complete. No approval evidence from stakeholders was supplied.
- The source’s end-to-end indicative phase estimates exceed a 15-day whole-platform timeline; only a conditional Phase 1 exit target is outlined above.

## 14. Phase 0 approval checklist

This checklist is intentionally unchecked. Review/approval is pending.

- [ ] Q-01 to Q-15 reviewed and resolved or assigned an owner/date.
- [ ] Technology baseline reviewed.
- [ ] Additional technology recommendations reviewed individually.
- [ ] LLM/model strategy reviewed; cloud endpoint verified for access, terms, quota, region and cost before selection.
- [ ] Azure deployment approach reviewed against actual subscription and cost.
- [ ] Security baseline reviewed, including identity, tenant/project isolation, secrets, MCP, approvals, audit and retention.
- [ ] MVP/P0 scope reviewed and approved, including P0/P1 and role-gated screen cut.
- [ ] 15-day target endpoint/schedule reviewed; scope and acceptance agreed.
- [ ] API contract dependencies identified; proposed routes not treated as approved.
- [ ] Phase 0 exit criteria reviewed: gap assessment, approved contracts, confirmed DB/identity understanding, screenshot mapping, open decisions/owners, approved MVP/security/estimate/sprint plan.
- [ ] Product Owner sign-off recorded.
- [ ] Solution Architect sign-off recorded.
- [ ] UX/UI Lead sign-off recorded.
- [ ] Frontend Lead sign-off recorded.
- [ ] Backend / Agent Runtime Lead sign-off recorded.
- [ ] Security Lead sign-off recorded.
- [ ] QA Lead sign-off recorded.
- [ ] Delivery / Project Manager sign-off recorded.

## 15. Step 4 completion summary

### Decision counts

Counts include the Q register, each individually listed documented-baseline item, each additional technology recommendation, and four further choices not separately asked as Q items (frontend hosting product, PostgreSQL host product, cloud demo model, 15-day target endpoint). The MVP cut is already counted as Q-07 and is not counted twice. The source requirements/security principles are not counted as decisions.

These counts classify selected outcomes in this Step 4 register. They include the owner-approved Q-03 identity direction and Q-04 role/boundary/scoped-grant capability. Q-04 concrete grant values and resolution semantics, Q-09 authoring mode, Q-10 MCP inventory and Q-11 protected-action policy remain unresolved; the Q-03 deployment licensing/capability check is a prerequisite, not an unselected identity decision.

| Status | Count | Composition |
|---|---:|---|
| Open | 1 | Q-15 |
| Proposed | 25 | 10 current documented baseline items + 15 remaining additional technology recommendations |
| Needs User Decision | 13 | 9 Q decisions (Q-02, Q-06–Q-11, Q-13–Q-14) + 4 further unresolved choices listed above; Q-04's concrete grant values/resolution remain open within its approved baseline |
| Approved | 11 | Q-01 and Q-05 as narrow greenfield facts, six owner-confirmed technology and execution directions in §5.1, plus approved Q-03 identity direction, Q-04 role/boundary/scoped-grant capability and Q-12 audit policy baseline. No API contract, database schema, Q-04 grant values, cloud service, runtime mechanism, MVP boundary, or Phase 0 exit is thereby approved. |

### Completion and stop state

- Q-01 through Q-15 are all included using exact source wording; owners without evidence remain Unassigned.
- The owner-confirmed technology directions are recorded in §5.1. Exact versions, UI package choices, hosted services, APIs, schemas, identity, and execution contracts remain open. Other recommendations are not approved.
- No Azure subscription check, pricing validation, model access validation, cloud provisioning, or service configuration was performed.
- No application code, package, API, database schema, migration, cloud resource, or prior discovery report was created or modified by this Step 4 task. Only this Step 4 report was created.
- Phase 1 has not started. Phase 0 exit gate is not marked approved. Stop here pending the user’s review and explicit approval.

