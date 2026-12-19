# vGPT architecture decision register

## 1. Register scope and status

**Review draft. The project owner has explicitly approved the decision IDs listed in the latest approval instruction.** Evidence-supported outcomes are recorded at their stated scope; where a selected outcome is missing, the entry records the owner approval claim and requires clarification. Recommendations, alternatives and acceptance criteria remain review material and are not treated as approved. All other decisions retain their prior status.

Sources are the enterprise baseline proposal §§3–16, product-wide gap analysis including Layer C, architecture review closure §§3–9, Step 4 decision register §§4–14, the other discovery reports, the UI/UX specification v1.0 and execution plan v1.0. Frontend and database proposals inform impacts only. Paths are relative to vGPT/ unless noted in the source documents. The original specification’s D-01–D-10 are source proposal labels, not a second set of approvals. Existing Q identifiers retain their Step 4 meanings. ARCH identifiers add distinct architecture decisions and do not replace the Q register. AUTH-01 is a linked identity-provider refinement of Q-03, not a change to Q-03 or a replacement identifier.

The approval evidence for the listed IDs is the project owner's explicit instruction in “Reconcile vGPT Architecture Decision Approvals.” It establishes that those decision IDs are approved, but does not make every recommendation in this register an approved outcome. The entries below record only supported outcomes and identify where the exact selection still requires clarification.

All reviewer roles below are suggested and require named assignment. Cost implications are qualitative. Acceptance criteria are future evidence, not passed tests. The current product direction is company = tenant. Azure is a candidate, AWS and Kubernetes support are unapproved, and AI model access is independent of infrastructure hosting.

### 1.1 Owner-confirmed technology baseline

On 2026-12-18 the project owner confirmed Next.js, React, and TypeScript for the frontend; ASP.NET Core Web API and C# for the backend; Entity Framework Core with PostgreSQL for data access; Microsoft Agent Framework for the planned agent implementation phase; and isolated project-specific execution environments. Azure-ready architecture is the direction, while actual Azure services remain subject to Q-13 and separate approval.

The recorded rationale is to use the owner-selected C# backend direction, retain PostgreSQL as the relational store, place Microsoft Agent Framework in its planned implementation phase, and preserve project-specific execution isolation. This technology confirmation is limited to technology direction and the high-level isolation requirement. It does not select framework/package versions, API contracts, database schema or migrations, exact Q-04 permission grants, cloud services, the Layer C trust boundary, provisioning, agent contracts, or workflow execution semantics. Q-03's identity direction is separately approved by the project owner and recorded in that decision entry; Entra deployment licensing/capability verification remains a prerequisite.

The Architecture Decision Register preserves its original 20 decisions and adds linked decision AUTH-01 to record the owner's later production identity-provider refinement without changing Q-03. The owner approval instruction applies to ARCH-01 through ARCH-06 and Q-03, Q-04, Q-09, Q-10 and Q-11; a later owner approval dated 2026-12-19 approves AUTH-01 at the production provider-direction level. Outcomes and remaining clarification needs are recorded in their entries; Q-07, Q-08, Q-13 through Q-15 and ARCH-07 through ARCH-09 retain their prior pending/open status; Q-12 policy baseline is approved, with legal/contractual and implementation details outstanding.

## 2. Decision index

| ID | Decision | Origin |
|---|---|---|
| Q-03 | Identity provider and authentication flow | Existing |
| AUTH-01 | Production identity provider for registration and authentication (linked refinement to Q-03) | New |
| Q-04 | Role and resource permission matrix | Existing |
| Q-07 | MVP scope and release boundary | Existing |
| Q-08 | Upload types, limits and scanning | Existing |
| Q-09 | Workflow authoring format | Existing |
| Q-10 | Initial MCP servers and tools | Existing |
| Q-11 | Protected actions and human approvals | Existing |
| Q-12 | Retention, audit and export | Existing |
| Q-13 | Cloud infrastructure and runtime support | Existing |
| Q-14 | Capacity, performance and streaming targets | Existing |
| Q-15 | Decision ownership and sign-off | Existing |
| ARCH-01 | Company and project tenancy boundary | New |
| ARCH-02 | Layer C workspace and trust boundary | New |
| ARCH-03 | Environment provisioning and lifecycle | New |
| ARCH-04 | Company defaults and project overrides | New |
| ARCH-05 | Agent contracts and central orchestration | New |
| ARCH-06 | Workflow execution, retry and recovery semantics | New |
| ARCH-07 | AI model provider and demo strategy | New |
| ARCH-08 | Development, testing and deployment authority | New |
| ARCH-09 | Data architecture and integrity boundaries | New |

## 3. Decisions

### Q-03 — Identity provider and authentication flow

**Current status** — Approved; implementation and deployment prerequisites remain.

**Problem statement** — The owner has selected an initial identity provider and flow. Entra licensing/capability availability and implementation details still require verification.

**Proposed recommendation** — Record the owner's approved direction: Microsoft Entra ID; OpenID Connect; Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core APIs validate access tokens and enforce authorization. Keep the integration provider-neutral for possible additional OIDC providers later, and maintain separate user and project workload identities.

**Alternatives** — Other OIDC providers remain possible future integrations. They are not selected for the initial provider direction.

**Advantages and disadvantages** — The approved OIDC flow provides a defined authentication direction and preserves a provider-neutral integration boundary. Entra tenant registration, capabilities, licensing and provider-specific operations add deployment prerequisites; no specific license is assumed available.

**Security implications** — APIs must validate token signature, issuer, audience and lifetime, then enforce authorization independently for each tenant/project/resource/action. Protect the web session with Secure and HttpOnly cookies; define CSRF protection and remaining cookie policy during implementation. Do not trust client-supplied tenant/project context, put privileged tokens in browser storage, or reuse a user identity as a project workload identity. Keep workload credentials scoped and separately governed.

**Cost and operational implications** — Before deployment, verify Entra licensing and required capability availability for the target tenant. Do not assume any particular license. Account for tenant/app registration, redirect configuration, support and ongoing identity operations.

**Database impact** — Keep external issuer/subject references in users; do not add local passwords. Map authenticated users to approved tenant/project memberships. Workload identity representation and credential lifecycle remain separate design prerequisites.

