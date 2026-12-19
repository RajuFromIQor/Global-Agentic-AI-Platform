# vGPT Phase 0 Technology Baseline Reconciliation

**Status:** Review draft. The project owner confirmed the technology direction below; this is not approval of unresolved architecture decisions or the Phase 0 exit gate.

## 1. Executive summary

The Development Execution Plan and older supporting records described a Python/FastAPI backend. The owner has now confirmed ASP.NET Core Web API and C# as the backend direction, Entity Framework Core as the ORM, PostgreSQL as the relational database, and Microsoft Agent Framework for the planned agent implementation phase. The plan and only the supporting planning records that carried the superseded selection have been updated. The existing backend remains a placeholder; no API, database, authentication, agent runtime, or isolated execution environment has been implemented.

The owner-confirmed directions are recorded separately from architecture approvals. No final outcome is recorded for any of the Architecture Decision Register's 20 entries: Q-15 is marked Open, the other entries are proposed for review, and each approval status remains Pending. Step 4 Q-01 and Q-05 retain narrow approvals for greenfield facts only. The Phase 0 exit gate is not approved: several identity, authorization, API, data, security, Layer C, delivery, and product-scope decisions remain unresolved, and the plan's gate requires approved contracts and sign-off.

## 2. Materials reviewed

- Backend foundation assessment: [outputs/backend-foundation-assessment.md](backend-foundation-assessment.md).
- Development Execution Plan v1.0, updated copy: [vGPT_Agentic_AI_Development_Execution_Plan_Final.docx](<C:/Users/ashmi/Downloads/vGPT_Agentic_AI_Development_Execution_Plan_Final.docx>).
- Architecture baseline proposal: [vgpt-enterprise-architecture-baseline-proposal.md](../docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md).
- Architecture decision register: [vgpt-architecture-decision-register.md](../docs/architecture/vgpt-architecture-decision-register.md).
- Architecture review closure: [vgpt-architecture-review-closure.md](../docs/architecture/vgpt-architecture-review-closure.md).
- Discovery decision/baseline record: [phase-0-step-4-decision-register-and-baseline.md](../docs/discovery/phase-0-step-4-decision-register-and-baseline.md).
- Project README and backend placeholder note: [README.md](../README.md), [backend/README.md](../backend/README.md).
- The original UI/UX specification, database proposal files, frontend implementation, and other discovery assessments were referenced for status and dependencies; they were not changed.

## 3. Confirmed technology direction

| Area | Confirmed direction | Limits of confirmation |
|---|---|---|
| Frontend | Next.js, React, TypeScript | Exact versions and package choices remain subject to the Step 4 record. |
| Backend | ASP.NET Core Web API, C# | .NET version, API contracts, route design, deployment and implementation structure remain open. |
| ORM | Entity Framework Core | Version, provider configuration and model mapping remain open. |
| Relational database | PostgreSQL | Version, hosting, extensions, logical schema, migrations and tenancy enforcement remain open. |
| Agent framework | Microsoft Agent Framework during the planned agent implementation phase | Agent contracts, orchestration semantics, runtime, package version and execution boundary remain open. |
| Execution | Isolated project-specific execution environments (Layer C) | Trust boundary, isolation mechanism, provisioning, lifecycle and network/identity controls remain open. |
| Cloud direction | Azure-ready | No Azure service, subscription, region, runtime, AWS support or Kubernetes support has been approved. |

The rationale recorded in the plan is to follow the owner-selected C# backend direction, retain PostgreSQL, use Microsoft Agent Framework in its planned phase, and preserve isolated project execution. This changes the selected backend technology; it does not change product scope, architecture approval status, API or database contracts, or delivery phase gates.

## 4. Previously approved items and approval evidence

