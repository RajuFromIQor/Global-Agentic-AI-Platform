# Q-04 RBAC Implementation Readiness

**Repository:** `C:\Users\ashmi\source\repos\Global-Agentic-AI-Platform`  
**Status:** Architecture safeguards partially approved; permission matrix and live-schema preflight remain outstanding. No implementation is authorized by this document.

## 1. Current verified baseline

Reviewed the Q-04 decision entry, RBAC architecture proposal, 28-key matrix proposal, Role Management implementation report, EF entities, DbContext mappings/seed definitions, migration files, snapshot and read APIs.

| Area | Existing capability | Q-04 gap / consequence |
|---|---|---|
| Roles | `roles` has ID, name, scope, description, unique name, and `(id,scope)` alternate key. Five stable seeded system roles are Platform Admin, Company Admin, Project Admin, Project Member and Viewer. | No custom roles are approved. No role owner/lifecycle fields exist. Preserve five IDs; no custom role implementation. |
| Membership assignments | Platform, tenant and project role assignment entities exist. Tenant/project role rows have scope checks and composite FKs to matching memberships and role scope. | Assignment primary keys do not preserve revoke/regrant history; assignment entities have assigned actor/time but no revoke actor/time. |
| Permission grants | `role_permission_grants` has permission key text, target scope, actor/time, revoke actor/time, revocation consistency check, tenant/project FKs and a scope lookup index. | No versioned permission-definition FK, explicit allow/deny effect, role-scope FK, or active-equivalent unique rule. Grant revocation is already representable; do not add a duplicate revocation table. |
| Audit | `audit_events` and `platform_audit_events` are separate and have generic actor/action/resource, outcome/decision, correlation and safe payload fields. | No new audit table is proposed. Final event mapping and transaction boundary need review; keep streams separate and append-only. |
| APIs/UI | Role catalogue and current-user access are read-only. Permission evaluation is reported unavailable; current role UI does not mutate grants/assignments. | Do not add mutation APIs, handlers, grants, or permission-driven controls before matrix and dependencies close. |
| Migrations | Two EF migrations are present: `20261218211807_InitialMvp` and `20261219081132_AddDevelopmentUserCredentials`, plus the model snapshot. | No Q-04 migration exists. The live PostgreSQL schema/history was not queried in this host: `psql` is unavailable and the known connection environment variables are absent. Do not infer that the live database matches the snapshot. |

The Development credentials migration is unrelated to Q-04 and must remain unchanged. No passwords, connection strings, credentials, grants, assignments or row data were inspected or exposed.

## 2. Recommended permission model

The owner-approved safeguards are recorded in the register. The concrete candidate keys and recommended role cells are in [`q-04-permission-key-matrix-proposal.md`](q-04-permission-key-matrix-proposal.md); **all 28 keys and every role cell remain NOT APPROVED**.

Recommended implementation interpretation after approval:

1. Permission definitions identify resource/action, compatible scope and version. Grants reference an exact definition version. Seed definitions only, never grants.
2. Keep role and grant checks scope-aware. Deny by default; no inheritance; explicit deny overrides applicable allow; same-scope allows combine. A resource deny defeats a broader project allow.
3. Require active user/membership and server-verified resource ownership. Check at API and service mutation boundaries. Do not rely on role-name conditionals or client-side hiding.
4. Do not cache effective permissions initially. Re-evaluate each request and recheck before sensitive commit/resumption.
5. Keep exactly five protected system roles; custom roles remain deferred. Do not widen Platform Admin into tenant/project data access.
6. Hold privileged/platform role grants and protected access changes until Q-11 specifies the action/approver lifecycle. Do not invent a two-person approval rule.

## 3. Migration plan summary

The detailed proposal is in §5 of [`q-04-rbac-architecture-proposal.md`](q-04-rbac-architecture-proposal.md). Minimum staged sequence:

1. **Live read-only preflight:** verify PostgreSQL version, actual schema/catalog, migration history, role IDs, memberships, grant/assignment rows, duplicate candidates, constraints and indexes; compare to EF model. Stop on drift or unknown rows. Use a tested backup/restore procedure before any later change.
2. **Definition catalogue:** add one versioned permission-definition table. Add grant definition-version and role-scope/effect columns nullable first; preserve the existing grant `permission_key`, targets, actor/revocation history and FKs.
3. **Verified backfill:** map only existing permission keys to exact approved definitions; map role scope from existing role rows. Unknown or incompatible grants block tightening and are not invented, rewritten, deleted or silently revoked.
4. **Assignment history:** add assignment ID and revoke actor/time to the three assignment tables, preserve every existing assignment as active with exact current role/member/scope and assigned actor/time, then add partial unique active-assignment rules. This is required only when assignment/revocation mutations are approved.
5. **Integrity/concurrency:** validate compatible scope and target checks; add role-scope and definition-version FKs, effect checks, one active allow/deny decision per role/key-version/full target tuple, and minimal query indexes. Replacing an allow with a deny is one atomic revoke-and-insert operation. Use transaction/row-lock or conflict handling plus unique constraints to prevent concurrent duplicate writes. Confirm PostgreSQL version and NULL-distinct index strategy first.
6. **Audit/cutover:** reuse the separated audit tables; use platform stream for platform operations and tenant/project stream for scoped operations. Map target role/grant/assignment, actor, scope, action, outcome and correlation into existing fields/payload without secrets. Coordinate mutation/audit transactionally. Keep read APIs compatible; enable reads before any separately approved mutation path.