**UI impact** — Login, logout and expired-session behavior follow the approved OIDC flow and secure-cookie session. No login screen implementation or new UI is approved here.

**Dependencies** — ARCH-01, Q-04, Q-13

**Required reviewers** — Security, Architecture, Backend

**Acceptance criteria** — Proposed checks deny expired, invalid and wrong-audience identities in three negative cases. A valid identity resolves to current memberships, and a revoked session cannot access a protected resource.

**Final decision** — Approved: Microsoft Entra ID as the initial identity provider; OpenID Connect using Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core API access-token validation and authorization enforcement; provider-neutral design for future OIDC providers; and separate user and project workload identities. No Entra license is assumed. Verify required Entra licensing and capability for the deployment tenant. Q-04 permission grants remain outside this decision.

**Approval status** — Approved by explicit project-owner instruction in “Record Q-03 Identity Architecture Decision.” The approved direction is recorded above. Implementation details, Entra capability/licensing verification and Q-04 grants remain open; no authentication implementation is authorized by this record.

### AUTH-01 — Production identity provider for registration and authentication (linked to Q-03)

**Current status** — Approved provider direction; tenant setup, application configuration, flow settings and deployment prerequisites remain unverified.

**Problem statement** — Q-03 approves Microsoft Entra ID and OIDC Authorization Code + PKCE, but does not identify which Entra product will provide production registration and account authentication. Production credential, email-verification and password-recovery workflows must remain with the approved identity provider and must not expand the approved 12-table vGPT database schema.

**Proposed recommendation** — Record the owner's explicit approval, dated 2026-12-19: Production registration and authentication use Microsoft Entra External ID; production password storage, email verification, forgot-password and password-reset workflows are managed by Entra External ID; environment-variable-based local username/password authentication remains Development-only; after successful provider authentication, vGPT resolves or provisions only its internal user profile. This is a linked refinement of Q-03 and does not replace or revise Q-03's approved Entra/OIDC direction.

**Alternatives** — Keep only the generic Microsoft Entra ID selection from Q-03 until a production product is selected; use an app-managed production password provider; or select a different identity service. These alternatives are not approved. An app-managed provider would require a separate identity decision and credential schema approval.

**Advantages and disadvantages** — The approved direction keeps production credentials and account-recovery state outside vGPT, preserves the existing database scope, and assigns account lifecycle to the production identity provider. It introduces Entra External ID tenant, application, user-flow, configuration, billing and operational prerequisites that have not yet been verified.

**Security implications** — Production sign-up and sign-in must complete through the configured External ID OIDC flow. Validate issuer, audience, signature, lifetime, state, nonce and PKCE. Map the validated issuer and stable subject to the existing `identity_issuer` and `identity_subject`; do not use email as the identity key. Keep local credential endpoints and UI unavailable outside Development. User-profile provisioning must not create tenant/project memberships, roles or grants. Do not log or return passwords, tokens, reset links or verification tokens.

**Cost and operational implications** — Verify the required Azure subscription and Entra External ID tenant capabilities, billing model, current free/paid thresholds, expected monthly active users and any email/custom-domain charges. No subscription, licence, tier, free allowance, price, quota or service availability is verified or approved by this decision.

**Database impact** — Preserve the approved 12-table MVP schema. Do not add a credentials table or password fields. On successful authentication, resolve or create the internal `users` profile using the validated identity issuer and subject. Do not automatically create memberships, roles or permission grants.

**UI impact** — Production registration, login, verification, resend and password recovery are identity-provider flows; vGPT must not collect or manage production passwords. The existing Development-only local sign-in remains a separate path. Exact redirect, logout, error and return-URL behavior must be confirmed against the configured Entra External ID application before UI integration.

**Dependencies** — Q-03, Q-04, Q-13, ARCH-08

**Required reviewers** — Project Owner, Identity/Architecture, Security, Backend, Operations, Finance/Billing

**Acceptance criteria** — Proposed checks, not tested: (1) the production application uses an approved External ID tenant and app registration; (2) registered redirect/logout URLs exactly match deployed HTTPS origins; (3) approved user flows provide and pass real sign-up, sign-in, email-verification and password-recovery tests; (4) validated `iss`/`sub` map idempotently to one internal user profile; (5) production login never invokes local credential endpoints; (6) profile provisioning creates no tenant/project memberships, roles or grants; (7) the database remains at the approved 12-table scope; and (8) subscription, capability, pricing and expected-user cost evidence is recorded before deployment approval.

**Final decision** — Approved by the project owner on 2026-12-19: Production registration and authentication use Microsoft Entra External ID; production password storage, email verification, forgot-password and password-reset workflows are managed by Entra External ID; environment-variable-based local username/password authentication remains Development-only; vGPT resolves or provisions its internal user profile after successful identity-provider authentication; registration grants no tenant membership, project membership, role or permission; and the approved 12-table database schema is preserved with no credential table or password fields. This decision is linked to Q-03 and does not alter Q-03's recorded approval.

**Approval status** — Approved for the stated production provider and responsibility boundaries by explicit owner instruction dated 2026-12-19. Entra tenant/app settings, supported flows, claims, redirect/logout configuration, subscription/licensing/cost, secure deployment configuration and implementation/test evidence remain outstanding. No implementation or deployment configuration is approved by this record.

### Q-04 — Role and resource permission matrix

**Current status** — Approved role baseline, authorization boundaries and support for configurable resource-level grants; specific grant values and resolution semantics remain unresolved.

**Problem statement** — The owner has approved five baseline roles and mandatory authorization rules. Exact per-role, per-action, per-tenant/project/resource grants remain to be configured and approved.

**Proposed recommendation** — Record the approved role baseline: Platform Admin (global platform administration); Company Admin (company and tenant administration); Project Admin (project administration); Project Member (authorized project operations); Viewer (read-only access). Support configurable resource-level grants with explicit scope and least-privilege enforcement. The owner has not approved concrete role/action/resource grant values or conflict-resolution behavior; do not infer them from role titles.

**Alternatives** — Role-only checks are simpler but cannot express project/resource scope. Attribute-only rules are flexible but harder to review.

