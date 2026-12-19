# vGPT Phase 0 Exit Package Review

**Status: Review draft. Phase 0 exit is not approved.** This review distinguishes explicit owner-confirmed directions, narrowly approved findings, unresolved questions, and recommendations. It does not approve a design or authorize implementation.

**Subsequent approval update:** This review predates the owner's explicit approval instruction for ARCH-01 through ARCH-06 and Q-03, Q-04, Q-09, Q-10 and Q-11. Use the [architecture approval reconciliation](phase-0-architecture-approval-reconciliation.md) and the updated architecture decision register for current outcomes/statuses. This note does not change the still-open Phase 0 exit gate.

**Later Q-03 closure:** The owner has now explicitly approved Microsoft Entra ID as the initial provider; OIDC Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core API access-token validation and authorization; provider-neutral OIDC integration; and separate user/project workload identities. Entra licensing and tenant capabilities must be verified before deployment; no licence is assumed. Q-04 permission grants remain unresolved. Older statements below that Q-03's provider/flow was unknown are historical findings as of this review and are superseded by `outputs/q-03-identity-decision-closure.md` and the current Architecture Decision Register. Phase 0 exit remains unapproved.

**Later Q-04 closure:** The owner has now approved five baseline roles—Platform Admin, Company Admin, Project Admin, Project Member and Viewer—and the stated company/project/resource access boundaries, ASP.NET Core server-side enforcement, prohibition on agent/MCP self-granting, human approval for protected actions, and no automatic Platform Admin access to customer project data. The owner also approved support for configurable resource-level grants with explicit scope and least-privilege enforcement; concrete grant values and resolution semantics remain open. Older statements below that the role baseline or grant capability was unknown are historical findings and are superseded by `outputs/q-04-authorization-decision-closure.md` and the current Architecture Decision Register. Phase 0 exit remains unapproved.

## 1. Materials reviewed and source limits

- [Technology baseline reconciliation](phase-0-technology-baseline-reconciliation.md).
- [Architecture decision register](../docs/architecture/vgpt-architecture-decision-register.md), [architecture review closure](../docs/architecture/vgpt-architecture-review-closure.md), [enterprise architecture baseline proposal](../docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md), and [product-wide architecture gap analysis](../docs/architecture/vgpt-product-wide-architecture-gap-analysis.md).
- [Step 4 decision register and baseline](../docs/discovery/phase-0-step-4-decision-register-and-baseline.md), [Step 3 API/capability inventory](../docs/discovery/phase-0-step-3-api-capability-inventory.md), and [Step 2 project foundation assessment](../docs/discovery/phase-0-step-2-project-foundation.md).
- [Step 1 requirements and visual reference report](../../docs/discovery/phase-0-step-1-requirements-review.md) and [Step 2 repository assessment](../../docs/discovery/phase-0-step-2-repository-assessment.md), in the parent task workspace rather than under `vGPT/`.
- [Frontend design review](../docs/frontend-design/vgpt-frontend-design-review.md) and [final UI/UX design decisions](../docs/frontend-design/vgpt-final-ui-ux-design-decisions.md), including their approval-status and Group 2 notes.
- [Database design](../docs/database/vgpt-database-design.md), [database design review](../docs/database/vgpt-database-design-review.md), [screen mapping](../docs/database/vgpt-database-screen-mapping.md), [ER diagram](../docs/database/vgpt-entity-relationship-diagram.md), and [PostgreSQL DDL proposal](../docs/database/vgpt-postgresql-ddl-proposal.sql). DDL was read as text only; it was not executed.
- Original UI/UX specification v1.0 and the reconciled Development Execution Plan in Downloads; working extracts are in the parent workspace at `../../work/spec.txt` and `../../work/plan.txt`. These extracts predate the latest reconciliation and are not treated as current technology-status evidence. The specification remains a draft with pending sign-off; its FastAPI-specific integration instructions are superseded by the later ASP.NET Core/C# owner confirmation, while its product requirements remain the scope source.

