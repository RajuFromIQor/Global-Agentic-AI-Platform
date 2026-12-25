# Q-04 — Real RBAC Permission Architecture Proposal

**Status:** Partially owner-approved on 2026-12-21. The permission-catalogue approach, scope/evaluation safeguards, delegation limits, initial system-role model, additive database architecture in principle, no-cache approach, and first-company-admin bootstrap boundary are approved as recorded in §12. The concrete role/permission matrix, exact bootstrap verification/approval procedure, Q-11 protected-action rules, Q-15 named reviewers, and implementation remain unresolved. This proposal does not authorize implementation.

## 1. Existing implementation and constraints

The existing MVP model already contains `roles`, `platform_role_assignments`, `tenant_membership_roles`, `project_membership_roles`, and `role_permission_grants`. Tenant and project role assignments are tied to the corresponding memberships with composite scope constraints. The grant entity can name a permission key and platform, tenant, project, or resource scope and records grant/revocation actors and times. Five system roles exist with stable IDs. The grant catalog is not populated with default role grants.

Current gaps: permission keys have no catalog/FK; role ownership and system/custom lifecycle are not represented; role grants do not carry an explicit role scope FK; assignment rows cannot retain revoke history and re-assignment for the same composite key; no active-grant uniqueness rule is defined; and no effective permission evaluator/policy handler is present. Current role/access read endpoints and Administration UI are read-only and do not enforce a permission matrix. Authentication policies establish identity but do not implement resource/action authorization.

The recommendation preserves the approved five roles, no automatic membership or grant behavior, the approved separation of platform versus tenant/project audits, and the principle that UI visibility is advisory. It does not add role names.

## 2. Recommended authorization model

### 2.1 Permission catalog and keys

Use stable resource/action keys such as `company.members.read`, `project.settings.update`, and `role.grants.manage`. Each definition should state scope (`platform`, `tenant`, `project`, or explicitly resource-bound), risk level, whether human approval is required, and which scopes/roles it may be assigned to. Keys are policy identifiers, not user-provided expressions.

Recommendation: maintain a versioned, reviewable permission catalog in the database, seeded only with definitions (not grants), and enforce key references from role grants. The application remains the authority for the meaning of each key. Unknown, disabled, or incompatible keys fail closed. A code-only catalog avoids a schema table but is harder to inspect/manage consistently and cannot enforce referential integrity. A DB catalog requires a reviewed additive migration and coordinated catalog versioning.

### 2.2 Scopes and effective access

Every authorization request resolves the authenticated user, active account state, requested tenant/project/resource, and active memberships from trusted server-side data. Client-supplied IDs select a target but never establish authority.

- Platform permissions authorize platform operations only. They do not imply access to tenant or project data.
- Tenant permissions apply only to the matching tenant and tenant membership. They do not imply membership in or access to every project.
- Project permissions apply only to the exact project and require an active project membership plus its valid tenant context.
- Resource permissions apply only after the backend verifies that the resource belongs to the requested tenant/project. A resource-level denial can narrow project-level access; a resource grant never escapes its parent project or tenant.
- Membership is a prerequisite, not a grant of every action. Multiple roles at the same exact scope combine their allowed actions; all scope checks still apply.
- Do not use role inheritance. In particular, platform-to-tenant, tenant-to-project, and project-to-resource access never inherit implicitly. This is easier to reason about across company boundaries and prevents accidental privilege propagation.
- Default is deny. Explicit deny is approved and overrides applicable allows, including a resource deny over a broader project allow. Multiple allows combine only at the exact same scope. No matching valid allow, invalid scope, inactive membership, unknown or disabled key, stale ownership, or unresolved target means deny.

These scope and conflict rules were approved by the owner on 2026-12-21. Concrete permission keys and matrix cells remain unapproved.

### 2.3 API and service enforcement