**Advantages and disadvantages** — The five-role baseline and explicit scoped grants support least-privilege configuration. The flexible grant model requires a defined policy, review process and comprehensive authorization tests.

**Security implications** — Users may belong to multiple companies. Company membership grants no automatic access to all projects; project membership grants no automatic access to all resources. Enforce authorization server-side in ASP.NET Core APIs. Agents and MCP tools cannot grant themselves permissions. Protected actions require authorized human approval. Platform Admin does not automatically receive customer project data access. UI visibility is advisory. Grant policy must not widen membership scope; exact grant values and overlap/precedence behavior remain unresolved.

**Cost and operational implications** — Maintain permission policy and review changes; avoid manual grants without audit.

**Database impact** — The owner-approved direction requires a separately assignable platform role, role grants that identify permission and scope, and enforced alignment between role scope and membership-assignment scope. Concrete grant values remain open. Platform vs tenant/project audit events must be stored separately under the owner's database direction.

**UI impact** — Display the five approved role names where roles are presented. Navigation/actions reflect backend-provided capabilities; do not imply company-wide project access or project-wide resource access. Platform Admin UI does not imply customer project data visibility. Exact action visibility awaits the grant matrix.

**Dependencies** — Q-03, ARCH-01, ARCH-02, Q-11

**Required reviewers** — Security, Product, Architecture, Backend

**Acceptance criteria** — Proposed, not tested: (1) the authorization model lists exactly the five approved baseline roles; (2) a user assigned to two companies can access only resources allowed by explicit company, project and resource grants; (3) company membership alone does not authorize a project and project membership alone does not authorize a resource; (4) ASP.NET Core API checks deny unauthorized access regardless of UI state; (5) agent/MCP requests cannot alter grants; (6) a protected action cannot proceed without an authorized human approval; and (7) Platform Admin access to customer project data requires a separate explicit grant. Detailed permission combinations remain for separate approval.

**Final decision** — Approved baseline roles: Platform Admin, Company Admin, Project Admin, Project Member and Viewer, with the scope descriptions above. Approved rules: multi-company membership is allowed; company membership does not grant all projects; project membership does not grant all resources; ASP.NET Core APIs enforce authorization server-side; agents and MCP tools cannot grant themselves permissions; protected actions require authorized human approval; and Platform Admin has no automatic customer project data access. Support configurable resource-level grants with explicit scope and least-privilege enforcement. Concrete permission keys, grant values, role combinations and conflict-resolution behavior remain unresolved and require separate approval.

**Approval status** — Approved by explicit project-owner instructions, “Record Q-04 Authorization Decision” and “Close vGPT MVP Database Design Gaps,” for the five-role baseline, mandatory boundaries and support for configurable scoped resource-level grants under least-privilege enforcement. Specific grants and policy semantics remain open; no implementation is authorized.

### Q-07 — MVP scope and release boundary

**Current status** — Needs User Decision (Step 4).

**Problem statement** — P0/P1 labels and phase sequencing do not define a final MVP or the Layer C delivery scope.

**Proposed recommendation** — Review the source P0 set as the MVP candidate. Explicitly decide P1, global administration, approvals and Layer C inclusion. Keep mandatory security controls for any enabled operation.

**Alternatives** — A smaller shell demo reduces effort. A broader agentic journey gives stronger evidence but needs more dependencies.

**Advantages and disadvantages** — A scoped release improves predictability with deferred capability tradeoffs.

**Security implications** — Never defer authorization, redaction or required approvals for an enabled action.

**Cost and operational implications** — Estimate the selected release and dependencies; the 15-day Phase 1 target is conditional and does not cover full platform delivery.

**Database impact** — Defer physical schema changes until scope is selected. Identify which proposed entities support included capabilities and which are deferred.

**UI impact** — Map the 18 detailed screen definitions and supplemental navigation areas to explicit include/defer decisions. Preserve the source P0/P1 labels.

**Dependencies** — Q-03, Q-04, ARCH-02 through ARCH-08, Q-11, Q-15

**Required reviewers** — Product, Delivery, Architecture, Security, QA

**Acceptance criteria** — A scope matrix lists an include/defer outcome and phase exit evidence for all 18 detailed definitions and each supplemental area. Every enabled protected action has a required security and approval control mapped. The 15-day option is labeled Phase 1 only unless separately re-estimated.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### Q-08 — Upload types, limits and scanning

**Current status** — Needs User Decision (Step 4).

**Problem statement** — Supported files, size limits and safe processing are not defined.

**Proposed recommendation** — Approve an allowlist and limits with scanning and safe storage before enabling uploads or ingestion.

**Alternatives** — Broad formats improve coverage but increase parser exposure. A narrow initial set reduces risk and usefulness.

**Advantages and disadvantages** — Validation and scanning protect ingestion, with processing latency and operational cost.

**Security implications** — Quarantine rejected or unscanned content; enforce project scope during storage and retrieval.

**Cost and operational implications** — Budget for storage, scanning and processing capacity.

**Database impact** — Retain document/version and ingestion state; decide metadata retention.

**UI impact** — Show supported types, limits, progress and safe failure reasons.

**Dependencies** — Q-12, Q-13, ARCH-02

**Required reviewers** — Security, Product, Backend, Operations

**Acceptance criteria** — Proposed tests reject one disallowed type, one over-limit file and one failed scan. Only a clean, authorized project document becomes retrievable.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### Q-09 — Workflow authoring format

**Current status** — Owner approval stated; exact authoring outcome requires clarification.

**Problem statement** — Mermaid versus structured authoring remains open in the specification.

**Proposed recommendation** — Prefer validated structured definitions for execution and permit Mermaid representation only if its mapping is unambiguous. Confirm the initial authoring experience with Product.

**Alternatives** — Mermaid-first is approachable but may lack execution details. Structured-only simplifies validation but can be less visual.

**Advantages and disadvantages** — A canonical executable definition improves validation at the cost of authoring and conversion work.

**Security implications** — Treat definitions as untrusted and prohibit embedded permission grants.

**Cost and operational implications** — Validate and version definitions and their executable representation.

**Database impact** — Version workflow source and its validated executable representation if required. Confirm how versions are linked before any schema revision.

