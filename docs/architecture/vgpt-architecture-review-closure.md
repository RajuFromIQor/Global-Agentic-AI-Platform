# vGPT architecture review closure

## 1. Review outcome

**Status — Historical review snapshot; open items remain.** When this review was prepared, no decision approval was recorded. The owner's later Q-03 instruction approves Microsoft Entra ID, OIDC Authorization Code Flow with PKCE, secure HTTP-only web-session cookies, ASP.NET Core API access-token validation/authorization, provider-neutral OIDC integration, and separate user/project workload identities. See the current Architecture Decision Register and `outputs/q-03-identity-decision-closure.md`. Entra licensing/capability verification remains a deployment prerequisite; this later approval does not close Q-04 or approve other decisions. The remaining review areas include trust boundaries, environment lifecycle, execution contracts, initial deployment support and project-delivery scope.

**Subsequent linked approval:** On 2026-12-19 the owner approved Microsoft Entra External ID for Production registration/authentication under AUTH-01, linked to and distinct from Q-03. Production password, verification and recovery workflows are delegated to External ID; local environment-variable credentials remain Development-only. No External ID tenant/app settings, user-flow capability, claim configuration, subscription/licensing, price or deployment readiness is verified. The approved 12-table MVP schema remains unchanged.

The recommendations below are proposed closure positions. Acceptance criteria describe evidence to obtain in a later authorized validation step. None has been executed or passed in this review.

## 2. Materials reviewed

| Source | Relevant material |
|---|---|
| docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md | §§3–16, logical components, Layer C, precedence, orchestration, lifecycle, data, security and cloud mapping |
| docs/architecture/vgpt-product-wide-architecture-gap-analysis.md | Product-wide coverage, Layer C gaps and open decisions |
| vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx | §§1–3, 6–8, 12–13, scope, wizard, runtime, policies, security, journeys and sign-off |
| vGPT_Agentic_AI_Development_Execution_Plan_Final.docx | §§2–8, 9, 11, technology baseline, onboarding, agent operations, governance and platform release |
| docs/database/ | Database design, ER diagrams, screen mapping, review and unexecuted 43-table DDL proposal |
| docs/frontend-design/ | Design system, screen specifications, navigation, component inventory and review |
| docs/discovery/ | Step 2 foundation, Step 3 API inventory and Step 4 decision register |

Paths are relative to vGPT/. The source DOCX files were reviewed using the supplied documents’ workspace text extracts. The parent workspace also holds the Step 1 and repository assessment reports. The current vGPT scaffold does not establish running capabilities. API routes, runtime behavior and data controls remain unverified.

## 3. Project execution isolation and security boundaries

**Existing proposal** — One company is one tenant with multiple projects. The shared control plane authenticates, authorizes and dispatches work to scoped Layer C workers. The baseline §§3–4, 10 and specification §7 require server-side checks, isolated workspaces, least privilege and scoped retrieval.

**Remaining gap** — The isolation unit, network egress rules, workload identity, workspace reuse and cleanup are not defined. Composite foreign keys do not authorize requests. The DDL contains user references without membership enforcement, role-scope gaps and nullable audit scope that needs review.

**Recommended decision** — Require a separately scoped workspace and short-lived workload authorization for each project run. Permit shared underlying infrastructure only where the threat model and isolation tests demonstrate separation. Validate tenant, project, resource and action at dispatch and at each resource access. Deny missing or mismatched context. Define network destinations, filesystem access, resource limits and cleanup before executing untrusted work.

**Database impact** — Preserve tenant/project keys and parent consistency. Review actor membership, role scope and unscoped audit references. Determine whether database-level access controls are needed in addition to application checks. No schema revision is approved.

**UI impact** — Keep company and project visible, clear stale data on context switch, and show denied or unavailable state without disclosing another project. No direct browser access to runtimes, databases or MCP servers.

**Security implications** — Treat agent inputs, code and retrieved content as untrusted. Prevent cross-project filesystem, secret, network and retrieval access. Operator access must be explicitly authorized and audited.

**Acceptance criteria**
- A user and workload in one tenant cannot list, read, mutate or invoke resources of another tenant or an unauthorized project in the same tenant.
- Concurrent runs cannot read each other’s workspaces, credentials, artifacts or retrieval results.
- Revoked access blocks new resource use during a run. Workspace cleanup and failed cleanup have verifiable outcomes.