Use ASP.NET Core policy/handler checks keyed by permission and resource scope, backed by a central authorization service. Avoid role-name comparisons as the primary authorization mechanism. Endpoint policies establish the required action; the handler loads the authoritative scope and membership; the application service repeats the authorization check at the mutation boundary for sensitive operations. Database constraints provide integrity, not authorization.

Responses should be 401 when no valid authenticated identity exists and 403 for an authenticated but unauthorized request. Avoid leaking whether another tenant's resource exists. Apply authorization before returning resource data and again immediately before sensitive writes or protected-action resumption.

### 2.4 Caching and active sessions

Recommendation for the initial implementation: do not cache effective permissions. Resolve them from current membership, assignment, and grant state for each request. Session cookies/tokens carry identity/session material only, not a long-lived permission snapshot. A role/grant/membership revocation therefore affects the next authorization evaluation without requiring re-login. Recheck at transaction/commit or resume boundaries for protected or externally consequential actions.

The initial no-cache/current-state evaluation rule was approved on 2026-12-21. Any future cache requires a separate decision and a distributed invalidation design with permission-version invalidation, bounded fail-closed behavior, and cross-instance tests. Local per-process caches are not suitable for revocation-sensitive authorization.

## 3. Proposed role and delegation rules

| Existing role | Permitted assignment scope | Proposed responsibility envelope (permission keys still require approval) | Explicit boundary |
|---|---|---|---|
| Platform Admin | Platform only | Platform configuration and platform-level tenant administration actions explicitly listed in the approved catalog | No automatic tenant/project data access; no implicit company or project role |
| Company Admin | A tenant where the user has active membership | Company profile and company membership administration for that tenant | No access to another tenant; no automatic access to projects or project resources |
| Project Admin | Exact project with active project membership | Administration of that project and its project membership, only for approved keys | No authority over another project or company-level/platform operations |
| Project Member | Exact project with active project membership | Approved operational actions in that project | Cannot manage roles/grants unless an independently approved key explicitly permits it |
| Viewer | Exact approved read scope and required membership | Read-only actions explicitly listed in the matrix | No create/update/delete, execution, approval, role or grant mutation |

Do not seed any permission grants from these descriptive role names. The exact read set and operational actions remain owner decisions.

Owner-approved for the initial implementation: retain exactly the five existing system roles, preserve their stable IDs, and protect them from deletion, renaming, and scope changes. Custom tenant/project roles are deferred. No additional baseline roles are proposed.

Role creation/update/deactivation should be audited. Prefer deactivation over deletion. System roles cannot be deactivated. A custom role with active assignments or grants cannot be deleted; deactivation blocks new assignments and makes existing assignments ineffective only under an explicitly approved transition rule. Re-enable must require authorization and audit.

Grant/revoke and assignment/revoke rules:

1. Require an active authenticated actor with an explicit permission to perform that operation at the exact target scope.
2. The actor may assign only permissions and roles within an approved grantable ceiling no greater than their own authority; never permit self-grant or self-elevation.
3. Tenant admins can act only on users who are active members of that tenant. Project admins can act only on members of that exact project. Parent membership never creates child membership.
4. Platform role assignment is separate and platform-scoped. Platform Admin must not gain customer data access from platform administration.
5. Reject cross-tenant/project role or grant references even if IDs are supplied directly. Check current membership and resource ownership server-side.
6. Treat protected/high-risk assignment changes as protected actions under Q-11 once its eligible approvers and exact action set are decided. Until then, do not invent an approval workflow or implement those operations.

The owner approved the boundary for first Company Admin bootstrap on 2026-12-21: no general-purpose Platform Admin shortcut; use a dedicated, verified, tenant-specific process; require evidence that the target is the tenant owner or an authorized customer representative; confer Company Admin authority only within that tenant; and never grant project-data access automatically. The precise evidence standard, actor, approval sequence, recovery path, and audit procedure remain open and bootstrap implementation is blocked until documented and approved. Do not infer that Platform Admin may perform the bootstrap.