**UI impact** — Decide editor mode, preview and validation feedback in Workflows. Keep the full visual designer outside initial scope unless separately approved.

**Dependencies** — ARCH-05, ARCH-06, Q-07

**Required reviewers** — Product, Architecture, Backend, UX

**Acceptance criteria** — Reviewers can identify the selected authoring mode and its execution mapping. A workflow with a missing end node or invalid dependency is rejected before publication. Equivalent supported representations produce the same validated plan when both are included.

**Final decision** — The project owner has stated Q-09 is approved, but the chosen initial authoring format is not recorded. The source allows Mermaid or structured definitions; neither option is inferred as selected. Clarification is required.

**Approval status** — Owner approval of Q-09 is stated in the project-owner approval instruction. The exact approved authoring outcome is not established.

### Q-10 — Initial MCP servers and tools

**Current status** — Owner approval stated; exact server/tool outcome requires clarification.

**Problem statement** — The first-release server/tool inventory and transport scope are unspecified.

**Proposed recommendation** — Approve a minimal named inventory with per-project and per-agent allowlists. Discovery never grants permission.

**Alternatives** — A broad catalog increases flexibility but expands review burden. A narrow catalog limits integrations.

**Advantages and disadvantages** — Explicit grants reduce exposure while requiring ongoing tool and schema reviews.

**Security implications** — Validate server identity, transport, arguments and action scope at invocation; restrict command and network access.

**Cost and operational implications** — Account for connection, review and support costs per integration.

**Database impact** — Maintain tenant catalog, project bindings and explicit tool grants; references contain no secrets.

**UI impact** — Show discovered versus authorized tools and assignment status separately.

**Dependencies** — Q-04, Q-11, Q-13, ARCH-02

**Required reviewers** — Security, Architecture, Product, Backend

**Acceptance criteria** — The inventory names each included server and tool and its project/agent grants. Proposed tests deny one discovered but ungranted tool and deny invocation after revocation.

**Final decision** — The project owner has stated Q-10 is approved, but no initial MCP server/tool inventory or transport scope is recorded. The recommendation for a minimal allowlisted inventory is not treated as approved. Clarification is required.

**Approval status** — Owner approval of Q-10 is stated in the project-owner approval instruction. The exact approved server/tool outcome is not established.

### Q-11 — Protected actions and human approvals

**Current status** — Owner-approved principle; protected-action details remain open.

**Problem statement** — The protected action inventory, approver rights and expiry rules are unresolved.

**Proposed recommendation** — Define protected actions by scope and mode. Bind each decision to the exact action, target, evidence and policy version. Require revalidation before resumption.

**Alternatives** — Manual approval for every action is costly. Broad automatic approval reduces friction but risks unauthorized effects.

**Advantages and disadvantages** — Target-bound approval supports accountability with human wait times and workflow complexity.

**Security implications** — No agent self-approval or replay of expired, superseded or altered actions.

**Cost and operational implications** — Plan reviewer coverage and expiry handling; delays affect throughput.

**Database impact** — Retain requests, decisions, policy references and correlation with the run/step.

**UI impact** — Show target, risk, expiry and decision evidence in Approvals and Runs.

**Dependencies** — Q-04, Q-12, ARCH-06, ARCH-08

**Required reviewers** — Product, Security, Backend, Architecture

**Acceptance criteria** — The policy lists protected actions, eligible approvers and expiry rules. Proposed tests deny an unauthorized approver and reject use of expired, altered or rejected action evidence.

**Final decision** — Human approval is required for protected actions. The owner approved this principle; the protected-action inventory, eligible approvers and decision/expiry/checkpoint rules are not recorded and require clarification.

**Approval status** — Owner approved the protected-action human-approval principle in the project requirements. Q-11 is approved at this principle level only; its exact action and policy outcomes remain open.

### Q-12 — Retention, audit and export

**Current status** — Approved for the Q-12 policy baseline by the project owner's current instruction. This does not approve the overall database schema, database creation, or any unlisted permission grant.

**Problem statement** — Audit coverage and operation require a consistent policy for security accountability, integrity, sensitive data, retention, access, deletion and traceability.

**Proposed recommendation** — Owner-approved baseline: mandatory authentication/authorization, tenant/project administration, membership/role, permission grant/revocation, security-sensitive configuration and administrative events; controlled append-only writes; restrict normal application DB updates/deletes; protected backups and monitoring; no hash chaining in MVP; prohibit secrets and redact allowlisted fields; configurable retention by category/stream with a provisional 365-day default subject to legal/regulatory/contractual requirements; separate platform and tenant/project access, explicit authorization and deny-by-default; no automatic Platform Admin customer audit access; export deferred from MVP; controlled expiry/deletion with legal-hold exceptions; human/system/service/workload actor categories; retain nullable run/session IDs and correlation IDs without deferred tables; protected-action audit disabled until Q-11 protected-action policy is approved.

**Alternatives** — Hash chaining or external immutable storage is deferred; audit export is deferred; retention may vary by category and stream rather than one value for every record.

**Advantages and disadvantages** — Provides consistent security evidence while reducing sensitive-data exposure. Protected backups and monitoring are less tamper-evident than cryptographic chaining; 365 days may be inappropriate for some categories or jurisdictions and must be adjusted to applicable obligations.

**Security implications** — Enforce server-side scope checks and deny by default. Keep platform audit separate from tenant/project audit. Platform Admin has no automatic customer project audit access. The controlled writer allowlists/redacts fields and never persists passwords, tokens, API keys or secrets. Agents/tools cannot self-grant. Q-04's concrete grants remain open and are not created here.

**Cost and operational implications** — Retention is configurable by event category and stream; 365 days is a proposed default baseline only. Storage, archival, legal-hold, expiry/deletion monitoring and backup verification need operational ownership and cost review. Export is outside MVP.

**Database impact** — Use only existing `audit_events` and `platform_audit_events`. No new table or DDL change is required by this policy baseline. Keep approved nullable run/session trace identifiers without FKs to deferred tables, plus correlation and generic resource references. Retention configuration and legal-hold execution representation must be defined without assuming new schema.