The older Step 1/2 assessment paths are outside the `vGPT/` root but available in the parent workspace. No evidence of completed stakeholder sign-off was found in the reviewed approval records. The source specification's §13 checklist and formal sign-off table remain pending/blank; the Step 4 checklist remains unchecked.

## 2. Approval ledger: explicit evidence versus recommendations

| Item | Recorded status and evidence | Scope of what is supported |
|---|---|---|
| Step 4 Q-01 | Approved in Step 4 §4, based on the owner's Step 2 instruction and greenfield scaffold. | vGPT is a new project / no authoritative existing application was established. Does not approve architecture or technology. |
| Step 4 Q-05 | Approved in Step 4 §4, based on the owner's Step 3 instruction and current scaffold. | No existing vGPT API/schema artifacts were identified. Does not approve any endpoint, DTO, route, or contract. |
| Technology directions in Step 4 §5.1 | Owner-confirmed on 2026-12-18 and recorded as Approved baseline items in Step 4. | Next.js/React/TypeScript as families (the Step 4 count marks TypeScript approved); ASP.NET Core Web API/C#; Entity Framework Core; PostgreSQL; Microsoft Agent Framework in its planned agent phase; isolated project-specific execution environments. This is direction-level confirmation, not approval of versions, API/schema, identity, cloud services, or isolation implementation. |
| Product/architecture requirements stated by the owner | Direct owner instruction across the technology baseline and Layer C requirements. | Company = tenant, multiple projects per tenant, resource-level authorization, separate user/workload identities, central orchestration, Layer C isolation, human approval for protected actions, PostgreSQL direction. These define requirements/direction; detailed ARCH decisions remain pending in the register. |
| Owner-stated architecture approvals referenced by the final UI/UX design document §1 | The owner's UI finalization request identified ARCH-01, ARCH-02, Q-03 and Q-04, plus “Group 2 decisions,” as approved. The final UI/UX document records this assertion. | This is an explicit owner-stated approval claim, but its exact outcomes are not recorded in the Architecture Decision Register: Q-03/Q-04 remain Needs User Decision; ARCH-01/02 remain Proposed for review. No separate Group 2 decision list or approval record is located. Do not infer an identity provider, role matrix or Group 2 scope. Reconcile the register with the owner's intended outcomes before relying on these as completed gate decisions. |
| Architecture decision register | Q-03, Q-04 and Q-07–Q-14 are **Needs User Decision**; Q-15 is **Open**; ARCH-01–ARCH-09 are **Proposed for review**. Every entry's Approval Status is **Pending review**. | No architecture decision has a final recorded approval. Recommendations and proposed acceptance criteria are not approvals. |
| Specification approval | Specification Document Control describes a draft submitted for review; §13 approval checklist and §13.1 signatories are blank/pending. | The specification is the requirements source used by the project, but completed formal approval is not evidenced by its own record. |
| Execution Plan approval | Plan is titled/recorded as final baseline, but its sign-off table and Phase 0 checklist are not completed in the supplied records. | The plan's “final” label is not evidence that the Phase 0 exit gate or all stakeholder approvals were completed. |

### Recorded-status discrepancy

The technology reconciliation report §4 says Q-15 is Open and “the other entries are Proposed for review.” That summary does not match the per-entry Architecture Decision Register: Q-03 through Q-14 (excluding Q-15) explicitly say **Needs User Decision**, while ARCH-01 through ARCH-09 say **Proposed for review**. The individual register entries and their Approval Status fields provide the specific status evidence. This report does not edit the completed reconciliation report.

Step 4 §15's count of eight Approved items is consistent with the entries in that register: Q-01 and Q-05 plus six owner-confirmed baseline directions. Those eight entries do not include Q-03/Q-04 or an architecture-register decision, and do not approve a schema, specific service choice or Phase 0 exit. The separate owner-stated architecture approval claim and its conflict with the register are recorded below.