Rollback must preserve existing roles, assignments, grants and audit history. Before history-bearing mutations, revert only additive structures that contain no data; after history exists, use forward correction rather than dropping history or deleting rows. Verify each stage via schema catalog, EF migration history, row counts, constraints/index definitions and cross-scope tests on a disposable database.

### Avoiding unnecessary schema

- No second audit table: current streams already separate platform and tenant/project events.
- No permission-grant revocation table/columns: grants already have `revoked_at` and `revoked_by_user_id` with a pairing check.
- No polymorphic resource table: retain generic resource references and verify ownership in the service layer.
- No custom-role owner fields in the initial five-system-role scope: custom roles are deferred. Reopen owner-scope/lifecycle columns only if that feature is separately approved and needed.
- No grant seed rows. Role definitions alone do not establish effective permission.

## 4. Exact owner decision checklist

These are the remaining choices that genuinely need owner direction. Recommended defaults are conservative and do not constitute approval.

| Owner decision required | Recommended default | Impact |
|---|---|---|
| Approve/amend the 28-key matrix and every role cell, including Company Admin project creation, Viewer read set, Project Member operations, role/grant administration and audit visibility | Approve only minimum keys needed for the initial management workflow; keep unresolved cells no-grant/default-deny | Determines API policies, data exposure, UI controls and exact grant-definition seed catalog |
| Define Company Admin project-creation authority | No grant until explicitly decided; if enabled, tenant-scoped create only and no automatic project membership or resource access | Determines tenant API and project-onboarding boundary |
| Define audit visibility by role and scope | No audit permission by default; explicit stream-scoped grants only | Protects platform and customer audit data; Q-12 stream separation remains |
| Approve exact first Company Admin bootstrap procedure | Dedicated customer-verified tenant-specific request: verify tenant owner/authorized representative through an owner-approved evidence source; independent authorized reviewer confirms evidence; bind decision to one tenant and one initial user; grant only Company Admin in that tenant; record decision and evidence reference in tenant audit; no project access; reject/hold if evidence is incomplete. Do not use general Platform Admin access. | Requires an approved identity/evidence source, reviewer authority and audit procedure. Bootstrap stays blocked until those details and Q-11 treatment are approved. |
Q-11 still owns protected action inventory, approver eligibility, expiry and resumption rules. Q-15 still owns named reviewers/sign-off evidence. Neither is resolved by Q-04 or this readiness assessment.

**Technical gate (not a new owner policy decision):** before DDL, complete the live read-only inventory and have the staged migration plan reviewed by the eventual database/security reviewers named through Q-15. Preserve all IDs/rows and use verified-only backfill. No schema work starts from this assessment alone.

## 5. Shortest implementation sequence after approval

1. Obtain the matrix, Company Admin project-create/audit, and bootstrap decisions; close Q-11/Q-15 impacts.
2. Run live read-only schema/history preflight and review the staged migration against actual data and PostgreSQL version.
3. Implement the additive EF model/migration and verify it on a disposable database, preserving existing IDs and rows; no grants seeded.
4. Implement read-only permission-definition/effective-access contracts, then focused security tests for cross-company/project, self-grant, viewer write, default deny, resource deny, revocation and audit-stream isolation.
5. Only after tests and explicit mutation authority approval, implement audited assignment/grant operations and then permission-aware UI controls using the existing vGPT design.

This does not bypass the Phase 1–2 gate and does not authorize Phase 3.

## 6. Verification and change boundary

- Documentation consistency check: passed. Q-04 register says the seven architecture safeguards are approved, matrix cells remain unapproved, bootstrap procedure/Q-11/Q-15 remain open, and the migration plan is a prerequisite.
- The matrix includes 28 candidate keys with an explicit NOT APPROVED status in all five role cells.
- Live PostgreSQL schema/history verification: **not run** (no `psql` binary and no connection configuration present in this execution host). The plan is based on the EF model, migration definitions and snapshot only.
- Application build/tests: **not run**; no code changed.
- Database/migration/grant/assignment changes: **none**.
- Authentication/session/UI changes: **none**.
- Git operations: **none**.

## 7. Implementation update — 2026-12-22

The owner has now directed implementation work from the existing least-privilege proposal. The source model adds a versioned definition catalog and a current-state default-deny evaluator, and the API/UI expose authenticated read-only catalog/effective-access views. This does not approve the individual role cells and does not insert grants or assignments. The live database preflight found the expected two migrations, five stable roles, zero role-permission grants and zero platform/tenant/project role assignments. The implementation/build/migration status is recorded in `q-04-rbac-master-implementation-report.md`.