**UI impact** — Preserve separate platform and tenant/project audit contexts and only show entries within server-authorized scope. Do not provide audit export in MVP. Do not expose secrets or imply Platform Admin automatically sees customer project events.

**Dependencies** — Q-03 identity inputs; Q-04 authorization boundaries and later grant matrix; Q-11 protected-action inventory and approval rules; Q-15 named operational/sign-off ownership; applicable legal, regulatory and contractual review of retention/deletion.

**Required reviewers** — Security, Product, Operations, Architecture, and legal/privacy review for applicable retention and deletion obligations. Named operational owners remain subject to Q-15.

**Acceptance criteria** — (1) Approved event catalog maps each required category to actor/scope/action/time/outcome and audit stream. (2) Cross-tenant/project reads are denied absent explicit scope authorization; Platform Admin has no automatic customer audit access. (3) Normal application DB identity cannot update/delete audit rows; controlled writer is the normal append path. (4) tests reject/redact passwords, tokens, API keys and secret fields. (5) retention is configurable by stream/category and uses 365 days only as a provisional default until applicable obligations are reviewed; expiry and legal-hold behavior are testable. (6) exports and protected-action audit are absent until separately authorized by this decision and Q-11 respectively. (7) run/session IDs remain traceability-only with no database FK validation in this phase.

**Final decision** — The owner approved the 16-item Q-12 baseline stated in the current instruction. The 365-day value is a provisional configurable default subject to applicable legal/regulatory/contractual requirements. Audit export and cryptographic hash chaining are excluded from MVP. Protected-action audit events remain disabled until Q-11's protected-action inventory and rules are approved. No new permission grants, schema tables, or DDL changes are approved by Q-12.

**Approval status** — Approved for the policy baseline only. Legal/contractual applicability review, detailed event-field mapping, named operational ownership and implementation validation remain outstanding. Overall database schema and database creation remain not approved.

**Schema note** — The separate owner-approved audit FK adjustment remains unchanged; `run_id` and `session_id` have no database-level FK validation in this phase.
### Q-13 — Cloud infrastructure and runtime support

**Current status** — Needs User Decision (Step 4).

**Problem statement** — Platform hosting and initial customer project target support are unselected and must be decided separately.

**Proposed recommendation** — Evaluate Azure as a candidate for hosted platform deployment. Approve a minimal project-target matrix independently. Keep AWS and Kubernetes unapproved pending target-specific review.

**Alternatives** — Local hosting avoids cloud dependency for a demo. Multi-cloud support broadens reach but increases operational burden.

**Advantages and disadvantages** — A limited initial matrix reduces operations while leaving portability decisions open.

**Security implications** — Verify identities, network paths, data residency, target permissions and environment separation.

**Cost and operational implications** — Verify access, region, quotas, service terms and actual costs. No free tier or subscription access is assumed.

**Database impact** — Represent provider, runtime and target separately with scoped references.

**UI impact** — Show only supported and authorized target combinations in project configuration.

**Dependencies** — ARCH-02, ARCH-03, ARCH-07, Q-14

**Required reviewers** — Architecture, Security, Operations, Product

**Acceptance criteria** — A support matrix names platform hosting separately from project targets, with provider, runtime, region, owner and exclusions. Each candidate has access, security and cost review evidence before selection.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### Q-14 — Capacity, performance and streaming targets

**Current status** — Needs User Decision (Step 4).

**Problem statement** — Concurrency, availability, latency and event replay targets lack measurable values.

**Proposed recommendation** — Set workload assumptions and measurable service objectives before sizing. Define bounded concurrency, queue behavior and event replay expectations.

**Alternatives** — Conservative limits reduce capacity risk but may constrain users. Higher targets increase infrastructure and testing cost.

**Advantages and disadvantages** — Explicit objectives guide sizing and failure recovery, but measuring them requires representative workloads and sustained testing.

**Security implications** — Enforce tenant quotas and scoped stream authorization on reconnect.

**Cost and operational implications** — Measure worker, storage, model and telemetry cost under representative load.

**Database impact** — Assess event ordering, retention and query indexes against the workload.

**UI impact** — Show pending, delayed and disconnected states from confirmed backend events.

**Dependencies** — ARCH-06, ARCH-07, Q-12, Q-13

**Required reviewers** — Architecture, Operations, QA, Product

**Acceptance criteria** — A workload profile specifies concurrency, latency, availability and replay targets with measurement methods. Proposed load and reconnect tests meet those approved targets without duplicate work or cross-scope events.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### Q-15 — Decision ownership and sign-off

**Current status** — Open.

**Problem statement** — The source names approval roles without assigned people or complete sign-offs.

**Proposed recommendation** — Name accountable reviewers and record decisions, conditions and dates for Product, Architecture, Security, QA and release as applicable.

**Alternatives** — Role-only ownership is quick but leaves escalation unclear. Named delegates improve accountability with coordination overhead.

**Advantages and disadvantages** — Explicit gates prevent accidental approval of unresolved architecture, with review effort and potential scheduling delays.

**Security implications** — Separate approver authority from execution and record exceptions.

**Cost and operational implications** — Assign decision owners and review capacity before scheduling commitments.

**Database impact** — Record decision provenance and approval evidence according to governance policy.

**UI impact** — No new UI is implied by this documentation decision.

**Dependencies** — All decisions in this register

**Required reviewers** — Product, Architecture, Security, QA, Delivery

**Acceptance criteria** — Every in-scope decision has a named accountable reviewer, target review date and recorded outcome with conditions if applicable. Unassigned decisions remain open.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### ARCH-01 — Company and project tenancy boundary

**Current status** — Owner-approved direction; detailed sharing and enforcement decisions remain open.

**Problem statement** — The original design scopes projects to tenants but the company mapping and sharing boundaries need explicit closure.

**Proposed recommendation** — Use one company per tenant and multiple independent projects per tenant. Keep project data private by default and require explicit grants for reusable tenant assets.

**Alternatives** — A separate organization hierarchy adds flexibility but lacks a current requirement. Global sharing simplifies reuse but increases leakage risk.

**Advantages and disadvantages** — A single company boundary clarifies ownership and reduces accidental sharing. It requires explicit handling for users with memberships in multiple tenants.

