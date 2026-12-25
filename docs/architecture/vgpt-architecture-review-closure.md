# vGPT architecture review closure

## 1. Review outcome

**Status — Historical review snapshot; open items remain.** When this review was prepared, no decision approval was recorded. The owner's later Q-03 instruction approves Microsoft Entra ID, OIDC Authorization Code Flow with PKCE, secure HTTP-only web-session cookies, ASP.NET Core API access-token validation/authorization, provider-neutral OIDC integration, and separate user/project workload identities. See the current Architecture Decision Register and `outputs/q-03-identity-decision-closure.md`. Entra licensing/capability verification remains a deployment prerequisite; this later approval does not close Q-04 or approve other decisions. The remaining review areas include trust boundaries, environment lifecycle, execution contracts, initial deployment support and project-delivery scope.

**Subsequent linked approval:** On 2026-12-19 the owner approved Microsoft Entra External ID for Production registration/authentication under AUTH-01, linked to and distinct from Q-03. Production password, verification and recovery workflows are delegated to External ID; local environment-variable credentials remain Development-only. No External ID tenant/app settings, user-flow capability, claim configuration, subscription/licensing, price or deployment readiness is verified. The approved 12-table MVP schema remains unchanged.

**Subsequent architecture approvals:** On 2026-12-21 the owner approved ARCH-02 Option B, ARCH-03 Option B, ARCH-04 Option C, ARCH-05 Option B, ARCH-06 Option B, ARCH-08 Option B and the Q-13 configurable provider/runtime support principle. Their exact outcomes and safeguards are recorded in the Architecture Decision Register and reconciled below. This approval does not close remaining implementation, evidence, provider-matrix or linked-decision gaps.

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

**Owner-approved outcome (ARCH-02 Option B, 2026-12-21)** — Use a per-run isolated workspace on shared worker infrastructure. Enforce project/run isolation, short-lived workload identity, filesystem/network/resource/artifact restrictions, access rechecks, and quarantine after cleanup failure.

**Remaining gap** — Concrete worker identity implementation, network allowlists, resource limits, workspace/artifact policy, threat-model evidence and cleanup validation remain undefined. Composite foreign keys do not authorize requests. The DDL and current implementation do not demonstrate runtime isolation enforcement.

**Decision recorded** — The owner selected the shared-infrastructure/per-run-workspace option. Continue defining tenant, project, resource and action checks at dispatch/access boundaries and validate isolation policies before executing untrusted work; these are implementation and acceptance conditions, not a second choice of isolation model.

**Database impact** — Preserve tenant/project keys and parent consistency. Review actor membership, role scope and unscoped audit references. Determine whether database-level access controls are needed in addition to application checks. No schema revision is approved.

**UI impact** — Keep company and project visible, clear stale data on context switch, and show denied or unavailable state without disclosing another project. No direct browser access to runtimes, databases or MCP servers.

**Security implications** — Treat agent inputs, code and retrieved content as untrusted. Prevent cross-project filesystem, secret, network and retrieval access. Operator access must be explicitly authorized and audited.

**Acceptance criteria**
- A user and workload in one tenant cannot list, read, mutate or invoke resources of another tenant or an unauthorized project in the same tenant.
- Concurrent runs cannot read each other’s workspaces, credentials, artifacts or retrieval results.
- Revoked access blocks new resource use during a run. Workspace cleanup and failed cleanup have verifiable outcomes.

**Remaining approval/evidence** — Architecture and Security must review concrete threat controls and negative tests; Product must review membership visibility. Named reviewers and sign-off remain unassigned. Do not reopen the approved per-run/shared-worker choice absent new evidence or owner direction.

## 4. Project environment provisioning and lifecycle

**Existing proposal** — Specification §§3.3–3.4 and 8.1 separate project creation, profile validation, authorized confirmation and provisioning where applicable. The baseline §5 proposes project profiles, tenant defaults, overrides and versioned effective settings.

**Owner-approved outcome (ARCH-03 Option B, “Split Environment Lifecycle Authority,” 2026-12-21)** — Customer owns customer infrastructure; vGPT owns project profile state and isolated run workspaces. vGPT provisions only explicitly authorized resources. Activation needs project-owner/authorized-admin approval. Suspension stops new runs and active runs enter controlled cancellation or safe checkpointing. Resumption requires authorization and health checks. vGPT retires only its own workspaces; customer resources/data need explicit target-specific deletion authorization. Failed cleanup quarantines a workspace. Audit records actor, tenant, project, target, action, approval and outcome. Uncertain external side effects are not silently terminated or blindly retried. Provisioning/cleanup retries are idempotent or reconciled. Customer credentials are scoped, temporary where possible and not unnecessarily exposed to agents.