## 4. Permission matrix proposal

The matrix below is a responsibility proposal, not executable grants. Every entry is **NOT APPROVED** until the owner approves the concrete permission-key matrix in `outputs/q-04-permission-key-matrix-proposal.md`.

| Scope/action group | Platform Admin | Company Admin | Project Admin | Project Member | Viewer |
|---|---|---|---|---|---|
| Platform configuration and platform audit | Candidate, platform scope only | None | None | None | None |
| Tenant profile and tenant membership administration | Candidate only for platform tenant administration; no tenant data by implication | Candidate for own tenant | None | None | Read only only if explicitly approved |
| Project metadata/settings and project membership | No implicit project access | No implicit project access; project creation authority is unresolved | Candidate for exact project | None | Read only if explicitly approved |
| Project operational resource reads | No implicit access | No implicit access | Candidate for exact project | Candidate for exact project | Candidate read-only set |
| Project operational writes/execution | No implicit access | No implicit access | Candidate for exact project | Candidate for approved actions only | None |
| Role/permission catalog and grant mutation | Platform catalog only if approved; no customer project data | Candidate only in own tenant and within own grant ceiling | Candidate only in exact project and within own grant ceiling | None | None |
| Protected actions / approvals | Only exact approved platform actions | Only exact tenant actions if approved | Only exact project actions if approved | None unless expressly approved | None |
| Audit access | Platform audit stream only | Own tenant/project streams only as separately authorized | Exact project stream only | None unless approved | Read-only audit only if approved |

The owner approved the catalog architecture and scope/evaluation safeguards, but not any effective matrix cell. Project creation, project operational writes, membership management, audit visibility, and exact protected-action approver eligibility still require decisions. Bootstrap boundary is approved, but its precise procedure remains open. This proposal does not infer permissions from the role names.

## 5. Database and migration specification (proposal only)

### Reusable tables/entities

The current EF model and discovered migration history are the schema evidence available for this review. They define `roles`, `platform_role_assignments`, `tenant_membership_roles`, `project_membership_roles`, `role_permission_grants`, memberships, `users`, `tenants`, `projects`, `audit_events`, and `platform_audit_events`. The five seeded role IDs are stable in the model. Tenant/project membership-role tables already have composite foreign keys to the membership and `(role_id, role_scope)`; preserve them. `role_permission_grants` already has a grant ID, permission-key text, target scope/shape, grant/revoke actor and timestamp fields, role/tenant/project FKs, a revocation-pair check and a scope index. It does not have a permission-definition/version FK, explicit effect, role-scope FK, or active-grant uniqueness. Role-assignment tables have composite `(membership_id, role_id)` (or `(user_id, role_id)`) primary keys, assignment actor/time, and no revoke/history fields. Audit tables already separate platform from tenant/project events and include actor/action/resource, outcome/decision, correlation, safe payload, and indexes.

The two EF Core migrations present in the repository are `20261218211807_InitialMvp` and `20261219081132_AddDevelopmentUserCredentials`, plus the latest model snapshot. A live PostgreSQL schema and migration-history query was not possible in this execution host: `psql` is unavailable and the known `VGPT_DB_USER`, `VGPT_DB_PASSWORD`, and `ConnectionStrings__Vgpt` environment settings are absent. Therefore the migration plan must begin with a live read-only schema/history comparison; this proposal does not assert that the deployed database matches the model. The development-credential migration is outside Q-04 and must be preserved.

### Approved-in-principle schema delta and staged plan

The owner approved the additive architecture in principle, but this is not permission to modify DDL or create/apply migrations. Keep the delta minimal:

1. **Versioned permission definitions — required.** Add one table keyed uniquely by `(permission_key, version)`, with resource/action identity, compatible scope, enabled/retired state, description and version metadata. Keep application-owned policy semantics explicit. Add `permission_version` to grants and FK `(permission_key, permission_version)` to the definition. Do not duplicate definitions in another catalogue table. Seed definitions only, no grants.
2. **Grant scope/effect — required.** Add a constrained allow/deny `effect` to `role_permission_grants`; add `role_scope` and composite FK `(role_id, role_scope)` to `roles(Id, Scope)`. Keep existing `scope_type`, tenant/project/resource target, grant/revoke actor/time and project/tenant FKs. Add constraints that role scope and permission-compatible scope match, and that target shape is valid. Since resource IDs are polymorphic, verify resource ownership in the service; do not invent a generic resource table.
3. **Grant active uniqueness — required.** After a read-only duplicate audit, add a partial unique index for one active decision per role, permission/version and full target scope; the active row’s effect is the decision value, so an allow and deny for the identical tuple cannot coexist. Replacing allow with deny must revoke and insert atomically. Confirm PostgreSQL version and null semantics first: use `NULLS NOT DISTINCT` only if supported by the deployment baseline, or an equivalent normalized key strategy. Pair with a transaction and role-row lock/unique-violation handling so concurrent duplicate requests cannot create competing decisions. Preserve current revoked rows and do not reactivate them implicitly.
4. **Assignment history — required if assignment/revocation APIs are enabled.** Add a stable assignment identifier and nullable revoke actor/time to each of the three assignment tables. Replace the current composite PK with a history-capable PK while retaining FK/check constraints; add a partial unique index that allows only one active equivalent assignment. Backfill existing assignments as active, preserving IDs only where current rows have them (otherwise preserve the exact role/member relationships and original assigned actor/time). Do not infer missing actors or add assignments. This change is needed to retain a revoke then later regrant history.
5. **Role ownership/lifecycle — minimum now, avoid redundant fields.** Custom tenant/project roles are deferred and the five system roles are all fixed. Preserve the existing five rows/IDs and enforce their immutable scope/name and non-deletable status in future role-management service logic. Do not add an owner-scope table or custom-role columns solely for a deferred feature. If later owner approval reopens custom roles, add tenant/project ownership and lifecycle state in a separate, reviewed extension; any system/custom discriminator must have a concrete use and a verified backfill. This is the least additive interpretation of the approved role ownership/lifecycle architecture under the current five-role scope.
6. **Indexes and FKs — required.** Preserve existing membership composite FKs and their tenant/project role-scope checks. Keep or revise existing grant role/tenant/project FKs, adding role-scope and permission-version FKs. Add indexes for active assignment lookup by user and scope; active grant lookup by role/scope/key/version/target; and history by target and revoke/assign time. Verify query plans before adding redundant indexes. For PostgreSQL partial unique indexes, verify migration generation and catalog state on the actual supported server.
7. **Audit — reuse existing tables; no new audit table proposed.** Use `platform_audit_events` for platform role/catalog/grant operations and `audit_events` for tenant/project assignments/grants. Existing generic resource/action/actor/decision/outcome/correlation/safe-payload fields are sufficient for role/grant IDs and permission keys without secrets, subject to a field mapping review. Write audit and mutation atomically where practical through the controlled audit service. Preserve append-only restrictions and stream isolation. Add a column/table only if the final mapping proves a required audit attribute cannot be represented.

#### Migration sequence (proposal)

**Stage 0 — read-only preflight:** connect to the intended database using the approved secret source; capture PostgreSQL version, table/column/constraint/index inventory, `__EFMigrationsHistory`, actual role rows, all grant rows/revocation state, all three assignment sets, duplicate candidate keys, FK integrity, and row counts. Compare to EF model/snapshot and the two discovered migrations. Back up and test restore using the established operational process. Stop on drift or unknown data; do not repair in place.

**Stage 1 — additive definitions:** create permission definitions and constraints; seed only reviewed, stable key definitions with explicit versions. Add nullable permission version and role scope/effect columns to grants. Do not create role grants. Validate definition uniqueness and scope compatibility before any backfill.