**Security implications** — Tenant membership alone does not grant every project resource. Cross-tenant sharing requires separate review.

**Cost and operational implications** — Tenant-scoped operations require isolation tests and access administration.

**Database impact** — Retain tenants, projects and memberships with matching scope references; no organization table is implied.

**UI impact** — Show active company and project; clear project context when switching companies.

**Dependencies** — Q-03, Q-04

**Required reviewers** — Product, Architecture, Security

**Acceptance criteria** — Two companies each manage multiple projects; unauthorized cross-company and cross-project operations are denied.

**Final decision** — One company is one tenant; a tenant may contain multiple independent projects. Project resources remain separated, and access across company/project boundaries requires explicit authorization. Detailed membership, sharing and enforcement rules remain open.

**Approval status** — Owner approved this direction in the project requirements and explicitly listed ARCH-01 as approved. Approval is limited to the stated company/tenant and multiple-project boundary; the remaining recommendation details are not automatically approved.

### ARCH-02 — Layer C workspace and trust boundary

**Current status** — Owner-approved isolation direction; trust-boundary and implementation decisions remain open.

**Problem statement** — The isolation unit, identity and network boundary for untrusted project work are unresolved.

**Proposed recommendation** — Require project-scoped workspaces and short-lived workload authorization per run. Allow shared infrastructure only after threat-model validation. Restrict network, filesystem and resource use.

**Alternatives** — Dedicated infrastructure strengthens separation at higher cost. Shared workers reduce cost but require strict isolation and cleanup.

**Advantages and disadvantages** — Scoped dispatch limits the impact of compromised agents or tools, while sandboxing and cleanup add runtime overhead.

**Security implications** — Deny cross-project access, restrict egress and prevent secret leakage through reuse.

**Cost and operational implications** — Budget for sandboxing, limits, cleanup and incident response.

**Database impact** — Record run scope, workload identity reference and cleanup outcome without secret values.

**UI impact** — Show authorized runtime health and safe failure state only.

**Dependencies** — ARCH-01, Q-04, Q-13, Q-14

**Required reviewers** — Security, Architecture, Operations, Backend

**Acceptance criteria** — Concurrent projects cannot access each other’s files, tools or secrets; revoked access and cleanup failures are handled safely.

**Final decision** — Each project requires its own configurable, isolated execution environment (Layer C), with user and workload identities kept separate. The isolation unit, workspace mechanism, network/egress controls, provisioning, credential scope and cleanup behavior are not selected by this outcome.

**Approval status** — Owner approved the project-specific isolation direction and explicitly listed ARCH-02 as approved. Detailed trust-boundary and implementation recommendations remain open.

### ARCH-03 — Environment provisioning and lifecycle

**Current status** — Owner approval stated; exact environment lifecycle outcome requires clarification.

**Problem statement** — Creation, confirmation, provisioning and retirement have no complete state contract.

**Proposed recommendation** — Separate project creation from authorized activation. Validate desired configuration, confirm provisioning where needed, track observed state and reconcile partial failures. Require explicit retirement authority.

**Alternatives** — Manual setup reduces automation but adds drift. Automatic setup improves repeatability while increasing privilege and failure risk.

**Advantages and disadvantages** — Idempotent operations and explicit ownership reduce duplicate or unintended resources, with reconciliation and state-tracking overhead.

**Security implications** — Never provision or delete external resources on metadata creation alone.

**Cost and operational implications** — Track external resource cost, ownership and cleanup; define retry and orphan handling.

**Database impact** — Represent environment identity, desired/observed state, operation history and profile version as logical requirements.

**UI impact** — Wizard and overview show confirmation, readiness and safe recovery states.

**Dependencies** — ARCH-02, ARCH-04, Q-13, Q-11

**Required reviewers** — Product, Architecture, Operations, Security

**Acceptance criteria** — Repeated confirmation creates no duplicates; failed provisioning is reconcilable; retirement cannot delete unauthorized resources.

**Final decision** — Not recorded. The project owner explicitly listed ARCH-03 as approved, but the available materials do not establish whether project creation is separate from provisioning, how activation/retirement works, or which recovery/lifecycle recommendation was accepted. Clarification is required; the proposed recommendation is not presumed adopted.

**Approval status** — Owner approval of ARCH-03 is stated in the project-owner approval instruction. Exact approved lifecycle outcome is not established.

### ARCH-04 — Company defaults and project overrides

**Current status** — Owner-approved principle; precedence and propagation details remain open.

**Problem statement** — Precedence, lock rules and propagation are unspecified.

**Proposed recommendation** — Apply mandatory platform constraints and tenant policy first, then tenant defaults, then explicitly permitted project and environment overrides. Reject conflicts and pin effective configuration per run.

**Alternatives** — Copying defaults is simple but drifts. Live inheritance reduces duplication but can change behavior unexpectedly.

**Advantages and disadvantages** — Versioned resolution makes drift and audit visible, at the cost of additional validation. Copying defaults is simpler but can drift.

**Security implications** — Defaults never grant access or weaken protected policy. Recheck authorization at use and reject conflicting overrides.

**Cost and operational implications** — Maintain a resolver and version history. Define how default changes affect existing projects and active runs.

**Database impact** — Record defaults, overrides, provenance and effective versions without secrets. The current settings JSON does not define inheritance.

**UI impact** — Show inherited and overridden values with permission-aware editing and validation.

**Dependencies** — ARCH-01, Q-04, Q-11

**Required reviewers** — Product, Architecture, Security, Backend

**Acceptance criteria** — For a locked setting, an override is rejected. For an overridable setting, a valid project value wins over the tenant default and an out-of-policy value is rejected. A run retains its effective profile version after a default changes.

**Final decision** — Company-level defaults and permitted project-level overrides are required, with explicit precedence. The exact precedence hierarchy, locked fields, propagation to existing projects, and behavior for active runs are not recorded. The recommendation's specific ordering is not presumed approved.

**Approval status** — Owner approved the defaults/overrides principle and explicitly listed ARCH-04 as approved. Only the stated principle is recorded as approved; resolution details remain open.

### ARCH-05 — Agent contracts and central orchestration