**Remaining gap** — Exact lifecycle states/transitions, authorized target contracts, checkpoint/cancellation behavior, health-check definition, reconciliation mechanics and test evidence remain to be defined. Company-default propagation and override locks are governed by ARCH-04 and remain partial details.

**Decision recorded** — The owner approved the split authority and safeguards above. Remaining implementation design should define explicit lifecycle states, safe reconciliation and verification while preserving the approved ownership boundary.

**Database impact** — Assess logical records for environment identity, desired/observed state, ownership, profile versions, effective-value provenance and operation history. The current projects.environment and project_settings.config fields do not establish these contracts. Decide propagation and historical retention before changing any schema.

**UI impact** — Evaluate status and recovery in the existing wizard and Project Overview. Show inherited and overridden settings, validation errors and confirmation. Show readiness only after backend confirmation. Draft/resume support remains conditional.

**Security implications** — Confirmation must authorize the specific project and target. Separate credentials by environment, constrain provisioning identities and require approval for sensitive changes. Retirement must not delete customer resources without an approved policy.

**Acceptance criteria**
- Creating a project does not implicitly provision or authorize a target.
- Repeated confirmation or recovery does not create duplicate environments.
- Failed provisioning shows a safe status and recoverable path. An unauthorized override is rejected.
- An active run retains its configuration reference after a profile change, while revoked permissions still block sensitive actions.

**Remaining approval/evidence** — Review state transitions and target-specific provisioning/deletion authorization. Q-07 scope, Q-11 protected-action details, Q-12 implementation/legal review and Q-13 initial support matrix remain open. Do not reopen the approved authority split absent new evidence or owner direction.

## 5. Agent contracts and central orchestration

**Existing proposal** — Specification §§3.6–3.9, 3.16–3.17 and 8.2 describe intent, role selection, isolated runtime dispatch, handoffs, workflow definitions, run history and durable approvals. Baseline §§6–7 proposes versioned definitions and a central coordinator.

**Owner-approved outcomes (ARCH-05 and ARCH-06 Option B, 2026-12-21)** — Use versioned agent contracts and durable central orchestration. The orchestrator owns agent selection, authorization checkpoints, dependency scheduling and persisted run outcomes. Use dependency-aware workflow scheduling, bounded retries, idempotency and reconciliation; never blindly retry uncertain external side effects. Protected actions require human approval and fresh authorization when resumed.

**Remaining gap** — Contract schemas, version compatibility, handoff payload, numerical retry bounds, attempt/checkpoint lineage, cancellation and reconciliation mechanics remain open. Mermaid may describe a graph without defining executable semantics. A step sequence alone does not establish dependencies.

**Decision recorded** — The approved architecture requires versioned contracts and a durable central orchestrator with the authority stated above. Define remaining contract fields and recovery mechanics consistently with ARCH-05/06 without selecting unapproved implementations.

**Database impact** — Assess explicit run-to-version bindings, dependency and attempt lineage, action-bound approval evidence and event ordering. Validate selected skill/playbook versions against their parent definitions. Existing run_steps, run_events and approval_requests provide partial coverage.

**UI impact** — Show backend-confirmed run, step, attempt and approval status in Sessions, Runs, Workflows and Approvals. Retry/cancel controls appear only when supported and authorized. SSE reconnection must not duplicate work or events.

**Security implications** — Agents cannot grant their own permissions or approve their own protected actions. Validate tool arguments and scope at invocation. Treat model output and workflow content as untrusted.

**Acceptance criteria**
- A multi-step workflow runs only ready authorized steps and records handoffs with version provenance.
- A failed step can be retried without duplicating a completed side effect.
- Rejected, expired, superseded or unauthorized approvals cannot resume protected work.
- Restart and event reconnection preserve durable state without duplicate dispatch.

**Remaining approval/evidence** — Architecture and Backend/Runtime review exact contracts and failure semantics. Product and Security review protected-action inventory and approver rules. Q-09 authoring format and Q-11 protected-action details remain open; Q-14 operational targets remain open. Microsoft Agent Framework remains confirmed for the planned agent implementation phase. Do not reopen the approved orchestration/recovery direction absent new evidence or owner direction.

## 6. Initial cloud provider and runtime support

**Existing proposal** — The baseline §11 lists Azure candidates for platform hosting and allows different approved customer targets. Step 4 records Azure as a proposed direction. The source plan §8.4 leaves cloud and deployment targets to discovery. Kubernetes is a runtime option and may run on different infrastructure.