The final UI/UX design document §1 also records the owner's earlier statement that ARCH-01, ARCH-02, Q-03 and Q-04 plus Group 2 decisions were approved. This approval claim conflicts with the register's pending fields, and the available documentation does not state the approved Q-03 provider/flow, Q-04 grants, detailed ARCH outcomes, or which decisions make up Group 2. This is a record-reconciliation gap, not grounds to silently downgrade the owner statement or guess its contents.

## 3. Remaining owner decisions

### Step 4 questions

- **Q-02:** Lock or revise exact Next.js 15 / React 19 versions; the owner confirmed framework families, not those exact versions.
- **Q-03:** Identity provider and authentication/session flow. Owner previously named Q-03 as approved, but no approved provider/flow outcome is documented and Step 4 still marks Needs User Decision; reconcile the record and exact outcome.
- **Q-04:** Exact role, tenant, project, resource and action permission matrix. Owner previously named Q-04 as approved, but no approved grants are documented and Step 4 still marks Needs User Decision; reconcile the record and exact outcome.
- **Q-06:** Branding/design-system approval.
- **Q-07:** MVP/P0 screen and capability cut, including Approval and Audit priority.
- **Q-08:** File types, limits, scanning, storage, failure and retry policy.
- **Q-09:** Mermaid-only versus structured workflow authoring and executable representation.
- **Q-10:** First-release MCP servers/tools, transports, scopes and allowlists.
- **Q-11:** Protected-action inventory, eligible approvers, comments, expiry, concurrency, checkpoint/resume behavior.
- **Q-12:** Audit, retention, deletion, archival, export and legal-hold policy.
- **Q-13:** Actual environments, hosting/runtime/cloud services, region, storage/secrets provider and project target support. Azure is a candidate/readiness direction; no service is selected.
- **Q-14:** Capacity, concurrency, latency/availability, streaming, reconnect/replay and performance targets.
- **Q-15:** Named decision owners, signatories, review dates and explicit approvals; status Open.

### Architecture decisions

ARCH-01 through ARCH-09 remain Proposed for review in the register: company/project boundary enforcement; Layer C trust boundary; environment provisioning/lifecycle; defaults/overrides; agent contracts and central orchestration; workflow retry/recovery; AI model strategy; development/testing/deployment authority; and data integrity. The owner previously stated that ARCH-01 and ARCH-02 were approved, but no detailed outcomes are recorded and their register status remains Proposed. Reconcile those entries against the owner's intended approval before relying on them. Q-03/Q-04 have the same owner-claim versus recorded-status conflict described above. The architecture decision register itself records no final decision among these entries.

Additionally, exact .NET, EF Core, PostgreSQL and Microsoft Agent Framework versions are not selected; provider-specific model access is not selected; no paid Azure OpenAI access is assumed. Microsoft Agent Framework is the confirmed planned framework direction, not an approved agent contract or runtime architecture.

## 4. Unresolved gaps in the 43-table database proposal

The database review calls the 43-table PostgreSQL DDL a proposal, not an approved schema. PostgreSQL itself is now owner-confirmed as the relational technology direction; the older database proposal question asking whether PostgreSQL was approved is superseded at that technology level. It remains accurate that the DDL, schema details, hosting, version, extension and migrations are not approved. The following are unresolved design gaps identified in `vgpt-database-design.md` §§5–9, `vgpt-database-design-review.md` and the architecture gap analysis; no new tables or changes are proposed here.