**Current status** — Owner-approved orchestration direction; agent contracts and operating semantics remain open.

**Problem statement** — Role labels and runtime configuration do not define independent agent contracts or scheduler authority.

**Proposed recommendation** — Define versioned input/output, work types, tools, resource limits and handoffs. Use a central authoritative coordinator to select permitted agents and persist run state. Pin agent versions.

**Alternatives** — A fixed single-agent flow is simpler but limits specialization. Independent schedulers increase flexibility but complicate governance.

**Advantages and disadvantages** — Central coordination makes decisions and handoffs traceable, with additional scheduler and contract maintenance.

**Security implications** — Agents cannot grant their own permissions or select unassigned tools. Validate inputs and outputs at trust boundaries.

**Cost and operational implications** — Contract validation and coordination require runtime development, monitoring and operational ownership.

**Database impact** — Bind runs to agent versions and record validated output references and correlation identifiers.

**UI impact** — Show assigned roles, decisions, health and run context from backend state.

**Dependencies** — ARCH-02, ARCH-06, Q-04, Q-10

**Required reviewers** — Architecture, Backend/Runtime, Security, Product

**Acceptance criteria** — A two-agent handoff records both version identifiers and the validated output reference. An invalid output is rejected before dispatch to the next agent. An unassigned tool invocation is denied.

**Final decision** — A central orchestrator coordinates agent work. Microsoft Agent Framework is the confirmed framework for the planned agent implementation phase. Versioned input/output contracts, agent selection, tool grants, handoff formats, durable state and scheduler authority remain unrecorded. Do not treat the proposed contract details as approved.

**Approval status** — Owner approved ARCH-05 and the central-orchestration direction; Microsoft Agent Framework is separately owner-confirmed for its planned phase. Approval does not extend to the proposed detailed agent contract or runtime semantics.

### ARCH-06 — Workflow execution, retry and recovery semantics

**Current status** — Owner-approved coordination requirement; execution and recovery semantics remain open.

**Problem statement** — Authoring format and approval policy do not settle durable scheduling or side-effect recovery.

**Proposed recommendation** — Persist dependency and attempt state, dispatch ready steps only, bound retries and use idempotency or reconciliation for side effects. Pause for action-bound approval and recheck on resume.

**Alternatives** — In-memory execution is simpler but loses recovery state. Unbounded retries improve apparent progress but risk duplicate effects and cost.

**Advantages and disadvantages** — Durable state enables recovery and traceability but adds coordination and storage overhead. In-memory state is simpler and loses recovery evidence.

**Security implications** — Bind approvals to the exact action and target. Recheck authorization on resume and prevent replay of superseded decisions.

**Cost and operational implications** — Budget for durable event storage, bounded retries and failure/recovery testing.

**Database impact** — Assess workflow-version links, step dependencies, attempts, checkpoints and event ordering.

**UI impact** — Show attempts, status and safe retry/cancel actions. Reconnection must not duplicate work.

**Dependencies** — Q-09, Q-11, Q-14, ARCH-05

**Required reviewers** — Architecture, Backend/Runtime, Security, QA

**Acceptance criteria** — A dependent step cannot start before its required predecessor succeeds. After a worker restart, a completed side effect is not repeated. An expired approval blocks resumption and each retry is recorded against its prior attempt.

**Final decision** — Central coordination must cover dependencies, handoffs, retries and human approvals. Specific dependency scheduling, retry limits, idempotency, cancellation, recovery, checkpoint/resume and side-effect reconciliation semantics are not recorded. The recommendation is not presumed approved beyond the stated requirement.

**Approval status** — Owner approved ARCH-06 and the stated coordination requirement. Detailed execution/recovery semantics remain open for clarification.

### ARCH-07 — AI model provider and demo strategy

**Current status** — Proposed for review.

**Problem statement** — No model provider, paid subscription or cloud endpoint is approved. Infrastructure hosting does not select an AI model.

**Proposed recommendation** — Use provider-neutral model configuration. For a demo, evaluate an already available local Ollama model if hardware and access permit. Otherwise use clearly labeled simulated responses for a UI-only demo or seek approval for a verified hosted endpoint. Do not assume paid Azure OpenAI access.

**Alternatives** — Local inference avoids a paid endpoint dependency but consumes hardware and may differ in quality. Hosted inference requires verified access and terms. Simulation cannot validate model behavior.

**Advantages and disadvantages** — Local inference avoids a paid endpoint dependency but consumes hardware and may differ in quality. Hosted inference needs verified access and terms. Simulation cannot validate model behavior.

**Security implications** — Keep prompts and outputs scoped and redacted. Do not expose a local endpoint publicly or silently send data to another provider.

**Cost and operational implications** — Check hardware, latency and local cost. Verify hosted terms, region, quota, privacy and cost before selection.

**Database impact** — Store provider/deployment references, budgets and usage metadata without keys.

**UI impact** — Show authorized model reference, budget and availability. Label simulated demo behavior.

**Dependencies** — Q-03, Q-13, Q-14, Q-07

**Required reviewers** — Product, Architecture, Security, Operations

**Acceptance criteria** — The demo plan identifies one explicit mode and its limitations. A local model is used only after availability and hardware checks; simulation is labeled and does not count as model validation. No paid endpoint or automatic provider fallback is assumed.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### ARCH-08 — Development, testing and deployment authority

**Current status** — Proposed for review.

**Problem statement** — The original plan releases vGPT itself. Customer project delivery authority and lifecycle scope remain unresolved.

**Proposed recommendation** — Initially coordinate approved work and record evidence. Permit repository writes and sandbox checks only under explicit policy. External deployment requires separate integration authorization and protected-action approval. Customer release authority remains with its approved process.

**Alternatives** — Tracking only reduces risk but limits automation. Direct deployment increases capability and production exposure.

**Advantages and disadvantages** — Coordinating approved work limits production exposure but leaves release execution with the customer. Direct deployment increases automation and operational risk.

**Security implications** — Separate test and production identities. Bind approval to the exact change and target.

**Cost and operational implications** — Integrations and evidence tracking incur support costs. Direct production control has greater operational burden.