**Owner-approved Q-13 principle (2026-12-21)** — Provider/runtime support is configurable; do not prematurely commit to multiple runtime providers. Azure remains a candidate. AWS and Kubernetes remain unapproved pending review.

**Remaining gap** — No initial provider/runtime support matrix, platform host, region, service or customer target is approved. Platform hosting and customer project targets have different trust, network and operational requirements.

**Decision recorded** — Configurable provider/runtime support is approved as a principle only. Preserve Azure as a candidate and AWS/Kubernetes as unapproved. Evaluate any initial matrix separately with target-specific access, isolation, operations and cost evidence.

**Database impact** — Represent provider, runtime, target and environment as distinct logical attributes or references. Store opaque secret references and target ownership. Avoid hard-coding cloud credentials or inferring support from a free-text stack field.

**UI impact** — Offer only validated, authorized choices in the wizard and settings. Distinguish platform hosting from project deployment targets. Show unsupported or unconfigured combinations clearly.

**Security implications** — Verify workload identities, private connectivity, data residency and provider-specific access before target use. Separate development, test and production permissions. No public exposure of local model endpoints.

**Acceptance criteria**
- The approved initial matrix specifies supported provider/runtime combinations and excluded cases.
- Two projects can retain distinct profiles without sharing target credentials or permissions.
- Target access and failure checks demonstrate least privilege and safe denial before any deployment is authorized.

**Remaining approval/evidence** — Architecture, Security, Operations and Product must review the initial matrix, cloud ownership, cost envelope and targets. Q-10 and Q-14 remain open; Q-13's support matrix remains open although its configurable principle is approved. Q-03's identity direction is approved; Entra capability/licensing verification remains a deployment prerequisite. No subscription or cloud resource was verified or provisioned.

## 7. Development, testing and deployment boundaries

**Existing proposal** — Specification §§1.3–1.4, 3.16–3.17 and 8.2 cover Read, Suggest and policy-controlled Apply, proposed changes and protected actions. Baseline §8 maps requirements through maintenance. Plan §8.4 describes vGPT’s own production release.

**Owner-approved outcome (ARCH-08 Option B, 2026-12-21)** — Permit scoped repository and development/test sandbox execution. Customer-controlled production release remains the default. Production actions require explicit integration authority and target-bound human approval.

**Remaining gap** — Exact repository permissions, supported integrations, production target contracts, test isolation implementation, release evidence and maintenance ownership remain open.

**Decision recorded** — The owner approved the scoped repository/development-test and customer-controlled production boundary above. Any external production action remains subject to separate integration authority and target-bound approval.

**Database impact** — Link runs and artifacts to source revisions, test evidence and action/target approvals where required. Decide whether release and maintenance records are needed after scope approval. Existing run_artifacts and repository_sync_jobs do not prove a release lifecycle.

**UI impact** — Use existing Sessions, Runs, Approvals and Audit views for evidence and status where supported. Distinguish a proposed change, a completed check and a deployment result. Do not display a deployment as complete without confirmed external evidence.

**Security implications** — Sandbox untrusted build/test work, restrict network and credentials, and prevent test identities from using production privileges. Validate and authorize the exact change and target before any protected operation.

**Acceptance criteria**
- A requirement can be traced to a proposed change and test evidence with version references.
- Read and Suggest cannot produce unauthorized writes. Apply still obeys policy and approval.
- Production deployment cannot be triggered by an agent without the approved external boundary and required human decision.
- Failed or uncertain external actions are recorded and reconciled before retry.

**Remaining approval/evidence** — Product and Delivery must resolve Q-07 lifecycle scope. Architecture, Security and QA review exact external integration boundaries, test evidence and release authority. Q-10 and Q-11 details remain open; Q-12 implementation/legal requirements and Q-13 initial matrix remain open. The approved production authority default is not reopened here.

## 8. Contradictions and scope differences