| Record | Status | What the evidence supports | What it does not approve |
|---|---|---|---|
| Step 4 Q-01 | Approved, narrow factual finding | The project is greenfield / no authoritative existing implementation was established, as recorded in the Step 4 evidence. | No future architecture, repository design or technology selection. |
| Step 4 Q-05 | Approved, narrow factual finding | No existing vGPT API/schema artifact was identified in the assessed scaffold. | No proposed endpoint, DTO, authentication dependency or API contract. |
| Owner-confirmed technology directions in Step 4 §5.1 | Confirmed by project owner on 2026-12-18 | The technology direction in §3 above. | None of Q-03/Q-04/Q-07–Q-15 or ARCH-01–ARCH-09; no APIs, schema, identity, cloud services or Layer C mechanism. |
| Architecture Decision Register Q-03, Q-04, Q-07–Q-15 and ARCH-01–ARCH-09 | No final outcome recorded; Q-15 current status is Open, the other entries are Proposed for review, and their approval statuses are Pending. | The register contains recommendations and criteria for human review. | No recommendation is approved by inclusion in the register. |

Q-01/Q-05 refer to narrow findings in the separate Step 4 register. They are not entries among the Architecture Decision Register's 20 items. No evidence reviewed shows any of the 20 architecture decisions approved. The document's recommendations and proposed acceptance criteria are not approval evidence.

## 5. Planning record changes

The plan's former Python/FastAPI baseline was replaced with the owner-confirmed backend direction. Targeted changes update the backend baseline statements, the browser-to-control-plane description, and discovery/API inspection references to ASP.NET Core and OpenAPI where available. They preserve the plan's ordered phases and scope. The plan also states that API routes and examples remain unapproved until checked against an available API definition and approved database design; exact toolchain/package versions are not selected.

Supporting updates record the direction and approval limits in the Step 4 baseline record, architecture decision register, architecture baseline technology mapping, root README, and backend placeholder note. The architecture review closure's LangGraph candidate statement was corrected to reflect the later Microsoft Agent Framework confirmation while leaving contracts, runtime and orchestration semantics open. Historical Step 4 evidence that no FastAPI application existed was retained as historical evidence, not as a current technology selection.

No change was made to the 43-table database proposal, original UI/UX specification, frontend code, API contracts, database schema/SQL, or application source code.

## 6. Remaining open decisions

### Step 4 decision register

- **Q-02:** Exact frontend versions/toolchain decisions remain open.
- **Q-03:** Identity provider and authentication flow.
- **Q-04:** Roles, resource-level permissions, and enforcement matrix.
- **Q-06:** UI/design-system decisions as recorded in Step 4.
- **Q-07:** MVP and release boundary.
- **Q-08:** Upload types, limits, scanning and related policy.
- **Q-09:** Workflow authoring format and execution representation.
- **Q-10:** Initial MCP servers, tools, allowlists and scope.
- **Q-11:** Protected actions and human approval rules.
- **Q-12:** Retention, audit and export requirements.
- **Q-13:** Actual cloud infrastructure and supported runtime; Azure remains a candidate/direction only.
- **Q-14:** Capacity, performance, streaming and service objectives.
- **Q-15:** Decision ownership and sign-off; status remains Open in Step 4.

### Architecture Decision Register

No final decision is recorded for Q-03, Q-04, Q-07–Q-15 or ARCH-01–ARCH-09. Q-15 is Open; the other entries are Proposed for review, with approval status Pending. In particular:

- **Multi-tenancy and authorization:** company = tenant and multiple projects per company are product direction; resource-level access rules and enforcement design are not approved. Separate user and workload identities remain an architectural requirement whose provider, claims and lifecycle are undecided.
- **Layer C:** project-specific execution isolation is confirmed as a requirement, but the trust boundary, workspace/container/VM mechanism, network policy, credential exposure, provisioning, cleanup and lifecycle are not approved.
- **Agent and workflow execution:** Microsoft Agent Framework is confirmed for its planned phase; agent contracts, orchestration authority, handoffs, dependency semantics, retries, recovery, idempotency and durable checkpoints remain open.
- **Data:** PostgreSQL is confirmed as a technology direction. The 43-table design remains a proposal, not an approved schema. Tenant isolation strategy, resource ownership, audit/retention, concurrency and migration policy need approval.
- **Cloud and model hosting:** Azure-ready direction does not select services or a hosting environment. AI model hosting/provider is independent from infrastructure hosting; do not infer paid Azure OpenAI availability.
- **Delivery boundary:** automation from requirements through deployment/maintenance, test authority, approval checkpoints and release responsibility remain scoped by Q-07/Q-11/Q-13 and ARCH-08, not confirmed by the backend technology choice.

The owner also requires human approval for protected actions. The concrete protected-action list and approver rules remain Q-11. The requirement does not itself settle authorization policy or the implementation contract.