| Area | Unresolved gap to close before schema approval |
|---|---|
| Identity and membership integrity | `users` uses external issuer/subject references, but the identity provider and session flow are undecided. Several creator/requester/actor FKs prove user existence but not membership in the referenced tenant. Decide whether/how tenant membership is enforced for these references. Role assignments store labels/scopes; no approved permission matrix or role-scope invariant exists. The schema does not establish a workload-identity entity/lifecycle. |
| Tenant/project defense in depth | Composite tenant/project FKs cover most owned records but are data-integrity checks, not authorization. RLS is only a candidate: no policies, session context, owner/bypass behavior or RLS test evidence exists. Nullable project scope on audit records requires rules that prevent unscoped events from attaching to project runs/sessions. |
| Project environment and stack | `projects.technology_stack` is a free-form text array and `environment` is a free-form nullable value; JSON settings do not establish a validated stack/runtime/provider matrix, environment lifecycle, isolation resources, inheritance, or a versioned effective configuration. Project profile/environment used by a run is not explicitly pinned to that run. Decide structured/validated semantics and version provenance before finalizing. |
| Company defaults and overrides | `project_settings` is project-scoped and stores category JSON, while policy versions exist; the proposal does not define company defaults, locked fields, allowed overrides, precedence, propagation, effective-value provenance or change effects on running work. |
| Workload identity and credentials | Credential metadata stores references only, which is appropriate for avoiding raw secrets, but vault/provider, workload identity, environment scope, authorization, rotation, revocation and use-audit are undecided. No secrets should be inferred from JSON/text fields as safe. |
| Agent/workflow run lineage | `agent_runs`, `run_steps`, `run_events` and version tables provide partial history, but the run does not fully bind the workflow, agent versions and effective project profile used. Dependency/handoff graph, attempt/retry lineage, recovery, cancellation, idempotency scope/retention, event ordering/replay and concurrency semantics are unresolved. Agent skill/playbook assignments may not guarantee selected-version ownership consistency. |
| Approval binding | Approval requests can refer to a run/policy, but a specific protected action/target/version and exact resumable step are not firmly bound. Multiple decision rows are structurally possible; final decision, supersession, expiry, concurrent decisions, replay and permission revalidation rules are open. |
| Audit and retention | Append-only behavior, redaction, retention, deletion, export/legal hold, access and integrity are not guaranteed by DDL. Nullable project scope plus run/session links needs a consistency rule. Every policy/config/version change's audit requirements are unsettled. |
| Flexible JSON and states | Settings, policy, workflow and event JSONB shapes and validation are not contracts. Proposed check constraints/status values must be reconciled to approved backend contracts. No schema currently proves safe payload redaction. |
| Data lifecycle and transactions | Hard/soft delete, archive, cascade/restrict, retention, migration strategy, optimistic concurrency, transaction boundaries and consistency across compound mutations remain undecided. Uniqueness constraints do not provide complete idempotency guarantees. |
| Knowledge and storage | File bytes are external/opaque references; storage provider, upload limits, scanning, ingestion/index failure/retry, retention and deletion consistency are open. No vector/chunk/embedding model is proposed; vector retrieval/pgvector is not decided. |
| Reuse and lifecycle scope | Cross-project/company asset sharing and ownership/revocation are not established. The design has no explicit build/test/deployment/release/maintenance target lineage; whether those records are needed depends on the still-open product execution boundary. |
| Platform-specific validation | PostgreSQL version, hosting, extensions (including pgvector), backup/restore, availability, performance, capacity, partitioning and cost/retention operations are unselected. |

These gaps are requirements for completing design review, not approval to redesign the proposal. The DDL has not been executed and must not be treated as a migration or implemented schema.

## 5. Authentication, authorization, tenant isolation and project security prerequisites

The specification §7 security table and principles, §8 user journeys, Step 1 report, Step 3 security inventory, architecture review closure §3, and database review §§6–8 establish prerequisites; they do not identify a chosen IdP or implemented controls.

