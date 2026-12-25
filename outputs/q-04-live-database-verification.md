# Q-04 Live Database Verification

**Repository:** `C:\Users\ashmi\source\repos\Global-Agentic-AI-Platform`  
**Result:** Live PostgreSQL verification blocked by the execution environment. EF model/migration facts were reviewed; no live-schema match is claimed.

## Connection configuration and attempt

- API project `backend/src/Vgpt.Api/Vgpt.Api.csproj` has a `UserSecretsId`. Development configuration resolves `ConnectionStrings:Vgpt`; `Program.cs` falls back to the existing `VGPT_DB_*` environment configuration when required.
- The User Secrets file for that project ID exists and contains `ConnectionStrings:Vgpt`. The connection target was read into process memory and only non-secret fields were reported: host `127.0.0.1`, port `5432`, database `vgpt_dev`. Username/password values were not displayed.
- `psql` is installed at `C:\Program Files\PostgreSQL\19\bin\psql.exe`.
- A read-only PostgreSQL metadata inventory was attempted using `BEGIN TRANSACTION READ ONLY` and catalog queries. It failed before authentication:

```text
psql: error: connection to server at "127.0.0.1", port 5432 failed: Permission denied (0x0000271D/10013)
Is the server running on that host and accepting TCP/IP connections?
```

`psql` exit code: `2`.

This is a host/loopback execution permission restriction in the current environment, not evidence of invalid PostgreSQL credentials or a database schema problem. The exact missing prerequisite is a normal Windows execution context that permits this process to connect to `127.0.0.1:5432` with the existing Development User Secrets configuration. No secrets were printed, changed, or copied.

## EF Core model and migration evidence

The repository contains two EF Core migrations and the model snapshot:

1. `20261218211807_InitialMvp`
2. `20261219081132_AddDevelopmentUserCredentials`
3. `VgptDbContextModelSnapshot.cs`

The live `__EFMigrationsHistory` was not readable, so applied/pending state is **unknown**.

Verified from `VgptDbContext` and the initial migration:

- `roles` stores ID/name/scope/description, checks role scope, has a unique name and an `(id, scope)` alternate key. The five known role seeds have stable IDs. No role-owner, custom-role, or lifecycle status columns exist.
- `tenant_membership_roles`, `project_membership_roles`, and `platform_role_assignments` have assignment actor/time fields, scoped role FKs/checks, and composite current-row primary keys. They have no assignment revocation/history fields.
- `role_permission_grants` already stores `permission_key`, scope and target fields, grant/revocation actors and timestamps, a grant-revocation pairing check, tenant/project FKs, and a scope index. It has no versioned permission-definition FK, explicit allow/deny effect, role-scope FK, or active-equivalent uniqueness constraint.
- Existing `audit_events` and `platform_audit_events` are separate. Their model includes actor/action/resource, decision/outcome, correlation and safe-payload fields plus time/scope indexes. No additional audit table is required by the current proposal.
- The repository’s role/access APIs are read-only. They expose a role catalogue and current-user assignments; they do not implement effective permission evaluation or role/grant mutations.

These are model/migration facts, not a description of the live PostgreSQL catalog. Actual tables, columns, constraints, indexes, role rows, grants, assignments, row counts and migration history could not be checked.

## Proposed migration plan validation

The proposed stages are consistent with the EF model at the design level, with the following live-data gates still open:

1. **Preflight required:** inventory actual schema/version/history and compare to the snapshot. Stop on drift. The current error prevented this first stage.
2. **Definitions:** one versioned permission-definition table and a grant definition-version FK are genuinely absent from the model. Seed reviewed definitions only; seed no grants.
3. **Grant integrity:** retain existing grant/revocation fields. Add role-scope/version/effect constraints and one-active-decision uniqueness only after checking existing rows for unknown keys, incompatible scopes and duplicates. Existing grants must not be inferred or silently altered.
4. **Assignment history:** new revocation history is needed only before approved assignment/revocation APIs. Preserve current memberships and assignments as active, including existing actor/time values. No backfill result can be validated until live rows are inspected.
5. **Role lifecycle:** custom roles remain deferred. The five seeded roles can remain immutable without adding owner-scope columns now. Do not add custom-role ownership/lifecycle schema unless that feature is separately reopened and approved.
6. **Indexes/concurrency:** current scope/lookup indexes and FKs must be catalog-compared first. Add only missing indexes. Unique partial indexes and PostgreSQL NULL handling must be checked against the actual server version. Enforce uniqueness with a database constraint and transactional conflict handling; do not rely only on application checks.
7. **Audit:** reuse the existing separated audit streams and generic fields. Confirm the exact event-to-field mapping and atomicity in the later implementation design. No live event schema or append-only permissions were tested here.
8. **Rollback/verification:** preserve all stable role IDs and existing rows. Use verified-only backfill; never manufacture assignments/grants. Validate every stage on a disposable database and compare schema catalogs, migration history, row counts and constraints. Once history-bearing assignment/grant data is written, use forward correction rather than dropping or clearing it.

Because live data and migration history were unavailable, there is no verified backfill mapping, duplicate assessment, rollback rehearsal, or live EF-to-database difference list. These are required before the migration plan can be considered implementation-ready.

## Exact blocker and next action

Run the read-only inventory from the normal Windows host/session where PostgreSQL loopback access is permitted and the API project’s existing User Secrets are available. Do not change connection settings or permissions to work around this sandbox restriction. Capture actual schema/history and row-level summaries (without password hashes or secrets), compare against the EF model/snapshot, then finalize the migration preflight and backfill decisions. No DDL or migration should be prepared against assumed live state.

## Changes and validation

- Created this report only.
- No source code, configuration, User Secrets, database data/schema, migration, seed data, grant, assignment, or role was changed.
- The connection attempt used read-only metadata queries and did not reach PostgreSQL.
- No build or application tests were run.
- No Git operations were run.

## Follow-up verification — 2026-12-22

The earlier `Permission denied (10013)` result above describes the restricted execution context used for that attempt. A subsequent connection from the normal local Windows Development context succeeded using the existing User Secrets, without displaying or changing secret values. Before migration, the live history contained the two known applied migrations, and read-only checks confirmed five role records, zero grants, zero platform/tenant/project role assignments, 18 users and 17 Development credential records. No identity/password-hash values were inspected.

After review, the approved additive Q-04 schema migration `20261221213405_AddQ04PermissionDefinitionsAndGrantScoping` was applied. Read-only post-migration checks confirmed all three migration IDs in `__EFMigrationsHistory`, 28 rows in `permission_definitions`, zero enabled definitions requiring human approval, zero role-permission grant rows, five role rows, and the same 18/17 user and Development-credential row counts. No role, membership or assignment was created. The new grant foreign keys, check/not-null constraints, definition index, scope index and active-target unique index were present. The migration therefore has moved from proposed to applied; all live counts above are actual verified values.

Build/test evidence after implementation: full solution built with Visual Studio MSBuild (exit 0); Unit 6/6, Security 8/8, and the focused API/BFF unauthenticated endpoint integration filter 9/9 passed. The full IntegrationTests assembly remains failed (25 passed, 7 failed, 0 skipped, exit 1), including Production-host authentication configuration setup, session/logout, and tampered-session-cookie assertions. Those failures are unresolved and are not attributed to the Q-04 migration.

The application role-grant matrix remains unapproved at the exact role-cell level; no grants are seeded. The first Company Admin bootstrap, Q-11 protected-action approval mechanism and Q-15 reviewer identities remain open. No Phase 1 or Phase 2 acceptance sign-off is inferred.