## 7. Phase 0 exit-gate status

The Development Execution Plan §3 requires discovery artifacts, reviewed screen-to-API mapping, confirmed database and identity understanding, screenshot mapping, resolved or assigned open questions, approved P0 scope, API contracts, security model, estimate and sprint plan. Its stated exit criterion is “Gap assessment and approved contracts.” The Phase 0 gate therefore remains **not approved / not passed**.

| Exit-gate area | Status in reviewed records | Remaining evidence or action |
|---|---|---|
| Repository and architecture assessment | Reports exist; backend assessment found a greenfield placeholder. | Owner review and acceptance of assessed facts/gaps. |
| API and capability inventory | No implemented backend/API contract identified. | Screen-to-API mapping with actual/proposed status and approved contract decisions. |
| Database and identity understanding | PostgreSQL direction confirmed; no database/schema implementation. Identity and permissions remain open. | Approve logical data/tenancy approach, identity and authorization model. |
| Screenshot-to-screen mapping | Step 1 report is recorded as complete in the project history. | Owner review; this reconciliation did not re-review screenshots. |
| Decisions and open-question ownership | Step 4 and architecture decision registers exist; multiple decisions remain pending/unassigned. | Assign accountable owners, decide blockers, record explicit outcomes. |
| P0 scope and security model | Not approved by the materials reviewed. | Resolve Q-07, Q-03/Q-04, Layer C/agent decisions and protected-action controls. |
| Estimate and sprint plan | Not evidenced as approved in reviewed records. | Review and approve estimates, dependencies, sprint plan and release authority. |
| Phase 0 sign-off | Not evidenced; architecture register remains a review draft. | Record required stakeholder sign-offs and explicit gate decision. |

This reconciliation does not mark any exit item complete based solely on the technology confirmation.

## 8. Recommended next step

Complete and review the Phase 0 exit-gate package: reconcile the open questions above, assign owners, approve the MVP/security/data/API decisions required by the plan, and record sign-offs. Once the owner explicitly approves the Phase 0 exit, begin the next authorized implementation phase. The backend foundation assessment recommends a separately approved, minimal ASP.NET Core foundation slice (solution/API/test project setup and a health endpoint) before contract-dependent business APIs. That is a recommendation only; no project or code was created here. Keep Microsoft Agent Framework work in the planned agent phase and defer implementation of Layer C until isolation and provisioning decisions are approved.

## 9. Files changed

1. `C:/Users/ashmi/Downloads/vGPT_Agentic_AI_Development_Execution_Plan_Final.docx` — corrected backend references and documented the owner-confirmed baseline and its limits.
2. `README.md` — current technology direction and approval limits.
3. `backend/README.md` — placeholder status and confirmed technology direction.
4. `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — §5.1 technology status, active hosting/control-plane wording, and count/status reconciliation.
5. `docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md` — targeted technology mapping update.
6. `docs/architecture/vgpt-architecture-decision-register.md` — separate technology baseline note and explicit continued pending status of all 20 decisions.
7. `docs/architecture/vgpt-architecture-review-closure.md` — corrected agent-framework candidate reference; decision remains pending.
8. `outputs/phase-0-technology-baseline-reconciliation.md` — this report.

## 10. Validation and limitations

- The updated plan copy contains ASP.NET Core, C#, Entity Framework Core, PostgreSQL and Microsoft Agent Framework; text inspection found no remaining Python, FastAPI or Pydantic references in that plan.
- The staged and updated plan files have matching SHA-256 hashes. The report and changed Markdown records were checked for status wording and active technology references.
- The Architecture Decision Register still records no final outcome for any of its 20 decisions; Step 4 retains only the narrow Q-01/Q-05 approvals plus owner-confirmed baseline items. Azure services and AWS/Kubernetes support are not approved.
- No application source code, database schemas, migrations or SQL were changed. No dependencies were installed, cloud resources provisioned or Git initialized.
- The bundled LibreOffice renderer was unavailable, so the updated DOCX was not rendered for visual page-by-page inspection. Its extracted text and preserved document structure were inspected; Microsoft Word rendering was not claimed.
- No new identity provider, API contract, schema, cloud service, environment mechanism, package version or approval outcome was inferred.