**Approval required** — Architecture and Security review of the threat model, isolation unit, shared infrastructure limits and negative tests. Product review of membership visibility. Owners and sign-off remain unassigned.

## 4. Project environment provisioning and lifecycle

**Existing proposal** — Specification §§3.3–3.4 and 8.1 separate project creation, profile validation, authorized confirmation and provisioning where applicable. The baseline §5 proposes project profiles, tenant defaults, overrides and versioned effective settings.

**Remaining gap** — The documents do not define which resources are provisioned, who owns them, the difference between worker workspace and deployment target, readiness, failure recovery, updates or retirement. Company default propagation and override locks are unresolved.

**Recommended decision** — Separate project metadata creation from environment activation. Confirm the effective profile before any external provisioning. Define lifecycle states and transitions for validation, provisioning where required, ready, failed and retirement. Make provisioning idempotent, expose partial failures and reconcile before retrying. Pin an effective configuration version to each run. Platform constraints and tenant policy take precedence over tenant defaults and permitted project/environment overrides. Defaults never grant access.

**Database impact** — Assess logical records for environment identity, desired/observed state, ownership, profile versions, effective-value provenance and operation history. The current projects.environment and project_settings.config fields do not establish these contracts. Decide propagation and historical retention before changing any schema.

**UI impact** — Evaluate status and recovery in the existing wizard and Project Overview. Show inherited and overridden settings, validation errors and confirmation. Show readiness only after backend confirmation. Draft/resume support remains conditional.

**Security implications** — Confirmation must authorize the specific project and target. Separate credentials by environment, constrain provisioning identities and require approval for sensitive changes. Retirement must not delete customer resources without an approved policy.

**Acceptance criteria**
- Creating a project does not implicitly provision or authorize a target.
- Repeated confirmation or recovery does not create duplicate environments.
- Failed provisioning shows a safe status and recoverable path. An unauthorized override is rejected.
- An active run retains its configuration reference after a profile change, while revoked permissions still block sensitive actions.

**Approval required** — Product, Architecture and Security review of ownership, state transitions, provisioning authority, default propagation and retirement. Step 4 Q-07, Q-11, Q-12 and Q-13 remain open.

## 5. Agent contracts and central orchestration

**Existing proposal** — Specification §§3.6–3.9, 3.16–3.17 and 8.2 describe intent, role selection, isolated runtime dispatch, handoffs, workflow definitions, run history and durable approvals. Baseline §§6–7 proposes versioned definitions and a central coordinator.

**Remaining gap** — Agent input/output contracts, workflow execution semantics, dependency scheduling, attempt lineage, idempotency and approval-to-action binding are not finalized. Mermaid may describe a graph without defining executable semantics. A step sequence alone does not establish dependencies.

**Recommended decision** — Define versioned agent contracts with work types, validated inputs/outputs, permitted tools, timeouts and resource limits. Use one authoritative orchestrator for scheduling, policy checks and durable run state. Validate workflows before publication. Pin workflow, agent and profile versions for each run. Record dependencies, handoffs, attempts and outcomes. Bound retries and reconcile side effects before replay. Pause protected actions at a target-bound checkpoint and revalidate permission and approval on resume.

**Database impact** — Assess explicit run-to-version bindings, dependency and attempt lineage, action-bound approval evidence and event ordering. Validate selected skill/playbook versions against their parent definitions. Existing run_steps, run_events and approval_requests provide partial coverage.

**UI impact** — Show backend-confirmed run, step, attempt and approval status in Sessions, Runs, Workflows and Approvals. Retry/cancel controls appear only when supported and authorized. SSE reconnection must not duplicate work or events.

**Security implications** — Agents cannot grant their own permissions or approve their own protected actions. Validate tool arguments and scope at invocation. Treat model output and workflow content as untrusted.

**Acceptance criteria**
- A multi-step workflow runs only ready authorized steps and records handoffs with version provenance.
- A failed step can be retried without duplicating a completed side effect.
- Rejected, expired, superseded or unauthorized approvals cannot resume protected work.
- Restart and event reconnection preserve durable state without duplicate dispatch.

