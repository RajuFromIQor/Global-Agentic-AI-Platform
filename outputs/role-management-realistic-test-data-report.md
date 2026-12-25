# Role Management realistic test data — preparation and verification

## Environment and safety result

The guarded, deterministic fixture tool is at `backend/tools/Vgpt.RoleTestData`. Its only permitted target is a local, fully migrated PostgreSQL database whose name starts with `vgpt_q04_test_`; `VGPT_RBAC_TEST_DATABASE` and `VGPT_DB_NAME` must match the connected database. It requires `VGPT_DB_USER` and `VGPT_DB_PASSWORD` in the process environment, checks `current_database()` and pending migrations, and uses one transaction. It does not migrate, reset, delete or alter `vgpt_dev`.

PostgreSQL answered on `127.0.0.1:5432`. Direct environment variables and `dotnet user-secrets list` initially yielded no credential values in this execution context, so a read-only `psql -w` attempt exited 2 with `fe_sendauth: no password supplied`. The guarded wrapper subsequently loaded the existing API User Secrets file in memory without printing values. It successfully seeded **only** `vgpt_q04_test_1a377f93`. The no-configuration tool run exited 2 before opening a connection, proving its fail-closed guard.

The wrapper reads the established User Secrets file in memory, sets credentials only for its process, invokes the compiled tool and restores prior process environment values. It does not print credential values. A read-only query after seeding returned `vgpt_q04_test_1a377f93|5|64|57|130|0`: database name, migration count, synthetic user count, fixture approval count, fixture audit count and credential rows linked to synthetic users. A separate read-only query to `vgpt_dev` returned zero synthetic users, zero fixture approvals and zero fixture audit events. No migration was applied.

Both database histories still contained five migrations: `20261218211807_InitialMvp`, `20261219081132_AddDevelopmentUserCredentials`, `20261221213405_AddQ04PermissionDefinitionsAndGrantScoping`, `20261222001507_Q04PersistedApprovalWorkflow` and `20261222005253_Q04ApprovalReviewerAssignments`. A final read-only comparison returned `vgpt_q04_test_1a377f93|5|64|57|130` and `vgpt_dev|5|0|0|0` for database, history count and three fixture markers.

## Planned synthetic fixture inventory

| Entity | Deterministic fixture contribution | Coverage |
| --- | ---: | --- |
| Users | 64 | Active, disabled, no company access, multiple company/project memberships; `vgpt-synthetic-fixture` issuer and `.invalid` email addresses. No password credentials are created. |
| Companies | 4 | Three with projects and members; one intentionally empty. |
| Projects | 9 | Multiple projects per populated company, including member-free projects and a draft project. |
| Company memberships | 63 | Active and suspended, with multi-company users. |
| Project memberships and role assignments | 62 each | Project Admin, Project Member and Viewer at exact project scope. |
| Company role assignments | 9 | Company Admin on synthetic existing memberships only. |
| Platform role assignments | 1 | Synthetic, non-authenticating Platform Admin identity. |
| Permission definitions | Existing 28 | Read from the migrated catalogue; the fixture refuses a missing role or key. No new identifiers. |
| Role-permission grant records | 62 | Exact platform, company and project scope; one revoked historical grant. Only existing read permissions are granted by this fixture. |
| Approval requests | 57 | Five states, platform/company/project scopes and multiple role/permission actions. Reasons explicitly label these as synthetic history, not approved real operations. |
| Reviewer assignments / reviews | 63 / 24 | Synthetic references for inbox and history; the platform-scope approved fixture has two distinct review records. No legitimate reviewer authority is inferred. |
| Tenant/project audit events | 130 | Synthetic role, permission and approval history across scopes and timestamps, including denial examples; `actor_type=test_fixture`. |

User identity pattern: `Test Person 01` through `Test Person 64`, `identity_issuer=vgpt-synthetic-fixture`, `identity_subject=fixture-user-0` through `fixture-user-63`, and `person01@q04-fixture.invalid` through `person64@q04-fixture.invalid`. Indices 0, 10, 20, 30, 40 and 50 have two company memberships; indices 0, 7, 14, 21, 28, 35, 42 and 49 have two project memberships. Index 56 has a suspended company membership, 57–59 have no company membership, and 62–63 are disabled. The fixture's role pattern supplies synthetic Platform Admin, Company Admin, Project Admin, Project Member and Viewer examples without introducing a new role. These identifiers are test data only; no password hash or login account is created for them.