| Sources | Finding | Resolution needed |
|---|---|---|
| Specification document control and §13 vs execution plan document control and §14 | The specification says draft/pending sign-off while the plan calls the baseline final/approved. Step 4 does not record complete sign-off. | Obtain named signatories and explicit scope approval. Do not infer approval from the plan title. |
| Specification §3.3 vs §8.1 and plan §4.3 | Draft save/resume is conditional in the wizard, while the journey describes a draft project and explicit confirmation. A draft record and resumable wizard may differ. | Clarify draft persistence, confirmation and provisioning separately. |
| Specification §3.9 vs plan §6 and baseline §7 | Mermaid or structured definitions are described, while execution requires precise scheduling semantics. This is an unresolved contract, with no demonstrated contradiction in format. | Decide the initial authoring format and executable representation under Q-09. |
| Specification §§1.4, 8.2 vs baseline §8 and gap analysis lifecycle section | Bug-fix work and gated Apply are source-supported. The proposed complete customer SDLC extends that scope. Plan §8.4 releases vGPT itself. | Approve customer lifecycle scope separately. Preserve the prohibition on unauthorized production changes. |
| Specification §7 vs baseline §§4–5 and gap analysis Layer C | Project-specific isolation is required; the owner later approved ARCH-02 per-run isolation and ARCH-03 split lifecycle authority. Screen-level controls and implementation details remain less specific. | Preserve the approved boundaries; review only control-level UI and implementation details against the source screens. |
| Gap analysis company-boundary question vs subsequent Layer C request and baseline §4 | The earlier report asks whether tenant and organization differ. The later requirement explicitly makes company equal tenant. A separate organization hierarchy is not established. | Use company = tenant for this review. Any additional hierarchy requires separate approval. |
| Specification §5 and plan §2 vs baseline §§11–12 and gap analysis cloud discussion | Q-13 now approves configurable provider/runtime support without premature multi-provider commitment. Azure remains a candidate; AWS and Kubernetes remain unapproved. | Approve and validate the initial provider/runtime matrix separately; do not treat examples as supported combinations. |
| Specification §6 and plan §11 vs database/frontend proposals | Routes and UI mappings are illustrative. The 43-table design is unapproved and cannot establish API or runtime behavior. | Review contracts and schema only in separately authorized work. |
| Baseline §5 and gap analysis Layer C vs database proposal | ARCH-04 now approves precedence and per-run effective-version pinning. Stack arrays/settings do not establish complete field locks, propagation or lifecycle state. | Resolve remaining policy details and assess logical database gaps separately; do not modify the proposal or DDL here. |

The differences above include status conflicts, scope extensions and unresolved detail. Owner approvals dated 2026-12-21 resolve the specified ARCH-02/03/04/05/06/08 and Q-13 principles; they do not approve every recommendation in this review or establish implementation evidence.

## 9. Closure checklist

| Decision | Evidence required for review | Proposed reviewers |
|---|---|---|
| Tenant and runtime isolation | Validate approved per-run workspaces, workload identity, boundary controls and cleanup quarantine | Architecture, Security |
| Environment lifecycle | Validate split ownership, target authorization, lifecycle transitions and safe recovery | Product, Architecture, Operations |
| Agent execution | Implement/version contracts and verify durable orchestration, dependency scheduling, approval rechecks and recovery | Architecture, Backend/Runtime, Security |
| Initial provider and runtime | Decide initial matrix, access model, region, quotas, costs and exclusions under approved configurable-support principle | Architecture, Operations, Security, Product |
| Delivery scope | Verify scoped repository/sandbox permissions, target-bound approval and customer-controlled production release | Product, Delivery, QA, Security |
| Data and UI impact | Logical data gaps, proposed UI changes and constraints reviewed after scope decisions | Architecture, Database, UX/Frontend |
| Governance | Identity/role matrix, approval policy, audit retention and named signatories | Security, Product, Operations |

All reviewer roles are suggested. No named owner or review date is inferred. The owner-approved outcomes dated 2026-12-21 are recorded in the current register. Remaining Step 5 blockers are Q-07 lifecycle scope, Q-09 workflow authoring format, Q-11 protected-action details, Q-13 initial support matrix, Q-14 measurable operational targets and Q-15 named reviewers/sign-off; ARCH-07 model strategy and ARCH-09 data-integrity scope also remain open where required by Step 5 dependencies. Revisit each only when the stated owner decision or evidence prerequisite is available. Do not reopen the decisions already approved without new owner direction or contrary evidence.

## 10. Validation and stop point

The five requested areas and linked Step 5 architecture topics have documented proposals, owner-approved decisions where available, impacts, safeguards and remaining blockers. The separate Step 5 decision proposal referenced in earlier reports was not present in this repository’s `outputs/` directory during this review. The authoritative decision register and architecture records above provide the current decision evidence.

This update is documentation-only. No runtime tests, SQL execution, schema changes or cloud verification were performed. No application code, database schema, migration or infrastructure was changed. Step 5 remains Pending Verification; the owner-approved decisions do not demonstrate runtime acceptance or complete the linked open decisions.