**Database impact** — Assess links among source revision, run, test evidence and approval. Defer release records until scope is approved.

**UI impact** — Use existing Runs, Approvals and Audit views where supported. Distinguish proposed and completed work.

**Dependencies** — Q-07, Q-10, Q-11, Q-13, ARCH-02

**Required reviewers** — Product, Delivery, Security, Architecture, QA

**Acceptance criteria** — Read and Suggest produce zero repository writes. An authorized sandbox check records the source revision and result. A production action without the required target-bound approval is denied.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

### ARCH-09 — Data architecture and integrity boundaries

**Current status** — Proposed for review.

**Problem statement** — The 43-table proposal does not fully represent effective profiles, runtime lineage or shared asset grants.

**Proposed recommendation** — Retain PostgreSQL as the documented relational baseline for review. After scope decisions, assess logical additions for profiles, execution lineage and tenant asset grants. Enforce scope and parent consistency with service checks and reviewed constraints.

**Alternatives** — Keeping flexible JSON minimizes initial schema work but weakens validation. More explicit relations improve integrity and increase migration effort.

**Advantages and disadvantages** — Explicit relationships improve integrity but increase migration effort. Flexible JSON reduces initial schema work and requires additional validation.

**Security implications** — Foreign keys do not replace authorization. Review role scope, actor membership, audit scope and selected asset/version consistency.

**Cost and operational implications** — Plan backup, restore, retention, concurrency and migration review before implementation.

**Database impact** — Assess logical additions for effective profiles, execution lineage and tenant asset grants after scope decisions. Do not choose a table count or migration here.

**UI impact** — Expose backend-confirmed state through contracts, independent of physical tables.

**Dependencies** — ARCH-01 through ARCH-08, Q-04, Q-12

**Required reviewers** — Architecture, Database, Security, Backend

**Acceptance criteria** — A reviewed logical model maps each scoped run to profile, agent and workflow versions and any required approval. Mismatched tenant/project or asset/version references are rejected in proposed integrity tests. Backup/restore and retention plans identify owners and verification steps.

**Final decision** — Not recorded.

**Approval status** — Pending review. No approval recorded.

## 4. Traceability and open issues

- Q-03 records the approved Entra/OIDC direction; linked AUTH-01 separately records the approved Production Entra External ID refinement and Development-only local credential boundary. Q-04 covers permissions. ARCH-01 and ARCH-02 cover ownership and runtime isolation. ARCH-04 covers configuration precedence.
- Q-07 covers release scope, Q-08 upload policy, Q-09 authoring, Q-10 MCP inventory, Q-11 approval policy, Q-12 retention/audit, Q-13 infrastructure targets, Q-14 service objectives and Q-15 sign-off. ARCH-03 covers environment lifecycle, ARCH-05 agent contracts, ARCH-06 execution semantics, ARCH-07 model strategy, ARCH-08 delivery authority and ARCH-09 data integrity.
- Q-02 and Q-06 remain in Step 4 for frontend version and branding decisions. They are dependencies of implementation planning, with no duplicate architecture decisions here. Q-01 and Q-05 record narrow greenfield findings and do not approve contracts.
- The specification’s draft/pending sign-off conflicts with the execution plan’s final-baseline label. Draft project creation is described, while wizard save/resume is conditional. Clarify these separately.
- The specification supports gated Apply and a bug-fix journey. The expanded customer lifecycle and Layer C provisioning need scope decisions. Plan §8.4 describes releasing vGPT itself.
- Platform cloud hosting, customer deployment targets and AI model endpoints are distinct decisions. Azure access, model availability, quotas, cost and terms have not been verified. No paid model access is assumed.
- The 43-table proposal and frontend routes remain unapproved. No runtime, API or isolation evidence is established by these documents. Named reviewers, permission matrix, support matrix, targets and cost limits remain missing.

## 5. Final validation summary

- Confirmed the original 20 decisions (11 Q and 9 ARCH) plus linked AUTH-01, for 21 unique decision headings. Q-03 remains unchanged. AUTH-01 records only the owner-approved Production Entra External ID direction and its explicit boundaries; tenant/app settings and capabilities remain unverified. Q-04 role/boundary outcomes are recorded from owner instructions. ARCH-01/02/04/05/06 and the Q-11 human-approval principle record only supported outcome scope; Q-04's configurable grant values and ARCH-03/Q-09/Q-10 outcomes remain open.
- Checked the 14 fields in the required order for each decision. Corrected field shifts in Q-07, Q-09 and ARCH-04 through ARCH-09, including database/UI impacts, dependencies and reviewer roles.
- Replaced missing acceptance criteria with proposed observable checks. The criteria are future validation evidence and have not been executed.
- Cross-checked scope against the Step 4 register, enterprise baseline §§3–16, product-wide gap analysis and architecture review closure §§3–9. Q-09 covers authoring, Q-11 covers approval policy and ARCH-06 covers execution/recovery. Q-13 covers infrastructure targets while ARCH-07 covers model access.
- Dependencies identify related review decisions and do not prescribe a strict approval order. Q-15 remains open for named ownership. Q-02 and Q-06 remain outside this register’s unchanged scope.
- Company equals tenant. Azure remains a candidate, AWS and Kubernetes support remain unapproved, and no paid model access is assumed. No deployment authority is inferred.
- The other entries remain as recorded: Q-07, Q-08, Q-13 and Q-14 are Needs User Decision; Q-15 is Open; ARCH-07 through ARCH-09 are Proposed for review. Q-12 policy baseline is approved, subject to legal/contractual validation and implementation details. These decisions do not close their unresolved subdecisions or the Phase 0 exit gate.

## 6. Stop point

The owner-approved outcomes and unresolved details are recorded above. Q-03 is approved as specified and unchanged; AUTH-01 separately approves Production Entra External ID. Verify External ID tenant/app capabilities, flows, claims, subscription/licensing and cost before implementation/deployment. Q-04's five roles and mandatory authorization boundaries are approved; configurable grant values remain for owner review. Owner clarification remains required for ARCH-03, Q-09 and Q-10 before dependent design or implementation. No application code, database schema/DDL, migration, dependency, database instance or cloud resource was changed or created for AUTH-01.