**Stage 2 — verified grant backfill:** inventory existing grant keys and scopes. Backfill a definition/version link only when an existing key maps exactly to an approved catalogue definition and scope. Unknown, ambiguous or incompatible rows stay untouched and block constraint tightening; never invent or translate a grant. Backfill role scope only from the referenced `roles` row. Validate existing grant and revocation actor/time pairing.

**Stage 3 — assignment history:** add assignment IDs and revoke fields as nullable; copy every current assignment as active with exact member/user, role, scope, assigned timestamp and actor values. Check duplicate-active candidates, membership status, role scope and tenant/project FKs. Add active uniqueness and then constraints/required fields only after all rows pass. No membership/role assignments are created or deleted.

**Stage 4 — integrity and concurrency:** add/validate composite role-scope and permission-version FKs, compatible-scope/shape checks, effect check, partial unique active-grant and active-assignment indexes, and supporting lookup/history indexes. Use transactional mutation with row locking or conflict handling and unique constraints as the final race-safe guard.

**Stage 5 — application cutover (future approval required):** deploy read-compatible code, then enable permission reads/evaluation, and only later mutation endpoints after matrix/Q-11 decisions and security tests. Keep grants empty until explicit matrix grants are separately approved and supplied through an audited controlled path. Verify deny behavior before enabling any UI controls.

**Verification and rollback:** after each stage compare schema catalog, EF migration history, model snapshot, constraints/index definitions, row counts and hashes/selected immutable row data; run migration and cross-scope tests against a disposable database cloned from representative schema/data. Do not run against the production or only development database first. A transactional migration may be rolled back only before data-bearing new history is written. Once role/grant/assignment history exists, prefer a forward correction; do not drop history tables/columns or delete existing assignments/grants on rollback. Keep previous read APIs compatible through the cutover window.

The owner approved this additive database architecture in principle on 2026-12-21, subject to review of this staged plan and actual live-schema preflight. This is not authorization to edit DDL, entities, migrations, or the database in this task. There are no new tables/migrations in this task. Preserve existing records and stable IDs; backfill only from verified relationships; never invent assignments or grants.

### Migration/backward compatibility and rollback

No migration has been authored or run. The migration sequence above is proposed only and cannot be finalized until the actual database inventory and PostgreSQL version are verified, the owner reviews the staged plan, and the permission-key matrix is approved.

## 6. API specification (proposal only)

All endpoints require authenticated API identity and server-side scope authorization. Mutation requests also require the existing BFF/session and CSRF controls when called from the browser. Endpoint names are illustrative; no API contract is approved by this proposal.

- `GET /api/permissions` — authorized catalog filtered to permitted scope; no grants exposed outside caller's management authority.
- `GET /api/roles` and `GET /api/roles/{roleId}` — role catalogue/details with owner scope and active state.
- `POST /api/roles`, `PATCH /api/roles/{roleId}`, `POST /api/roles/{roleId}/deactivate` — custom-role lifecycle only if approved; system-role mutation guarded.
- `GET /api/roles/{roleId}/grants` — current and optionally historical grants at authorized scope.
- `POST /api/roles/{roleId}/grants` and `DELETE /api/roles/{roleId}/grants/{grantId}` — grant/revoke with scope and authority checks; revoke is recorded, not erased.
- `GET /api/tenants/{tenantId}/members/{userId}/roles`, corresponding `POST` and revoke endpoint — company-role assignment constrained to that tenant membership.
- `GET /api/projects/{projectId}/members/{userId}/roles`, corresponding `POST` and revoke endpoint — project-role assignment constrained to that project membership and tenant.
- `GET /api/access/me?tenantId=…&projectId=…` — backend-computed capabilities for the current user in one validated context; response is a UI hint, never a substitute for endpoint checks.

Use idempotency for mutations where retry can duplicate an operation. Return generic not-found/forbidden behavior that does not disclose cross-scope resource existence. Keep current read-only routes backward compatible during any later API implementation.

