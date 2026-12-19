# vGPT MVP Database Implementation Assessment

## 1. Purpose and source boundary

This assessment began against the 43-table proposal and is updated to reflect the owner's later approval of explicit scoped grants and separate platform audit events. The revised proposal contains 46 tables. The first milestone covers identity integration and profiles; company/tenant and membership; project and membership; five baseline roles; authorization foundations; and audit records.

The existing design remains a **proposal**, not an approved or implemented schema. PostgreSQL DDL was not executed. This assessment does not approve the revised DDL or create database artifacts.

### Materials reviewed

- `docs/database/vgpt-database-design.md` — objectives, data dictionary, relationships, isolation and unresolved decisions.
- `docs/database/vgpt-postgresql-ddl-proposal.sql` — all proposed table definitions, constraints and indexes; reviewed as text only.
- `docs/database/vgpt-database-design-review.md` — table count, integrity gaps, risks and validation record.
- `docs/database/vgpt-database-screen-mapping.md` — screen-to-table rationale and scope limits.
- `docs/database/vgpt-entity-relationship-diagram.md` — relationship diagrams and relationship notes.
- `docs/architecture/vgpt-architecture-decision-register.md` and `outputs/q-03-identity-decision-closure.md` — current Q-03 identity direction.
- `outputs/q-04-authorization-decision-closure.md` — current approved role baseline and authorization rules.
- `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — current status/counts and unresolved Q decisions.

The Q-03 and Q-04 closure records are the current approved decision evidence. Earlier database documents that describe identity or roles as undecided remain historical proposal text; they have not been edited here.

## 2. Assessment summary

The smallest practical footprint in the revised proposal is twelve required tables: `tenants`, `users`, `roles`, `tenant_memberships`, `tenant_membership_roles`, `projects`, `project_memberships`, `project_membership_roles`, `platform_role_assignments`, `role_permission_grants`, `audit_events`, and `platform_audit_events`.

The revision addresses the owner's approved directions by representing global platform role assignments, explicit-scope configurable grants, and platform audit events separately from tenant/project audit events. This remains a proposal, not an approved schema. Grant values and effective authorization semantics still require review.

The proposed membership FKs support the core rule that a project member must also be a member of that project's tenant. They do not enforce authorization at each project/resource/action. ASP.NET Core APIs remain the authorization enforcement point under Q-04.

## 3. Q-03 and Q-04 effects on the database assessment

### Q-03 — Identity

Approved direction: Microsoft Entra ID initially; OIDC Authorization Code Flow with PKCE; secure HTTP-only web-session cookies; ASP.NET Core APIs validate access tokens and enforce authorization; provider-neutral OIDC integration; separate user and project workload identities. Entra licensing and capability availability must be verified before deployment; no specific licence is assumed.

Database implications:

- The existing `users` table's unique `(identity_issuer, identity_subject)` external identity pair is compatible with a provider-neutral external identity reference for the initial identity.
- `users` contains profile fields `display_name` and `email`, both nullable. The required profile fields and synchronization source are not specified.
- No local password storage is proposed, consistent with external identity.
- No web authentication-session table is present. Q-03 does not decide whether the secure cookie represents a stateless protected ticket or a server-backed session, so no session table is assumed required.
- The current `users` shape stores one issuer/subject pair per user. Whether one human may link multiple OIDC identities to one profile remains open for future provider expansion.
- Project workload identity persistence/lifecycle is not modeled by these first-milestone tables. The design's project credentials are deferred and cannot substitute for a workload identity model.

### Q-04 — Roles and authorization

Approved baseline roles:

| Role | Approved responsibility |
|---|---|
| Platform Admin | Global platform administration; no automatic customer project data access. |
| Company Admin | Company and tenant administration. |
| Project Admin | Project administration. |
| Project Member | Authorized project operations. |
| Viewer | Read-only access. |

Approved rules: users may belong to multiple companies; company membership alone grants no automatic access to all projects; project membership alone grants no automatic access to all resources; ASP.NET Core APIs enforce authorization server-side; agents/MCP tools cannot grant themselves permissions; protected actions require authorized human approval; Platform Admin has no automatic customer project data access.

Database implications:

- `platform_role_assignments`, `tenant_membership_roles` and `project_membership_roles` represent the three role scopes; composite role/scope FKs and checks constrain membership assignment tables to the matching scope.
- `role_permission_grants` represents configurable grants with explicit platform/tenant/project/resource target scope. Concrete permission keys and grant values remain unresolved; the proposal stores no predefined permission matrix.
- Polymorphic `resource_type`/`resource_id` targets cannot be FK-validated to every resource table. API authorization must verify resource ownership and require an explicit role assignment, membership and applicable grant.
- The schema alone cannot enforce effective authorization or the rule that membership does not imply all project/resource access. ASP.NET Core APIs must enforce the approved boundaries for every operation.
- The `approval_requests` and `approval_decisions` tables are candidates for future protected-action records, but Q-11's protected-action list and approval mechanics remain unresolved. Their presence does not establish an authorized approver rule.

## 4. Existing-table classification for the MVP

Classification is limited to the requested milestone. “Optional/conditional” means include only if the first milestone actually persists that feature. “Deferred” means outside this milestone, while the tables remain in the 46-table proposal for later capabilities.

### Required — 12 tables

| Table | Milestone role and evidence | Notes/gaps |
|---|---|---|
| `tenants` | Company = tenant root. | Required for company isolation. |
| `users` | Provider-neutral user identity reference and profile fields. | Current identity uniqueness is issuer + subject; profile requirements and multi-identity linking remain open. |
| `roles` | Catalog for the five approved baseline role names. | Revised scope check permits platform, tenant and project; role scopes are not seeded by this proposal. |
| `tenant_memberships` | Associates a user with a company/tenant; unique per `(tenant_id,user_id)`. | Supports a user belonging to multiple companies. Invitation/removal semantics remain open. |
| `tenant_membership_roles` | Assigns tenant-scope role labels, including Company Admin. | Revised role/scope FK permits only tenant-scope roles; does not imply project membership or project data access. |
| `projects` | Project records owned by a tenant, with project profile fields. | Composite tenant key supports project isolation. Lifecycle/delete semantics and validated stack configuration remain open. |
| `project_memberships` | Explicit user membership in a project. | Proposed composite FKs bind membership to a project and to a user who belongs to that same tenant. |
| `project_membership_roles` | Assigns project-scope role labels, including Project Admin, Project Member and Viewer. | Revised role/scope FK permits only project-scope roles; does not itself authorize every project resource. |
| `platform_role_assignments` | Assigns platform-scope role(s), including Platform Admin, independently from tenant/project membership. | No automatic customer project data access; actual platform permissions require explicit grants. |
| `role_permission_grants` | Stores configurable role permissions with explicit platform/tenant/project/resource scope. | No predefined permission values are seeded. Resource ownership and effective scope are verified by ASP.NET Core APIs. |
| `audit_events` | Tenant/project activity records for the milestone. | Tenant and optional tenant-bound project FKs remain. Nullable `run_id`/`session_id` are traceability identifiers without database-level FK validation in this phase; the project-required check remains. The Q-12 policy baseline is owner-approved: append-only controlled writing, restricted normal DB update/delete, protected backups/monitoring, no hash chaining, secret exclusion/redaction, configurable retention with a provisional 365-day default subject to applicable obligations, controlled expiry/legal holds, no MVP export, and actor categories. DDL does not enforce these controls; event-field mapping, legal review and implementation validation remain. |
| `platform_audit_events` | Platform-level audit records, kept separate from tenant/project events. | No project/run/session columns; Q-12 approves the policy baseline and separate access streams; DDL does not enforce immutability, redaction or retention. Legal/contractual validation and implementation evidence remain. |

### Optional or conditional — 4 tables

| Table | Include only if | Why conditional |
|---|---|---|
| `project_settings` | The first milestone stores editable project configuration beyond `projects` fields. | Three category JSON settings are proposed, but the milestone does not specify configuration editing. JSON schema and company-default precedence are unresolved. |
| `policy_versions` | The milestone persists versioned policy documents used by authorization or approvals. | It stores policy snapshots, not role-to-action/resource grants. Policy format and Q-11 binding are unresolved. |
| `approval_requests` | The first milestone performs a protected action that must pause pending human approval. | Q-04 establishes the approval requirement for protected actions; Q-11 has not established which actions are in this milestone or the request semantics. |
| `approval_decisions` | `approval_requests` is included and the milestone persists a human decision. | Approver eligibility, decision cardinality, supersession and resume semantics remain open. |

If the first milestone executes any protected action, approval persistence must be resolved before that operation is included; it cannot be treated as an optional bypass.

### Deferred — 30 tables

| Table | Reason deferred from this milestone |
|---|---|
| `agents` | Agent management/runtime is outside the milestone. |
| `agent_versions` | Versioned agent definitions are outside scope. |
| `agent_runtime_configs` | Runtime configuration/health is outside scope. |
| `workflows` | Workflow authoring/execution is outside scope. |
| `workflow_versions` | Versioned workflow definitions are outside scope; authoring format remains open (Q-09). |
| `playbooks` | Reusable playbook management is outside scope. |
| `playbook_versions` | Versioned playbook content is outside scope. |
| `skills` | Skill management is outside scope. |
| `skill_versions` | Versioned skill content is outside scope. |
| `credential_metadata` | Project credentials/integrations are outside this identity-and-membership milestone; credential lifecycle is unresolved. |
| `mcp_servers` | MCP catalog is outside scope; initial allowlist remains open (Q-10). |
| `mcp_server_tools` | MCP discovery inventory is outside scope. |
| `project_mcp_bindings` | Project MCP bindings are outside scope. |
| `project_mcp_tool_authorizations` | Tool allowlists are outside scope; this is not a user permission grant model. |
| `agent_skill_assignments` | Agent/skill assignment is outside scope. |
| `agent_playbook_assignments` | Agent/playbook assignment is outside scope. |
| `agent_credential_assignments` | Agent credential assignment is outside scope. |
| `agent_mcp_tool_assignments` | Agent/tool assignment is outside scope. |
| `repositories` | Repository integration is outside this milestone. |
| `repository_sync_jobs` | Repository synchronization is outside this milestone. |
| `sessions` | Chat/session workspace is outside this milestone; this is not an authentication cookie/session table. |
| `session_messages` | Chat history is outside this milestone. |
| `session_attachments` | Chat attachment metadata is outside this milestone. |
| `agent_runs` | Agent execution is outside this milestone. |
| `run_steps` | Run step history is outside this milestone. |
| `run_events` | Run event streaming/replay is outside this milestone. |
| `run_artifacts` | Agent output artifacts are outside this milestone. |
| `documents` | Knowledge/document management is outside this milestone. |
| `document_versions` | Document versioning/index state is outside this milestone. |
| `ingestion_jobs` | Knowledge ingestion processing is outside this milestone. |

**Inventory check:** 12 required + 4 optional/conditional + 30 deferred = all 46 proposed tables. The proposal retains the original 43 domains and adds only the three structures required by the approved platform-role, scoped-grant and separated-audit directions.

## 5. Relationships and constraints relevant to the milestone

### Relationships already present in the proposal

- `tenants` 1:N `tenant_memberships` and `projects`.
- `users` 1:N `tenant_memberships`, allowing multi-company membership because `(tenant_id,user_id)` is unique per tenant rather than globally.
- `projects` belongs to a tenant using `(tenant_id,id)`.
- `project_memberships` references `(tenant_id,project_id)` and the corresponding `(tenant_id,user_id)` tenant membership. This supports the rule that project membership belongs to the same company as the project.
- `platform_role_assignments` connects users to platform-scope roles without creating company/project membership. Tenant and project role assignment tables connect memberships to same-scope roles.
- `role_permission_grants` connects roles to explicit action keys and scope targets. Tenant/project FKs constrain provided context IDs, but polymorphic resource ownership must be checked by the API.
- `audit_events` belongs to a tenant and optionally a project; run/session identifiers require project scope but are not database-FK-validated in this phase. `platform_audit_events` has no project/run/session columns and optionally identifies the tenant targeted by a platform operation.

### Gaps before schema approval

1. **Grant values and semantics:** table structure exists, but permission keys/grants, role combinations, grant overlap/precedence, revocation timing and scope-intersection rules are not decided. The proposed model must not widen beyond a user's explicit membership.
2. **Polymorphic resource integrity:** `resource_type`/`resource_id` cannot directly FK to all resource tables. ASP.NET Core must verify resource existence and tenant/project ownership for every grant evaluation.
3. **Membership is not authorization:** composite membership FKs prevent some invalid relationships but do not answer whether a user may perform an action or access an individual resource. APIs must enforce role assignment + membership + applicable grant.
4. **Actor membership/authority integrity:** creator, assigner, grantor, requester, approver and audit actor FKs often prove only that a `users` row exists; they do not prove tenant membership or authority. Define required DB constraints vs application checks.
5. **Platform data boundary:** `platform_role_assignments` grants a platform role only. No project-data access is implied; exceptional access requires an explicit scoped grant and an approved policy.
6. **Audit guarantees:** platform vs tenant/project event tables are separated. The owner approved the Q-12 policy baseline, but DDL does not enforce append-only behavior, event completeness, redaction, retention or deletion. Implement controlled writes/permissions and operational controls; verify legal applicability and category-specific settings.
7. **Audit cross-scope integrity:** project-linked run/session references require a project scope and composite FKs constrain tenant/project; actor membership and event-target authority still require verification.
8. **Identity/profile lifecycle:** profile nullability, claim synchronization, disabled-user handling, identity linking across future OIDC providers and user deletion/anonymization are not fully specified.
9. **Role assignment administration:** `assigned_by_user_id` and grantor FKs do not ensure the actor may assign/revoke a role/grant or prove that the change was audited.

These remaining items are schema/design questions, not permission values. No SQL was executed. The updated DDL remains a review proposal.

## 6. Unresolved decisions and blockers

- **Q-04 grant values:** exact permission keys and role/action/scope/resource values, role combination/overlap behavior, inheritance/denial semantics, grant revocation and exceptional Platform Admin customer-data access remain for approval. The approved direction is scoped configurable grants with least-privilege enforcement; the proposal's no-active-grant-means-no-grant behavior and scope-intersection rule need review.
- **Q-11 protected actions:** identify which operations in the first milestone require human approval and define approver eligibility, action binding, decision cardinality, expiry and audit. If no protected actions are in the milestone, record that scope boundary explicitly before deferring approval tables.
- **Q-12 audit policy:** baseline approved. Remaining implementation/design work includes event-to-field mapping, retention configuration outside the current schema unless separately approved, legal/contractual applicability, legal-hold/deletion operations, and validation. Export is deferred from MVP; protected-action audit is gated on Q-11.
- **Identity details:** verify Entra licensing/capabilities before deployment without assuming a licence; define user profile fields/claim mapping; decide session persistence and whether multiple external OIDC identities can link to one user.
- **Schema approval:** review role scope and assignment integrity, grant value/resolution rules, polymorphic resource ownership checks and actor membership integrity. The existing DDL has not been approved.
- **Database implementation baseline:** PostgreSQL is the confirmed relational database direction, but no PostgreSQL version/provider, schema, migration or database has been approved/created by these records.
- **Lifecycle:** tenant/project membership invitation/removal, project archive/delete, audit record retention and user deactivation effects are not fully decided.

## 7. Smallest practical MVP schema recommendation

Use the twelve required tables in the revised proposal as the logical core: the nine identity/company/project/tenant-audit tables plus `platform_role_assignments`, `role_permission_grants`, and `platform_audit_events`. Review grant resolution and actor/resource integrity before approving the schema. Add `project_settings` only if project configuration is included in the first milestone. Add `policy_versions`, `approval_requests` and `approval_decisions` only for the corresponding approved policy/protected-action scope. Defer all agent, workflow, MCP, credential, repository, session/chat, run, document and ingestion tables until those capabilities are in the approved milestone.

This is a scope recommendation only. It does not approve the twelve-table subset as-is, the revised DDL, concrete grant values, or unresolved grant-resolution semantics.

## 8. Recommended implementation sequence (after separate approval)

1. **Close logical design blockers:** approve grant keys/values and resolution rules, authorization checks for polymorphic resource references, actor authority checks, audit event set and Q-11 scope for the first milestone. The platform role, grant capability and audit separation are already reflected in the revised proposal.
2. **Review the minimal schema proposal:** validate multi-company membership, explicit project membership, role-scope FKs, platform-role separation, explicit scoped grants and separate audit streams. Preserve extension points for later agent/workflow/MCP/Layer C data, but do not include those tables in the MVP solely for speculative use.
3. **Approve schema and migration plan:** compare the revised ER model and DDL with Q-03/Q-04, the approved architecture, API contracts and database lifecycle policies. Get explicit review before any database or migration work.
4. **Implement identity/profile and company foundation:** establish roles/catalog seed data, tenants, users, memberships and audit recording according to the approved lifecycle and transaction boundaries.
5. **Implement project and authorization foundation:** create projects, explicit project memberships and role assignments; enforce server-side authorization and test company/project/resource denial paths against the approved grant model.
6. **Add conditional policy/approval/settings data only when in scope:** do not allow protected actions to proceed without the approved human-approval path. Keep deferred capability tables out of the MVP migration unless the milestone is separately expanded and approved.

No implementation step was executed as part of this assessment.

## 9. Validation and stop point

- Reviewed all five files in `docs/database/`, including the complete data dictionary/table inventory and the DDL definitions and constraints relevant to the milestone.
- Counted 46 `CREATE TABLE` declarations in the revised `vgpt-postgresql-ddl-proposal.sql` and mapped every table once: 12 required, 4 optional/conditional, 30 deferred.
- Cross-checked the classification against the database design/review, screen mapping, ER diagram, current Q-03 closure and current Q-04 closure. The owner-approved audit FK adjustment is documented in `outputs/mvp-audit-schema-decision-closure.md`; it does not change table classification.
- Confirmed the proposal includes platform role assignment, explicit scoped grant storage, role-scope matching and distinct platform vs tenant/project audit tables; documented the remaining grant, actor and audit controls.
- Did not execute SQL, create a database or migration, create backend projects, or modify frontend/application code.
- Updated the assessment to reflect the revised proposal. No SQL was executed and no database or migration was created. Stop here pending review and approval.


## Approved audit schema adjustment

The owner-approved MVP DDL removes only the composite foreign keys from `audit_events` to deferred `agent_runs` and sessions. The columns remain nullable, and the existing check requiring project_id when either is populated remains. No database-level existence/same-project validation is provided for these identifiers in this phase. The tenant FK, tenant/project FK, generic resource fields, correlation ID and separate platform audit table remain unchanged. The 46-table inventory remains classified as 12 required, 4 optional/conditional and 30 deferred.




## Q-12 policy baseline status

The owner approved the Q-12 baseline recorded in `outputs/q-12-audit-policy-decision-closure.md`. Audit policy approval does not make the DDL append-only or enforce retention, redaction, access filtering, legal holds or deletion. The 365-day configurable default remains provisional and subject to applicable legal/regulatory/contractual obligations. Q-11 protected-action event coverage remains disabled until its action inventory/rules are approved. This does not approve schema creation or change the 12/4/30 table classification.