1. **Identity and sessions (Q-03):** choose and document the identity provider and secure session flow, claims/subject mapping, session expiry/renewal and authentication failure behavior. Keep user identity distinct from workload identity; define how workload identities are issued, scoped, rotated/revoked and audited. Do not assume Entra or a particular protocol/provider from a candidate list.
2. **Authorization (Q-04):** approve the role × action × scope matrix for tenant, project and individual resource access. Define membership and admin visibility. Enforce authorization server-side on each API, nested-resource read/write, dispatch, retrieval, repository and tool invocation; the selected UI context or role label alone is not authority.
3. **Tenant/project isolation (ARCH-01/02):** record the threat model and trust boundaries for data, storage, retrieval, compute, network and identities. Require company-to-tenant and project membership checks, same-tenant/project ownership validation, and denial of stale, missing or mismatched context. Decide the actual Layer C isolation unit, egress, filesystem/workspace boundaries, resource limits, lifecycle and cleanup before executing untrusted project work.
4. **Separate execution identities:** define least-privilege workload identity per approved execution scope; do not reuse user tokens or let agents supply authoritative tenant/project scope. Constrain credentials and retrieval to the authorized project/environment and revalidate before sensitive operations.
5. **Credentials and MCP (Q-10/Q-13):** approve secret storage/reference provider, write-only UX/API behavior, per-project/environment scope, least privilege, rotation/revocation, safe diagnostics, MCP server/tool allowlists, agent bindings and unauthorized-tool denial. Never persist raw secrets in the proposed database or expose them in browser/log/event data.
6. **Policy and human approval (Q-11):** enumerate protected actions; identify authorized, independent approvers; bind each decision to the precise action, target, project and run/step/version; define expiry, comments, concurrency, durable pause/resume and reauthorization on resume. Agent/model output cannot authorize or approve itself.
7. **Audit and privacy (Q-12):** approve append-only/integrity guarantees, event scope, redaction, retention, deletion/export and access. Correlate user, workload, tenant, project, run and tool actions without logging secret values or unsafe payloads.
8. **Evidence before exit:** security sign-off and test plans must cover cross-tenant, cross-project and cross-resource denial; role-scope checks; revoked access; workload credential isolation; unauthorized MCP invocation; RAG/repository isolation; approval denial/expiry/replay; and redaction. These are required evidence items, not tests performed in this task.

## 6. MVP scope prerequisites

- Approve Q-07's explicit first-release screen and capability cut, using the documented 18 detailed screen definitions and named navigation areas as the review baseline. Clearly decide the P0/P1 areas, especially Approvals/Audit, administration/global activity, and conditional project/runtime actions. The 43 tables do not define the MVP.
- Separate platform control-plane hosting from customer-project execution targets. Decide whether the MVP only coordinates/records project work or also executes build/test/deploy operations; clarify that plan Phase 5 release describes release of vGPT itself, not authority to deploy customer projects (ARCH-08; Q-07/Q-13).
- Approve the initial project stack/runtime support matrix and environment provisioning boundary. Azure remains a candidate; AWS/Kubernetes are not approved. A list of possible cloud services is not an approved deployment target.
- Resolve dependencies that directly change included capabilities: identity/roles (Q-03/Q-04), workflow authoring (Q-09), MCP inventory (Q-10), protected actions (Q-11), upload/knowledge limits (Q-08), retention/audit (Q-12), model/provider access (ARCH-07), and capacity/streaming (Q-14).
- Confirm model strategy separately from cloud hosting. Do not assume paid Azure OpenAI access; identify any demo mode/provider only after terms, access, region, quota, data handling and cost are verified.
- Re-estimate and approve staffing, dependencies, acceptance evidence and sprint/phase plan against the selected MVP. The 15-day target in Step 4 is conditional and is not a whole-platform commitment.

## 7. Minimum Phase 0 exit-gate checklist

The checklist below consolidates the Execution Plan §3, Step 4 §14, the source specification §§13–14, and the discovery gaps. It reflects required evidence; no box is marked complete by this review.