## 7. Security scenarios and verification status

No scenario below was executed in this architecture-preparation task. They are required acceptance tests after owner approval and implementation.

| Scenario | Expected result | Status |
|---|---|---|
| Company Admin from tenant A administers tenant B | Deny (403 or non-disclosing 404) | Planned; not run |
| Project Admin for project P1 administers P2 | Deny | Planned; not run |
| Project Member assigns self an admin role/grant | Deny and audit | Planned; not run |
| Viewer attempts write, execution, approval or grant mutation | Deny | Planned; not run |
| Platform-level operation without platform-scoped authority | Deny | Planned; not run |
| Platform Admin reads customer project data based only on platform role | Deny | Planned; not run |
| Actor assigns permission above own grantable ceiling | Deny and audit | Planned; not run |
| Revoked membership/role/grant followed by a request | Deny on next evaluation | Planned; not run |
| Unknown permission key or invalid scope supplied | Deny; no partial mutation | Planned; not run |
| Unauthenticated request to protected API | 401 | Planned; not run |
| Authenticated but unauthorized request | 403/non-disclosing 404 | Planned; not run |
| Cross-tenant/project FK mismatch | Database constraint rejects write | Planned; not run |
| Protected action without valid human approval | Deny; Q-11-specific test | Blocked by Q-11 details; not run |

## 8. Independent open decisions and dependencies

- **Q-11:** exact protected actions, eligible approvers, expiry, and resume-time checks. The approved human-approval principle remains. Privileged/platform grants and protected access changes remain blocked until Q-11 defines applicable actions and eligible approvers; no two-person workflow is assumed.
- **Q-12:** approved audit baseline exists, but legal/contractual retention interpretation and implementation details remain open. RBAC mutation and access audit must respect separate platform versus tenant/project streams.
- **Q-15:** named decision owners/reviewers and sign-off evidence remain open.
- **ARCH-01 / ARCH-02:** approved tenant/project boundary and isolated execution model are preserved.
- **Q-03 / AUTH-01:** approved identity directions are preserved; identity provider configuration is not changed.
- **Q-09:** workflow authoring format remains unresolved; it affects resource/action catalog coverage but not the core membership/scope rule.
- **ARCH-03 / ARCH-04 / ARCH-05 / ARCH-06 / ARCH-08:** previously approved decisions remain unchanged. Their lifecycle, configuration, orchestration and delivery authority safeguards apply when actions are protected or run in Layer C.

## 9. Remaining owner decisions required

The following approved decisions are not being reopened: versioned database-backed permission definitions (definitions only seeded); no cross-scope inheritance/default deny/explicit deny-wins; no self-grant and scope/authority ceilings; exactly five protected system roles with custom roles deferred; additive schema architecture in principle subject to a staged reviewed migration plan; no permission cache initially; and the dedicated verified tenant-specific bootstrap boundary. The following details remain for explicit owner decision:

1. The concrete permission keys and all matrix cells for the five roles, especially Company Admin project creation, Viewer read permissions, Project Member operational permissions, audit access by role/scope, and eligible administrators for each role/grant operation. Each entry in the separate matrix file is **NOT APPROVED**.
2. The exact tenant-bootstrap evidence standard, authorized initiating actor, review/approval steps, exceptional recovery, and audit details. The target tenant and Company Admin-only authority boundary are already approved; no general Platform Admin shortcut and no automatic project-data access are allowed.
3. Exact Q-11 protected actions, eligible approvers, approval lifecycle/expiry, and resume-time checks. Privileged/platform grants and protected access changes remain blocked pending Q-11. Do not assume two-person approval.
4. Q-15 named reviewers/decision owners and sign-off evidence.

Separately, before DDL or migration work, the staged plan in §5 must be reviewed against a read-only live-schema inventory by the database/security reviewers established through Q-15. This is an implementation prerequisite, not an additional permission-matrix decision.

