# vGPT Phase 0 Architecture Approval Reconciliation

**Status: Review record.** This reconciliation records the project owner's explicit approval of the listed decision IDs. An approval of a decision ID does not turn an unaccepted recommendation into an approved outcome. Only outcome scope supported by the owner's requirements or existing records is recorded as settled; missing selections are flagged for clarification.

The owner's instruction is direct approval evidence for the named IDs. It does not fill the original specification's blank signature fields, constitute Phase 0 exit approval, or authorize implementation.

## 1. Owner approvals and supported outcomes

The earlier instruction names Group 1 (ARCH-01, ARCH-02, Q-03, Q-04) and Group 2 (ARCH-03, ARCH-04, ARCH-05, ARCH-06, Q-09, Q-10, Q-11). A later owner instruction approves the Q-12 audit policy baseline, recorded in the Architecture Decision Register and `outputs/q-12-audit-policy-decision-closure.md`.

Earlier gap analyses, architecture closure notes and baseline reports are review snapshots from before this approval instruction. Their proposals and identified gaps remain useful; their statements that the listed decisions were unapproved or unassigned are superseded by the current register. The owner approvals do not resolve the implementation details listed below.

| Decision | Approved outcome or reconciliation finding | Evidence and limits now recorded |
|---|---|---|
| ARCH-01 | One company is one tenant; a tenant may manage multiple independent projects. Project/resource access must respect company and project boundaries. | Owner's multi-tenant and Layer C requirements; Architecture Decision Register ARCH-01; product-wide gap analysis §7 and Layer C requirements. Detailed membership, sharing and authorization enforcement remain open. |
| ARCH-02 | Each project requires its own configurable, isolated execution environment (Layer C); user and workload identities are separate. | Owner's confirmed technology direction and Layer C security requirements; Architecture Decision Register ARCH-02; architecture review closure §3. Isolation unit, workspace/runtime, network, credential and cleanup mechanisms remain open. |
| ARCH-03 | The owner explicitly approved this decision ID, but no exact provisioning/lifecycle outcome can be established from the existing proposal or approval notes. | Architecture Decision Register ARCH-03 now records the approval claim and requires clarification. The proposal's desired/observed state, confirmation, failure recovery and retirement recommendation has not been presumed approved. |
| ARCH-04 | Company-level defaults and permitted project-level overrides are required, and precedence must be explicit. | Owner's Layer C configuration requirements; Architecture Decision Register ARCH-04; final UI/UX design decisions §5. Exact precedence order, locked fields, propagation and active-run behavior remain open. |
| ARCH-05 | A central orchestrator coordinates agent work. Microsoft Agent Framework is the owner-confirmed framework for the planned agent implementation phase. | Owner's central-orchestration requirement and technology confirmation; Architecture Decision Register ARCH-05. Contracts, version pinning, tool grants, handoffs, scheduler authority and runtime semantics remain open. |
| ARCH-06 | Central coordination must cover dependencies, handoffs, retries and human approvals. | Owner's product-wide architecture requirement; Architecture Decision Register ARCH-06. Scheduling, retry limits, idempotency, recovery, cancellation, action-bound approval and resume semantics remain open. |
| Q-03 | Approved direction: Microsoft Entra ID; OpenID Connect Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core API access-token validation and authorization; provider-neutral OIDC integration; separate user and project workload identities. | Explicit owner instruction “Record Q-03 Identity Architecture Decision.” Verify Entra licensing and tenant capabilities before deployment; no specific licence is assumed. Exact Q-04 grants remain separate and unresolved. |
| Q-04 | Approved: the five baseline roles, mandatory company/project/resource boundaries, and support for configurable resource-level grants with explicit scope and least-privilege enforcement. Concrete grant values and policy semantics remain open. | Explicit owner instructions “Record Q-04 Authorization Decision” and “Close vGPT MVP Database Design Gaps.” Architecture Decision Register Q-04 and `outputs/q-04-authorization-decision-closure.md`. No concrete permission grants are inferred from role names. |
| Q-09 | Owner approval of Q-09 is recorded, but the selected initial workflow-authoring mode is not documented. | UI/UX specification §§3.9 and 5.2 and Execution Plan §6 allow Mermaid or structured definitions; the Architecture Decision Register's recommendation is not evidence of selection. Clarification required. |
| Q-10 | Owner approval of Q-10 is recorded, but no first-release MCP server/tool inventory or transport list is documented. | UI/UX specification §§1.3, 3.14 and 7; Step 4 Q-10; API inventory §7. No server/tool selection is inferred. |
| Q-11 | Human approval is required for protected actions. | Owner's direct approval and platform requirements; UI/UX specification §§1.1, 3.16–3.17, 7–8; Architecture Decision Register Q-11. The specific protected actions, approver eligibility and policy rules remain open. |
| Q-12 | Approved baseline: mandatory audit categories; controlled append-only writes; restricted application DB update/delete; protected backups/monitoring; sensitive-field allowlisting/redaction; configurable category/stream retention with provisional 365-day default subject to legal/regulatory/contractual requirements; separate deny-by-default access; no MVP export; controlled expiry/legal holds; human/system/service/workload actors; run/session trace IDs retained without FKs; protected-action audit disabled until Q-11 is approved. | Current owner instruction and `outputs/q-12-audit-policy-decision-closure.md`. This policy approval does not approve DDL, schema, database creation, or specific Q-04 grants. |

Approval status and outcome scope are reconciled separately. For ARCH-03, Q-09 and Q-10, the owner-approved decision IDs are recorded, but the approved selection itself is not established. Q-03 and Q-04's exact approved directions have since been established by the owner's explicit instructions and are recorded in the Architecture Decision Register and their respective closure reports. Q-04 grant values and grant-resolution semantics remain open. Implementation details remain open for all approved directions.