**Approval required** — Architecture and Backend/Runtime review of contracts and failure semantics. Product and Security review of protected actions and approvers. Q-09, Q-11 and Q-14 remain open. The project owner has since confirmed Microsoft Agent Framework for the planned agent implementation phase; this does not settle contracts, runtime, orchestration semantics or approval status.

## 6. Initial cloud provider and runtime support

**Existing proposal** — The baseline §11 lists Azure candidates for platform hosting and allows different approved customer targets. Step 4 records Azure as a proposed direction. The source plan §8.4 leaves cloud and deployment targets to discovery. Kubernetes is a runtime option and may run on different infrastructure.

**Remaining gap** — No provider, region, service, runtime, model endpoint or initial support matrix is approved. Platform hosting and customer project targets have different trust, network and operational requirements.

**Recommended decision** — Evaluate Azure as the first hosted platform candidate, conditional on subscription access, region, security, quotas, cost and owner approval. Define a minimal initial project-target matrix separately. Keep provider and runtime references explicit in profiles. Treat AWS and Kubernetes support as unconfirmed until a target-specific integration, isolation and operational review is approved. Do not assume that all examples are supported combinations.

**Database impact** — Represent provider, runtime, target and environment as distinct logical attributes or references. Store opaque secret references and target ownership. Avoid hard-coding cloud credentials or inferring support from a free-text stack field.

**UI impact** — Offer only validated, authorized choices in the wizard and settings. Distinguish platform hosting from project deployment targets. Show unsupported or unconfigured combinations clearly.

**Security implications** — Verify workload identities, private connectivity, data residency and provider-specific access before target use. Separate development, test and production permissions. No public exposure of local model endpoints.

**Acceptance criteria**
- The approved initial matrix specifies supported provider/runtime combinations and excluded cases.
- Two projects can retain distinct profiles without sharing target credentials or permissions.
- Target access and failure checks demonstrate least privilege and safe denial before any deployment is authorized.

**Approval required** — Architecture, Security, Operations and Product review the initial support matrix, cloud ownership, cost envelope and deployment target. Q-10, Q-13 and Q-14 remain open. Q-03's identity direction is approved, with Entra capability/licensing verification still required before deployment. No subscription or cloud resource was verified or provisioned.

## 7. Development, testing and deployment boundaries

**Existing proposal** — Specification §§1.3–1.4, 3.16–3.17 and 8.2 cover Read, Suggest and policy-controlled Apply, proposed changes and protected actions. Baseline §8 maps requirements through maintenance. Plan §8.4 describes vGPT’s own production release.

**Remaining gap** — The original scope does not establish that vGPT owns customer CI/CD or production deployment. The baseline lifecycle model leaves tracking versus execution, test isolation, release evidence and maintenance ownership open.

**Recommended decision** — For initial review, limit vGPT to coordinating approved work and recording evidence. Permit repository writes and sandbox checks only within explicit project policy. Treat external build/test/deployment execution as a separately authorized integration boundary. Require target-bound approval for protected operations, especially production. The customer release process retains production authority unless a later scope decision explicitly assigns it to vGPT.

**Database impact** — Link runs and artifacts to source revisions, test evidence and action/target approvals where required. Decide whether release and maintenance records are needed after scope approval. Existing run_artifacts and repository_sync_jobs do not prove a release lifecycle.

**UI impact** — Use existing Sessions, Runs, Approvals and Audit views for evidence and status where supported. Distinguish a proposed change, a completed check and a deployment result. Do not display a deployment as complete without confirmed external evidence.

**Security implications** — Sandbox untrusted build/test work, restrict network and credentials, and prevent test identities from using production privileges. Validate and authorize the exact change and target before any protected operation.

**Acceptance criteria**
- A requirement can be traced to a proposed change and test evidence with version references.
- Read and Suggest cannot produce unauthorized writes. Apply still obeys policy and approval.
- Production deployment cannot be triggered by an agent without the approved external boundary and required human decision.
- Failed or uncertain external actions are recorded and reconciled before retry.

**Approval required** — Product and Delivery decide initial lifecycle scope. Architecture, Security and QA review external integration boundaries, test evidence and release authority. Q-07, Q-10, Q-11, Q-12 and Q-13 remain open.