The fixture intentionally creates **no custom roles**, no Development credential rows, no Company Admin bootstrap record and no protected-action execution evidence. Its role assignments and grants are confined to the isolated database and cannot authenticate into the real application. Existing records in that database were preserved. A read-only table-count vector before and after a repeat seed was identical (`30|61|64|134|159|15|108|177|57|419|150|130` for tenants, projects, synthetic users, tenant memberships, project memberships, tenant roles, project roles, grants, fixture approvals, reviewer assignments, reviews and fixture audits). This confirms no duplicate rows were added on the repeat run. Existing nonfixture rows account for totals above the fixture contribution.

Additional read-only checks passed: synthetic users were 62 active and 2 disabled; fixture approval states were 12 pending, 12 approved, 11 rejected, 11 expired and 11 cancelled; scopes were 6 platform, 6 tenant and 45 project. The fourth synthetic company had no members. No synthetic project membership lacked its required company membership. These queries were executed inside `BEGIN READ ONLY` on the isolated database.

One approved platform-scope fixture had two distinct synthetic approval review records, consistent with the two-reviewer display scenario. There were 63 synthetic reviewer-assignment references and 24 synthetic review records. These rows are display/test fixtures only; their existence does not establish eligible real reviewer authority or make an approval executable.

## Scenario-to-screen map

| Screen | Seeded scenario or restriction | Live result |
| --- | --- | --- |
| 1. Role Catalogue | Five existing system roles; scope and type filters. No custom-role examples because Q-04 does not support them. | Populated isolated view not run. |
| 2. Create Role | Disabled/rejected custom-role action under Q-04. | Blocked by Q-04; no test record can enable it. |
| 3. Edit Role | Protected system roles remain read-only. | Blocked by Q-04 for custom-role editing. |
| 4. Role Details | Exact-scope grant records and assigned synthetic members; empty scope on fourth company. | Populated isolated browser view not run. |
| 5. Permission Matrix | Existing 28 definitions, multiple categories/scopes, active and revoked grant history. | Populated isolated browser view not run. |
| 6. User Role Assignment | No-role and multi-role users, suspended membership, cross-scope assignments. | Protected writes remain Q-11 gated. |
| 7. Company Access Management | Three populated companies, one empty, 63 fixture memberships and 9 synthetic role assignments. | Populated isolated browser view not run. |
| 8. Project Access Management | Nine fixture projects, 62 fixture memberships, cross-company boundaries and empty projects. | Populated isolated browser view not run. |
| 9. Effective Permissions | Overlapping project/company read grants, read-only and no-access users. | Exact-scope evaluation not run against these new fixtures. No cross-scope inheritance is assumed. |
| 10. Approval Inbox | Pending, approved, rejected, expired and cancelled synthetic requests. | No legitimate reviewer can use these fixtures in the real app. |
| 11. Approval History | 57 synthetic requests, 24 fixture reviews, reasons, timestamps and correlation IDs. | Populated isolated browser view not run. |
| 12. Access Audit History | 130 synthetic scope-tagged records for search/filter/page checks. | Populated isolated browser view not run. |

Invalid input, duplicate requests, unauthorized access, cross-company/project access, stale data, concurrent updates, API errors and protected-role modification are **test actions**, not rows that can be safely manufactured. The existing authorization/integration tests cover some of these; populated browser and API acceptance still require a valid isolated test session and explicit execution. No frontend mock data was added.

## Reproducible seed and reset procedure

Run from normal Windows PowerShell in `backend`, after independently confirming that `vgpt_q04_test_1a377f93` is the dedicated test database and has all existing migrations. Do not point the tool or the API at `vgpt_dev`.

```powershell
dotnet restore .\tools\Vgpt.RoleTestData\Vgpt.RoleTestData.csproj -m:1 -p:NuGetAudit=false
dotnet build .\tools\Vgpt.RoleTestData\Vgpt.RoleTestData.csproj --no-restore -m:1 -p:UseSharedCompilation=false -p:UseAppHost=false
.\tools\Vgpt.RoleTestData\Invoke-Seed.ps1 -DatabaseName vgpt_q04_test_1a377f93
```

Repeat the last command to verify idempotence, then query fixture counts read-only. The tool provides **no reset command**. For an empty-state or clean-run scenario, use a separately authorized, freshly provisioned `vgpt_q04_test_*` database and the approved migrations; never reset this database or `vgpt_dev` as a shortcut. Do not direct the running development API at the seeded database without an isolated API/frontend instance and an authorized non-production test-session arrangement. The fixture users themselves have no credentials.

## Commands and actual results in this execution

