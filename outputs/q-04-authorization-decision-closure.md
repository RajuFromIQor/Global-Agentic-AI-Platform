# Q-04 Authorization Decision Closure

## Status and approval evidence

**Approved:** the baseline roles, mandatory authorization rules, and support for configurable resource-level grants with explicit scope and least-privilege enforcement. **Open:** concrete grant values, permission keys and detailed role/action/scope mappings.

Approval evidence is the project owner's explicit instruction, “Record Q-04 Authorization Decision.” This records the approved decision scope; it does not approve a complete permission matrix or authorize implementation.

The project owner's later instruction, “Close vGPT MVP Database Design Gaps,” additionally approves the configurable resource-level grant capability, explicit scope and least-privilege enforcement. This is a model-capability direction; no specific grants or grant conflict semantics are approved.

## Approved baseline roles

| Role | Approved responsibility |
|---|---|
| Platform Admin | Global platform administration. This role does not automatically grant customer project data access. |
| Company Admin | Company and tenant administration. |
| Project Admin | Project administration. |
| Project Member | Authorized project operations. |
| Viewer | Read-only access. |

These are the five approved baseline roles. No additional role is introduced. The role names do not themselves specify or grant access to any particular resource or action.

## Approved authorization rules

1. A user may belong to multiple companies.
2. Company membership alone does not grant access to all projects in that company.
3. Project membership alone does not grant access to all resources in that project.
4. Authorization is enforced server-side in ASP.NET Core APIs; frontend visibility is not an authorization boundary.
5. Agents and MCP tools cannot grant themselves permissions.
6. Protected actions require approval from an authorized human.
7. Platform Admin does not automatically receive access to customer project data.

## Security considerations

- Resolve the authenticated user’s company, project and resource access from explicit authorization data on each protected operation; do not trust client-provided context or role labels by themselves.
- Enforce authorization for direct API/resource access, including nested resources and agent/MCP operations. Deny unauthorized requests regardless of UI state.
- Do not allow an agent or tool to elevate its own privileges, modify grants, or substitute its identity for an authorized human approver.
- Bind any protected-action approval to a human authorized for that action and scope. The exact action inventory and approval mechanics remain open under Q-11.
- Keep Platform Admin platform operations separate from customer project data access; any exceptional data access requires a separate explicit grant and policy decision.
- Record and audit authorization decisions and changes under the applicable future audit policy; this closure does not decide retention or export rules.

These considerations explain the approved boundaries. They do not define a new role, concrete permission grant, API contract or implementation design.

## Unresolved permission details

The following remain for separate owner review; no values are inferred here:

- The actions each role may perform at platform, company, project and individual-resource scope.
- The resource types and operations covered by configurable grants, including read, create, update, delete, execute, approve and administer where applicable.
- How explicit project membership is granted, revoked and verified for users belonging to multiple companies.
- Which resources require separate assignment after project membership, and how access is inherited or denied. No inheritance is assumed.
- Whether company-level administration grants any project-level administrative actions; the approved rule does not grant all-project access from company membership.
- Any exceptional Platform Admin access to customer project data, including authorization, justification, duration and audit controls.
- The authorized human approver eligibility and approval policy details for protected actions (Q-11).
- Workload identity permissions, credential scopes, delegation constraints and lifecycle, coordinated with Q-03 and project isolation decisions.
- Exact denial behavior, audit event fields, retention and evidence requirements.

The approved capability is configurable scoped grants with least-privilege enforcement. The proposed database representation treats an absent active grant as no authorization; confirm effective-grant semantics, overlap handling and scope intersection before schema approval. This closure does not establish the complete grant semantics.

## Proposed acceptance criteria

These criteria are proposed future verification evidence; they have not been tested:

1. The documented baseline contains exactly the five approved roles and no additional roles.
2. A user in two companies is evaluated independently for each company and cannot access a project without explicit project authorization.
3. A project member cannot access a resource unless resource-level policy permits that operation.
4. ASP.NET Core API authorization denies unauthorized direct requests even when the UI exposes or submits an action.
5. An agent or MCP tool cannot change its own or another principal's grants.
6. A protected action cannot proceed without an authorized human approval for its applicable scope.
7. Platform Admin access to customer project data is denied unless separately and explicitly granted under an approved policy.
8. Grant creation, change and revocation are attributable to an authorized actor and produce auditable events, subject to the separately approved audit policy.

## Records updated

1. `docs/architecture/vgpt-architecture-decision-register.md` — Q-04 records the five approved roles, mandatory rules and approved scoped-grant capability; concrete grant values remain open.
2. `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — Q-04 row and status counts updated; approved role/rule/grant-capability direction is distinguished from open grant values.
3. `docs/frontend-design/vgpt-final-ui-ux-design-decisions.md` — role visibility guidance uses the approved five-role baseline; grant values remain open.
4. `outputs/phase-0-architecture-approval-reconciliation.md` — Q-04 outcome and remaining grant clarification updated.
5. `outputs/phase-0-exit-package-review.md` — a later Q-04 status note supersedes its historical role-baseline uncertainty; Phase 0 exit remains unapproved.
6. `outputs/q-04-authorization-decision-closure.md` — this closure record, updated with the later approved scoped-grant direction.
7. Subsequent database-design follow-up is documented in `docs/database/` and summarized in `outputs/mvp-database-schema-approval-package.md`; the revised schema remains a proposal pending owner approval.

## Validation

- Q-04 is recorded consistently as approved for the five-role baseline and mandatory authorization rules in the Architecture Decision Register, Step 4 register, architecture approval reconciliation and this closure report.
- Configurable resource-level grants with explicit scope and least-privilege enforcement are approved; specific permission values, role/action/scope mappings and grant-resolution semantics remain unresolved and are not described as approved.
- Q-03 identity approval and its Entra deployment prerequisites remain unchanged. Q-11 policy details, ARCH decisions, and other pending questions remain open.
- The Architecture Decision Register still contains 20 unique decisions with existing identifiers.
- Step 4 totals remain balanced: 1 Open, 25 Proposed, 14 Needs User Decision and 10 Approved. Q-04 is counted as approved for its baseline outcome; its grant-matrix subdecision remains open.
- No authentication or authorization code, frontend screen, API contract, package, backend project or cloud resource was modified or created. Database design documents and the unexecuted DDL proposal were updated in the follow-up; no SQL was executed and no database or migration was created. No implementation or Phase 0 exit approval is implied.