- [ ] **Inventory accepted:** owner reviews repository/architecture assessment and API/capability inventory; no unverified route is represented as implemented; every in-scope screen is Existing/Partial/Missing/Proposed with evidence.
- [ ] **Requirements and references accepted:** Step 1 screen/screenshot mapping and ambiguities reviewed; differences between the 18 detailed screens and additional navigation areas are explicit; scope follows the specification.
- [ ] **Technology baseline recorded accurately:** owner-confirmed stack remains intact; exact versions/open package choices and actual hosting remain explicitly open; no proposed technology has been promoted to approval without evidence.
- [ ] **Open questions governed:** Q-01–Q-15 and ARCH-01–ARCH-09 reviewed; each blocker is explicitly decided or has an accountable owner/date and is excluded from dependent implementation. Correct Step 4 and architecture-register statuses are preserved.
- [ ] **MVP and delivery boundary approved:** P0 scope, included roles/capabilities, project execution boundary, platform versus customer deployment authority, acceptance criteria, dependencies, estimate and sprint plan are explicit.
- [ ] **Authentication and security model approved:** Q-03/Q-04, company/project/resource access, separate user/workload identity, secrets, Layer C isolation, MCP, approval and audit controls have a documented design and Security/Architecture approval.
- [ ] **Data design sufficient for the approved first slice:** owner reviews the 43-table proposal's remaining gaps; the necessary logical data model, tenancy/authorization consistency, key transaction/lifecycle rules and retention expectations for that slice are explicitly approved. No need to approve unused future scope by implication.
- [ ] **API contracts approved for the first slice:** endpoints, DTOs, errors/statuses, authorization, pagination where applicable, idempotency/concurrency and streaming/upload behavior where in scope have owners and explicit sign-off; implementation routes remain proposed until this evidence exists.
- [ ] **Operational/model dependencies confirmed:** chosen test/development target, model access, environments, secret/storage needs, capacity/cost limits and release ownership are verified for the approved slice. Azure subscription/services are not presumed available.
- [ ] **Approval and sign-off record completed:** all applicable source-spec approval areas (Business scope, UX/UI, Frontend architecture, Backend/API, Security, Agent runtime, Data/knowledge, QA, DevOps and Estimation) have named reviewers, date and Approved/Conditional/Rejected outcome; Conditional items have owners and target dates. Product Owner, Solution Architect, UX/UI Lead, Frontend Lead, Backend/Agent Runtime Lead, Security Lead, QA Lead and Delivery/Project Manager sign-offs required by Step 4 are recorded.
- [ ] **Explicit gate decision:** Product Owner records Phase 0 exit approval and authorized next phase. The execution plan's exit criterion is gap assessment plus approved contracts; a technology confirmation or created report alone does not pass it.

## 8. Recommended next implementation step

Do not create backend projects until the owner reviews this package and records Phase 0 exit approval. After that approval, the smallest next implementation step consistent with the technology direction is a separately authorized ASP.NET Core foundation slice for the approved scope. The backend foundation assessment suggests solution/API/test structure and a basic health endpoint before business APIs. Its exact project boundaries, API contract and test acceptance should be approved as part of the Phase 0 gate. Keep Entity Framework Core/schema work behind approved data decisions, and defer Microsoft Agent Framework and Layer C implementation to their planned phases after their contracts and security boundaries are approved.

## 9. Validation and stop point

- Approval evidence is separated from recommendations and conditional statements.
- Q-01/Q-05 approvals are stated narrowly; owner-confirmed technology directions are not presented as architecture approvals.
- The Q-03–Q-15 and ARCH-01–ARCH-09 per-entry statuses are compared to the reconciliation summary, and the discrepancy is recorded.
- The 43-table proposal is assessed from its design, review and DDL text only. No schema was changed and no SQL was executed.
- No backend project, application code, database, package, cloud resource or Git repository was created/changed as part of this review.
- Phase 0 exit remains **not approved** pending owner review and recorded gate decision.

Stop here and await project-owner review.