| Check | Actual result |
| --- | --- |
| Guarded fixture `dotnet restore ... -m:1 -p:NuGetAudit=false` | Exit 0. First attempt without `NuGetAudit=false` failed at NU1900 because package vulnerability data was inaccessible in this execution context. No application security setting changed. |
| Fixture `dotnet build ... --no-restore -m:1 -p:UseSharedCompilation=false -p:UseAppHost=false` | Exit 0, zero warnings and errors, after correcting six EF expression-tree compilation errors in the new tool. |
| `dotnet Vgpt.RoleTestData.dll` without isolated database configuration | Exit 2, expected safe refusal before connection or write. |
| `psql -X -w -h 127.0.0.1 -p 5432 -U postgres -d vgpt_q04_test_1a377f93 -c 'SELECT current_database();'` | Exit 2, `fe_sendauth: no password supplied`; no database query executed. |
| API `dotnet build .\src\Vgpt.Api\Vgpt.Api.csproj --no-restore -m:1 -p:UseSharedCompilation=false -p:UseAppHost=false -p:OutputPath=C:\Users\ashmi\Documents\Codex\vgpt-q04-test-data-api-build\ -v:minimal` | Exit 0, zero warnings and errors. The running API output was untouched. |
| Frontend `npm.cmd test` | Exit 0; 31 passed, 0 failed, 0 skipped. |
| Frontend `tsc.cmd --noEmit --incremental false` | Exit 0. |
| Backend unit `dotnet test .\tests\Vgpt.UnitTests\Vgpt.UnitTests.csproj --no-build --logger 'console;verbosity=minimal'` | Exit 0; 14 passed, 0 failed, 0 skipped. |
| Backend security `dotnet test .\tests\Vgpt.SecurityTests\Vgpt.SecurityTests.csproj --no-build --logger 'console;verbosity=minimal'` | Exit 0; 12 passed, 0 failed, 0 skipped. |
| Backend integration `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --logger 'console;verbosity=minimal'` without the isolated variables | Exit 1; 61 passed, 1 failed, 0 skipped. The one case failed via xUnit dynamic skip because isolated configuration was missing. No `vgpt_dev` write occurred. |
| Same backend integration command with process-only `VGPT_DB_USER`, `VGPT_DB_PASSWORD`, `VGPT_DB_NAME=vgpt_q04_test_1a377f93` and `VGPT_RBAC_TEST_DATABASE=vgpt_q04_test_1a377f93` loaded from the API User Secrets | Exit 0; **62 passed, 0 failed, 0 skipped**. Controlled fixture writes were confined to the isolated database. |
| `Invoke-Seed.ps1` repeated with read-only count snapshots before and after | Exit 0; identical 12-count vector, confirming repeat-run idempotence. |
| Frontend production build | Not completed. A first isolated copy failed because Windows denied a `node_modules` junction. A second isolated copy used `NODE_PATH` and reached Next.js compilation but failed with `EPERM` creating `.next/server/app/[...segments]` inside the sandboxed copy. Both copies were removed after checking their absolute paths. The running frontend was not disturbed. This is an execution-environment file permission issue; no application compiler diagnostic was produced. |

## Browser and screenshot evidence

No new populated-data browser verification occurred. The fixtures are now seeded, but the synthetic identities have no credentials and the running API/frontend remain connected to the normal Development environment. The existing [12-screen acceptance update](role-management-12-screen-acceptance-update.md) and [browser screenshots](role-management-browser-evidence/) document the earlier legitimate account's empty and restricted states. Those images are **not** evidence of populated fixture rendering. No new screenshot is claimed.

## Remaining conditions

1. Establish an isolated browser/API test session with legitimate authorization and no connection to shared development data before claiming populated 12-screen acceptance. The current synthetic users cannot authenticate. Verify search, filters, pagination, loading/error/denial states and scope isolation there; save standalone screenshots per screen.
2. The original `vgpt_dev` remains free of this fixture's user, approval and audit markers. A pre-seed baseline snapshot of every `vgpt_dev` table was not taken, so full byte-for-byte data preservation cannot be claimed from these marker checks alone.
3. Q-04 still blocks custom-role create/edit; Q-11 still blocks real reviewer authority, first Company Admin activation and protected writes. Synthetic approval rows do not resolve those decisions.
4. The approved model has five system roles only. It has no separate Company Manager or Project Manager role, no custom-role lifecycle and no role active/inactive field. Membership status supports suspension/removal, but membership-role assignments have no expiry field. The fixture preserves these model limits instead of inventing role types or columns.