## 8. Contradictions and scope differences

| Sources | Finding | Resolution needed |
|---|---|---|
| Specification document control and §13 vs execution plan document control and §14 | The specification says draft/pending sign-off while the plan calls the baseline final/approved. Step 4 does not record complete sign-off. | Obtain named signatories and explicit scope approval. Do not infer approval from the plan title. |
| Specification §3.3 vs §8.1 and plan §4.3 | Draft save/resume is conditional in the wizard, while the journey describes a draft project and explicit confirmation. A draft record and resumable wizard may differ. | Clarify draft persistence, confirmation and provisioning separately. |
| Specification §3.9 vs plan §6 and baseline §7 | Mermaid or structured definitions are described, while execution requires precise scheduling semantics. This is an unresolved contract, with no demonstrated contradiction in format. | Decide the initial authoring format and executable representation under Q-09. |
| Specification §§1.4, 8.2 vs baseline §8 and gap analysis lifecycle section | Bug-fix work and gated Apply are source-supported. The proposed complete customer SDLC extends that scope. Plan §8.4 releases vGPT itself. | Approve customer lifecycle scope separately. Preserve the prohibition on unauthorized production changes. |
| Specification §7 vs baseline §§4–5 and gap analysis Layer C | Isolation is required, but the stronger profile, inheritance and provisioning detail is proposed and not defined in the original screens. | Review Layer C controls and UI impact without treating them as approved implementation. |
| Gap analysis company-boundary question vs subsequent Layer C request and baseline §4 | The earlier report asks whether tenant and organization differ. The later requirement explicitly makes company equal tenant. A separate organization hierarchy is not established. | Use company = tenant for this review. Any additional hierarchy requires separate approval. |
| Specification §5 and plan §2 vs baseline §§11–12 and gap analysis cloud discussion | Platform technology is documented, but Azure services, AWS project targets and Kubernetes support are candidates or examples. | Separate baseline technology from target support and obtain Q-13 approval. |
| Specification §6 and plan §11 vs database/frontend proposals | Routes and UI mappings are illustrative. The 43-table design is unapproved and cannot establish API or runtime behavior. | Review contracts and schema only in separately authorized work. |
| Baseline §5 and gap analysis Layer C vs database proposal | Stack arrays and settings can hold values, but do not establish validated inheritance, profile versions or environment lifecycle. | Approve logical requirements before any database redesign. |

The differences above include status conflicts, scope extensions and unresolved detail. They do not establish that the source documents require the proposed additions.

## 9. Closure checklist

| Decision | Evidence required for review | Proposed reviewers |
|---|---|---|
| Tenant and runtime isolation | Threat model, trust boundaries, negative access and cleanup scenarios | Architecture, Security |
| Environment lifecycle | State transitions, failure/retry rules, ownership and effective configuration precedence | Product, Architecture, Operations |
| Agent execution | Versioned contracts, dependency/attempt semantics and approval resume scenarios | Architecture, Backend/Runtime, Security |
| Initial provider and runtime | Supported matrix, access model, region, quotas, costs and exclusions | Architecture, Operations, Security, Product |
| Delivery scope | Tracking versus execution boundary, protected actions and test/release evidence | Product, Delivery, QA, Security |
| Data and UI impact | Logical data gaps, proposed UI changes and constraints reviewed after scope decisions | Architecture, Database, UX/Frontend |
| Governance | Identity/role matrix, approval policy, audit retention and named signatories | Security, Product, Operations |

All reviewer roles are suggested. No owner, date or implementation status is inferred. This is a historical review snapshot; Q-03 has since been approved as documented above. Q-04 and Q-07 through Q-15 retain their unresolved details/statuses as recorded in the current register. Q-01/Q-05 cover narrow greenfield facts and do not approve future contracts.

## 10. Validation and stop point

The five requested areas have an existing proposal, gap, recommended decision, database and UI impacts, security implications, acceptance criteria and approval needs. Contradictions and scope differences are recorded in §8.

This is a document review only. No runtime tests, SQL execution, schema changes or cloud verification were performed. Only this review-closure document was created. Existing documents, application code and dependencies were left unchanged. Awaiting review.