## 2. Decisions requiring owner clarification

The owner approval assertion is preserved for these IDs; clarification is needed to establish the exact outcome, not to question that the owner identified them as approved:

- **ARCH-03:** Which provisioning/lifecycle outcome was approved? The existing “separate project creation from authorized activation,” provisioning state/reconciliation, and retirement recommendations remain proposals unless the owner identifies them as the selected outcome.
- **Q-04 grant matrix:** What exact configurable permission keys and grants apply by role, tenant, project, resource and action? How are overlaps, revocation and scope intersection resolved? The approved grant capability and boundaries do not establish individual grants.
- **Q-09:** Is initial authoring Mermaid, structured, or a supported combination with defined execution mapping? The source offers alternatives but does not select one.
- **Q-10:** Which named MCP servers, tools, transports and project/agent allowlists are approved for the first release?

The following detail remains open under outcomes that are now recorded at principle/direction level:

- **ARCH-01:** membership lifecycle, project-resource sharing, cross-company sharing and concrete authorization enforcement.
- **ARCH-02:** isolation unit and trust boundary; compute, storage, network/egress and filesystem controls; workload identity issuance; resource limits; provisioning and cleanup.
- **ARCH-04:** precedence hierarchy, override allowlist, protected/locked values, propagation of company-default changes and configuration pinning for active runs.
- **ARCH-05:** agent input/output contracts, permitted tools, versioning, handoffs, validation, durable state and orchestrator/runtime responsibility.
- **ARCH-06:** dependency graph semantics, retry/backoff limits, idempotency, side-effect reconciliation, cancellation, recovery, approval binding and resume/replay rules.
- **Q-11:** protected-action inventory, eligible and independent approvers, comments, expiry, concurrency/supersession, evidence binding and authorization revalidation on resume.

These subdecisions should remain explicit blockers for affected design and implementation. No register recommendation has been substituted for owner clarification.

## 3. Decisions still pending/open

Only the owner-listed decisions were reconciled. The following retain their existing status in the Architecture Decision Register:

| Decision | Current recorded status |
|---|---|
| Q-07, MVP/release boundary | Needs User Decision |
| Q-08, upload rules | Needs User Decision |
| Q-13, cloud infrastructure/runtime support | Needs User Decision |
| Q-14, capacity/performance/streaming targets | Needs User Decision |
| Q-15, decision ownership/sign-off | Open |
| ARCH-07, AI model provider/demo strategy | Proposed for review |
| ARCH-08, development/testing/deployment authority | Proposed for review |
| ARCH-09, data architecture/integrity boundaries | Proposed for review |

Step 4 Q-02 and Q-06 remain Needs User Decision (exact frontend versions and design system/branding). Q-01 and Q-05 remain narrowly Approved for greenfield findings only. The confirmed technology direction remains Next.js + React + TypeScript; ASP.NET Core Web API + C#; Entity Framework Core; PostgreSQL; and Microsoft Agent Framework in its planned phase. This reconciliation does not change that baseline, approve cloud services, approve the 43-table schema, or pass the Phase 0 exit gate.

## 4. Files modified

1. `docs/architecture/vgpt-architecture-decision-register.md` — updated owner approval evidence/outcomes for the listed decisions; Q-03 and Q-04 later closure reports supersede earlier clarification snapshots for their approved outcome scope.
2. `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — added later Q-03/Q-04 outcomes; counts include both approved directions, while Q-04 grants remain open.
3. `docs/frontend-design/vgpt-final-ui-ux-design-decisions.md` — recorded supported approval scope; later Q-03/Q-04 directions supersede earlier identity/role clarification notes.
4. `outputs/phase-0-exit-package-review.md` — earlier review snapshot; later Q-03/Q-04 closure notes supersede their historical unresolved-outcome statements; Phase 0 exit remains unapproved.
5. `outputs/phase-0-architecture-approval-reconciliation.md` — earlier reconciliation updated below to incorporate later Q-03 and Q-04 outcomes.
6. `outputs/q-03-identity-decision-closure.md` — closure record for Q-03 and its remaining prerequisites.
7. `outputs/q-04-authorization-decision-closure.md` — closure record for Q-04 and its remaining grant-matrix decision.
8. `outputs/q-12-audit-policy-decision-closure.md` — records the subsequently approved Q-12 policy baseline; legal/contractual applicability and implementation details remain.

## 5. Validation results and stop point

- All eleven owner-listed IDs were checked: ARCH-01 through ARCH-06, Q-03, Q-04, Q-09, Q-10 and Q-11.
- Supported outcomes are stated narrowly. ARCH-03, Q-09 and Q-10 remain flagged for exact-outcome clarification. Q-03 identity and Q-04 role/boundary outcomes are recorded; Q-04's configurable permission grant values remain unresolved. No workflow mode, MCP inventory or lifecycle choice was inferred.
- The Architecture Decision Register retains all 20 original entries and identifiers. Decisions outside the owner-approved list retain their existing pending/open status.
- The final UI/UX design approval note and Step 4 Q records now cite the owner-approved IDs and preserve unresolved details.
- The confirmed technology stack is unchanged. No frontend source code, database design, SQL, backend project, API, migration, package or cloud resource was modified or created. No SQL was executed and Git was not initialized.
- Q-12 policy baseline is approved, with legal/contractual retention review and implementation details outstanding. No new grants are inferred; Q-11 protected-action details remain open. Overall schema/database creation and the Phase 0 exit gate remain unapproved.