Until the remaining decisions are resolved, do not add permission grants, mutation APIs, schema changes, migrations, or role-based UI controls that imply unapproved capabilities. The existing read-only role/access catalogue remains a catalogue only.

## 10. Build verification blocker

The previously captured backend build failure reported MSBuild `MSB3191` while creating `backend\\bin\\Debug\\net10.0` and `backend\\obj\\Debug\\net10.0`, and `MSB4018`/`UnauthorizedAccessException` from `WriteLinesToFile` for the intermediate output. In the inspected repository state, the `backend\\obj`, `backend\\bin`, and both target directories were absent. No `Directory.Build.props`, `Directory.Build.targets`, `global.json`, or base output-path override was found. The current inspection environment reports .NET SDK 11.0.101/MSBuild 18.12.4; the earlier failure log came from SDK 10.0.405.

This environment cannot write the backend build outputs under the current filesystem sandbox. The evidence does not establish a Windows NTFS ACL defect, locked file, or application build defect. No broad ACL change, deletion, output-path rewrite, or build workaround was made. Backend build verification is therefore **not run in this task**. Re-run the existing solution build from the normal Windows developer shell under the repository owner’s normal identity; if it still fails, inspect the full exception and effective ACL in that shell before changing anything. Do not delete output/data directories or grant broad access.

## 11. Change and verification summary

- Q-04 is partially owner-approved as detailed in §12; the concrete permission matrix and remaining dependent decisions are pending.
- No application code, tests, configuration, database objects, DDL, migrations, data, permissions, or grants were changed.
- No backend build or RBAC security scenario was claimed as passed.
- No Git operations were performed.

## 12. Owner-authorized Q-04 decisions recorded on 2026-12-21

1. **Permission catalogue:** Use a database-backed, versioned permission-definition catalogue. Keys represent resource/action operations with explicit compatible scopes. Unknown, disabled, or scope-incompatible keys fail closed. Seed definitions only; seed no role grants.
2. **Scope/evaluation:** No inheritance across platform, tenant, project, or resource scopes. Default deny. Explicit deny is supported and overrides applicable allows. Allows combine only at the exact same scope. A resource-level deny overrides a broader project-level allow. Active membership and resource ownership remain mandatory server-side checks.
3. **Delegation:** No self-grant or self-elevation. Administrators act only at their exact authorized scope and cannot grant beyond their approved authority ceiling. Privileged/platform grants and protected access changes remain blocked until Q-11 defines protected actions and eligible approvers. No two-person approval workflow is assumed.
4. **Roles:** Exactly the existing five system roles are in the initial role model. Preserve stable IDs; protect system roles from deletion, renaming, and scope changes. Custom tenant/project roles are deferred.
5. **Database architecture:** Additive architecture is approved in principle for permission definitions, role ownership/lifecycle, scoped grant integrity, allow/deny effect, active-grant uniqueness, assignment revocation history, and required indexes. Preserve records and IDs; backfill only from verified relationships; never invent grants or assignments. A reviewed staged migration plan is required before DDL/migration work.
6. **Caching:** No effective-permission cache initially. Evaluate current memberships, assignments, and grants on each request, with checks at sensitive commit and resumption boundaries. Any future cache needs a separate decision.
7. **First Company Admin bootstrap:** No general-purpose Platform Admin shortcut. Use a dedicated, verified, tenant-specific process; require evidence that the target is the tenant owner or authorized customer representative; grant Company Admin authority only inside that tenant; never grant project-data access automatically. Implementation remains blocked until the precise authorization and approval procedure is documented and approved.

The exact permission matrix, Company Admin project-creation authority, Viewer read set, Project Member operations, audit visibility, bootstrap procedure, Q-11/Q-15 details, and staged migration plan remain unresolved. These decisions do not approve any role grants, role assignments, APIs, schema changes, migrations, or UI capabilities.
