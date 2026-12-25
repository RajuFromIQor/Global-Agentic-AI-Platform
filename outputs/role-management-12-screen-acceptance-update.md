# Role Management: 12-screen acceptance update

This update records implementation and verification from the current execution. The module remains unaccepted. The authoritative roadmap and all approval records remain unchanged.

## Changes made

- Role Details now shows the persisted permission grants for the selected role in an exact authorized scope. Company and project roles also show current-page member assignments through the existing protected member APIs. It has loading, error, empty, scope-selection and close states.
- Company Access now includes the existing paginated, read-only company member directory. Project Access already contained its project member directory and was preserved.
- Existing Approval History navigation, search and protected operations were preserved.

Only `frontend/v-gpt-console/features/settings/role-management.tsx` was changed in this execution. No database records, grants, memberships, migrations, roadmap statuses or decisions were changed.

## Acceptance matrix

“Tested” below means automated checks executed; it does not imply screen-level browser acceptance. “Live API” requires an authorized response from the running service, not just source inspection.

| Screen | Implementation | Automated test evidence | Live API | Browser | Screenshot | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 1. Role Catalogue | API-backed catalogue, filters and details navigation | Frontend suite and build pass; no dedicated screen test | Not verified this execution | Not verified | None | Pending Verification |
| 2. Create Role | System-role lifecycle remains unavailable under Q-04 | None for creation | Not run | Not run | None | Blocked by Q-04 |
| 3. Edit Role | System roles are read-only; custom-role lifecycle remains unavailable under Q-04 | None for editing | Not run | Not run | None | Blocked by Q-04 |
| 4. Role Details | API-backed exact-scope grants and member assignments added | Typecheck/build pass; no dedicated screen test | Not verified | Not verified | None | Pending Verification |
| 5. Permission Matrix | API-backed definitions and scoped grants; protected writes fail closed | Existing frontend and backend suites execute | Not verified | Not verified | None | Pending Verification |
| 6. User Role Assignment | Existing approval-backed UI/API paths; execution remains protected | Existing backend unit, security and integration suites execute, except isolated database test | Not verified | Not verified | None | Blocked by Q-11 / authorized identity |
| 7. Company Access Management | Own access and read-only paginated company member directory; no membership creation | Typecheck/build pass; no dedicated screen test | Not verified | Not verified | None | Pending Verification; first-admin activation blocked |
| 8. Project Access Management | Own access and existing read-only paginated project member directory | Typecheck/build pass; no dedicated screen test | Not verified | Not verified | None | Pending Verification; privileged writes protected |
| 9. Effective Permissions | Backend-supplied current permissions with empty and unavailable states | Existing suites execute | Not verified | Not verified | None | Pending Verification |
| 10. Approval Inbox | API-backed pending list and guarded actions | Existing suites execute | Not verified | Not verified | None | Pending Verification; reviewer authority unresolved |
| 11. Approval History | Existing history navigation, search and details preserved | Existing suites execute | Not verified | Not verified | None | Pending Verification |
| 12. Access Audit History | Read-only exact-scope API and paginated UI exist in source | API isolated build and frontend build pass; no dedicated screen test | Not verified with authorized identity | Not verified | None | Pending Verification |

## Commands and actual results

- `npm.cmd test` — 31 passed, 0 failed, exit 0.
- `tsc.cmd --noEmit --incremental false` — passed, exit 0.
- `npm.cmd run typecheck` and `npm.cmd run build` in an isolated frontend copy — passed, exit 0. The temporary copy was removed after the build.
- `dotnet test .\tests\Vgpt.UnitTests\Vgpt.UnitTests.csproj --no-build --logger 'console;verbosity=normal'` — 14 passed, 0 failed, exit 0 after local IPC access was available.
- `dotnet test .\tests\Vgpt.SecurityTests\Vgpt.SecurityTests.csproj --no-build --logger 'console;verbosity=normal'` — 12 passed, 0 failed, exit 0.
- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --logger 'console;verbosity=normal'` — 61 passed, 1 failed, exit 1. The failing case was `RoleManagementDatabaseTests.Database_backed_role_changes_fail_closed_without_approval_and_preserve_scope_isolation`: its isolated `VGPT_RBAC_TEST_DATABASE` and `VGPT_DB_*` prerequisites were absent, so its dynamic skip was reported by this runner as a failure. No `vgpt_dev` data was changed.
- `dotnet build .\Vgpt.sln --no-restore -m:1 -p:UseSharedCompilation=false -p:UseAppHost=false -v:minimal` — failed with MSB3027/MSB3021 because the running API held DLLs in its default output. The service was left running.
- `dotnet build .\src\Vgpt.Api\Vgpt.Api.csproj --no-restore -m:1 -v:minimal -p:UseSharedCompilation=false -p:UseAppHost=false -p:OutputPath=<isolated output>` — passed, 0 warnings, 0 errors, exit 0.
- The in-app browser loaded `http://localhost:3000/login` and showed the login form and links. It loaded `https://localhost:7005/health` (`Healthy`) and `/health/ready` (`{"status":"ready"}`). There was no authenticated tab, so the 12 protected screens could not be verified or captured. Direct audit navigation could not establish an authorized response. PowerShell HTTPS failed certificate validation in its execution context; validation was not bypassed.

## Revisit conditions

- Use an existing legitimate account with scope-specific read permissions in an authenticated browser session to verify all accessible screens, network responses, authorization states and screenshots. No test identity or privilege should be fabricated.
- Run the database-backed integration case with its documented isolated database and credentials in a permitted environment. Do not point it at `vgpt_dev`.
- Complete Q-04 custom-role decisions and Q-11 reviewer/privileged-action authority before enabling protected mutations or first Company Admin activation. Verify those actions using authorized isolated fixtures, then repeat browser acceptance.

No 12-screen acceptance or formal roadmap completion is claimed.

## Authenticated-browser continuation

The owner reported signing in to Chrome at `http://localhost:3000`. In the available Chrome window, all three vGPT tabs showed `/login`. Opening `/administration` in the preserved in-app tab also returned to `/login`. A direct read-only visit to `http://localhost:3000/bff/auth/me` in the same Chrome profile returned **HTTP 401**. The tab was returned to `/login`. This proves that the inspected browser context did not have a valid session at the time of verification; it does not establish whether the earlier sign-in failed, the session expired, or another browser context was used. No credentials or cookie values were read.

The owner repeated sign-in in Chrome and reported that it redirected back to `/login`. The frontend calls `/bff/auth/local-login`, then `/bff/auth/me` and the tenant/project reads before treating sign-in as complete. The ASP.NET Core login endpoint creates a server-side session and a Secure, HTTP-only `__Host-vgpt.session` cookie on success. The Next.js BFF proxies cookies and `Set-Cookie`. This source inspection narrows the investigation to the login response, cookie/session retention, or the immediate workspace reads; it does **not** prove which one failed. No security setting was weakened and no authentication code was changed.

After that repeat attempt, the inspected Chrome tab still displayed `/login` without a visible error message. The next diagnostic must capture only HTTP status codes and safe header metadata for `local-login`, `me`, `tenants`, and `projects` during a legitimate sign-in; credentials, cookie values, CSRF tokens and password fields must remain hidden. Until `/bff/auth/me` returns 200 in the same browser session, screen-level API and screenshot evidence cannot be collected.

Accordingly, none of the 12 protected screens, their API-backed data, member and grant details, pagination, read-only actions, or screenshots could be verified in this continuation. The matrix above retains **Browser: Not verified** and **Screenshot: None** for each screen. No browser success or authorization result is inferred from the owner's reported sign-in alone. The owner repeated sign-in in the open Chrome tab and reported a redirect back to `/login`; authentication/session diagnosis is the immediate prerequisite for screen verification.

Read access prerequisites from the current API are exact-scope `rbac.catalog.read` for scoped grants in Role Details and the Permission Matrix; `company.members.read` for the company member directory; `project.members.read` for the project member directory; and `platform.audit.read`, `company.audit.read`, or `project.audit.read` for the respective Access Audit scope. Approval Inbox and History list only requests owned by the signed-in requester or assigned to an eligible reviewer. These are source-verified requirements, not proof that the current account holds them.

### Isolated integration-test prerequisite

`backend/tests/Vgpt.IntegrationTests/RoleManagementDatabaseTests.cs` reads `VGPT_RBAC_TEST_DATABASE`, `VGPT_DB_USER`, and `VGPT_DB_PASSWORD` directly from process environment variables. All three are absent in the current execution context. `VGPT_DB_HOST` and `VGPT_DB_PORT` are optional, defaulting to `127.0.0.1` and `5432`. The test rejects any database name that does not start with `vgpt_q04_test_` and requires the isolated database to have no pending EF Core migrations. It creates isolated users, tenant, projects, memberships, roles/grants and audit fixtures, so it was **not** rerun against `vgpt_dev` or another database under this task's no-record-change restriction. The prior run reported the missing-prerequisite dynamic skip as one failure, with 61 other integration tests passing. Revisit only with the named isolated database, temporary process-scoped credentials, and authorization for that test's fixture writes; never point it at `vgpt_dev`.

## Latest authenticated Chrome verification (supersedes earlier browser-pending entries)

The owner entered credentials manually in the existing Chrome tab at `http://localhost:3000`. The agent did not read or record credentials, cookie values, tokens, or authorization headers. The earlier redirect to `/login` did not recur during this capture; its cause remains unconfirmed. No authentication code or security configuration was changed.

Chrome DevTools Network, with the log preserved, showed the following same-origin request sequence after manual sign-in:

| Request | Method | Status | Response type | Redirect | Cookie evidence |
| --- | --- | --- | --- | --- | --- |
| `/bff/auth/csrf` | GET | 200 | Not inspected | None observed | Antiforgery setup completed; values were not inspected. |
| `/bff/auth/local-login` | POST | 200 | `application/json; charset=utf-8` | None | `Set-Cookie` present with HttpOnly, Secure and SameSite=Lax metadata; value not recorded. |
| `/bff/auth/me` | GET | 200 | `application/json; charset=utf-8` | None | Chrome sent the named session cookie in the request; value not recorded. |
| `/bff/api/tenants` | GET | 200 | `application/json; charset=utf-8` | None | Returned an empty authorized list. |
| `/bff/api/projects` | GET | 200 | `application/json; charset=utf-8` | None | Returned an empty authorized list. |

Reloading `/administration` retained the authenticated session and loaded the role catalogue. The user-menu **Sign out** action produced `POST /bff/auth/logout` HTTP 204. Reloading `/login` then produced `GET /bff/auth/me` HTTP 401. A second owner-entered sign-in again produced local-login, me, tenants and projects HTTP 200 and displayed the signed-in dashboard. This verifies the complete Development browser session lifecycle for this account. It does not identify the cause of the earlier reported redirect. The test-host Data Protection key-ring emitted access-denied warnings in this execution context, while the focused tests completed successfully; this was not shown to be the cause of the earlier browser redirect.

### Current 12-screen browser acceptance matrix

Chrome screenshots were captured during inspection as tool images, but no standalone screenshot files were saved. This matrix replaces the older “Not verified” browser cells above. The signed-in account has no active company or project membership, no effective permissions, and no authorized audit scope, so exact-scope data and privileged actions cannot be accepted with this identity.

| Screen | Browser evidence | Remaining acceptance gap | Status |
| --- | --- | --- | --- |
| 1. Role Catalogue | Five persisted system roles rendered; search for `Company` filtered to Company Admin; role API returned 200. | Scoped grant and membership data require an authorized scope. | Pending Verification |
| 2. Create Role | No create action exposed; system-role lifecycle remains unavailable. | Q-04 custom-role rules and implementation. | Blocked by Q-04 |
| 3. Edit Role | System-defined roles were read-only. | Q-04 custom-role rules and implementation. | Blocked by Q-04 |
| 4. Role Details | Company Admin details opened and showed protected system-role and no-authorized-scope states. | Actual grants and assigned members require `rbac.catalog.read` and a legitimate company/project scope. | Pending Verification |
| 5. Permission Matrix | 28 definitions loaded from API HTTP 200; search for `audit` narrowed visible permission keys; zero effective grants and protected writes shown. | Scoped grants, pagination and authorized mutations not exercised. | Pending Verification |
| 6. User Role Assignment | User Management displayed the signed-in active profile, zero memberships and read-only restriction. | Authorized scope, Q-11 approval authority and privileged-write test identity. | Blocked by Q-11 / authorized identity |
| 7. Company Access Management | “No active company access” and “No authorized scope available” member-directory states displayed. | Company member records require active membership and `company.members.read`; first-admin activation remains protected. | Pending Verification; bootstrap blocked |
| 8. Project Access Management | “No active project access” and “No authorized scope available” project-user states displayed. | Project member records require active company/project membership and `project.members.read`. | Pending Verification |
| 9. Effective Permissions | Server-derived empty-permissions state displayed for the signed-in account. | Nonempty exact-scope effective grants require an authorized account. | Pending Verification |
| 10. Approval Inbox | Navigation worked; search and refresh controls plus “No requests” state displayed; no reviewer actions available. | Eligible reviewer and visible requests required to test decisions. | Pending Verification |
| 11. Approval History | View-history navigation worked; search control and “No requests” state displayed. | Visible completed requests required for detail and filtering acceptance. | Pending Verification |
| 12. Access Audit History | “No authorized audit scope” state displayed; no records leaked. | Exact `platform.audit.read`, `company.audit.read` or `project.audit.read` authority required for live records and pagination. | Pending Verification |

### Verification commands from this continuation

- `npm.cmd test` in `frontend/v-gpt-console` — 31 passed, 0 failed, exit 0.
- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --filter "FullyQualifiedName~LocalDevelopmentAuthenticationTests|FullyQualifiedName~ApiAuthenticationTests" --logger "console;verbosity=normal"` in `backend` — 47 passed, 0 failed, exit 0. Test-host key-ring access-denied warnings were logged; the focused tests still completed.
- `dotnet build .\src\Vgpt.Api\Vgpt.Api.csproj --no-restore -m:1 -v:minimal -p:UseSharedCompilation=false -p:UseAppHost=false -p:OutputPath=C:\Users\ashmi\Documents\Codex\vgpt-auth-build\` in `backend` — passed, 0 warnings, 0 errors, exit 0. This kept the running API's output untouched.
- `npm.cmd run typecheck` — exit 1 because this execution context could not write `tsconfig.tsbuildinfo` (`EPERM`); no TypeScript diagnostic was emitted.
- `.\node_modules\.bin\tsc.cmd --noEmit --incremental false` in `frontend/v-gpt-console` — passed, exit 0.
- The frontend isolated production build from the immediately preceding execution remains passed; no frontend source changed in this continuation, so it was not rerun against the active development output.

The database-backed `RoleManagementDatabaseTests` case still requires `VGPT_RBAC_TEST_DATABASE` pointing to an isolated `vgpt_q04_test_` database plus `VGPT_DB_USER` and `VGPT_DB_PASSWORD` in the test process. Those values were unavailable here, and the case was not run against `vgpt_dev`. No database records, migrations, grants, memberships, roadmap statuses or decisions changed in this continuation. Module acceptance remains open.

## Isolated database and standalone browser evidence — latest run

This section supersedes the earlier statements that isolated database credentials and standalone screenshots were unavailable. Authentication code, Q-04/Q-11 decisions, roadmap statuses, existing `vgpt_dev` data and migrations were not changed.

### Integration test configuration and result

`RoleManagementDatabaseTests.Database_backed_role_changes_fail_closed_without_approval_and_preserve_scope_isolation` reads `VGPT_RBAC_TEST_DATABASE`, `VGPT_DB_USER` and `VGPT_DB_PASSWORD` **directly from its process environment**. `VGPT_DB_HOST` defaults to `127.0.0.1`; `VGPT_DB_PORT` defaults to `5432`. The test rejects database names without the `vgpt_q04_test_` prefix, checks `GetPendingMigrationsAsync()` is empty, then writes controlled users, memberships, role/grant, approval and audit fixtures to that isolated database. The test covers successful and rejected approved writes, revocations, cross-project denial, self-assignment denial, approval replay, expiry, cancellation and concurrent consumption. These are test identities, not actual owner or production authority.

The API User Secrets store contains the database username/password keys. Their values were neither printed nor written to the repository. The test process received them temporarily, with `VGPT_RBAC_TEST_DATABASE` and `VGPT_DB_NAME` both set to `vgpt_q04_test_1a377f93`. A read-only `psql` check confirmed this database was reachable and contained all five migration IDs present in `Vgpt.Infrastructure/Persistence/Migrations`:

1. `20261218211807_InitialMvp`
2. `20261219081132_AddDevelopmentUserCredentials`
3. `20261221213405_AddQ04PermissionDefinitionsAndGrantScoping`
4. `20261222001507_Q04PersistedApprovalWorkflow`
5. `20261222005253_Q04ApprovalReviewerAssignments`

The read-only migration-history count remained five after the tests. No new database was created and no migration was applied. The tests created fixtures only in the existing isolated database; no test process was pointed at `vgpt_dev`.

Commands executed in `backend` (the wrapper loaded database values from the API User Secrets into **process-only** environment variables, set both database-name variables to the isolated database, ran the command, then removed those variables):

- `psql -X -w -h 127.0.0.1 -p 5432 -U <configured-user> -d vgpt_q04_test_1a377f93 -v ON_ERROR_STOP=1 -A -t -c 'SELECT current_database(), COUNT(*) FROM "__EFMigrationsHistory";'` — `vgpt_q04_test_1a377f93|5`, exit 0, before and after testing.
- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --filter 'FullyQualifiedName~RoleManagementDatabaseTests' --logger 'console;verbosity=normal'` — **1 passed, 0 failed, 0 skipped, exit 0**.
- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --logger 'console;verbosity=minimal'` — **62 passed, 0 failed, 0 skipped, exit 0**.

For a future **new** isolated database, first confirm the proposed `vgpt_q04_test_<unique>` name does not already exist. With authorized PostgreSQL database-creation privileges, create that database while connected to the `postgres` maintenance database; set `VGPT_DB_NAME` and `VGPT_RBAC_TEST_DATABASE` to the same new name, load `VGPT_DB_USER`/`VGPT_DB_PASSWORD` into the test process from the approved local secret source, apply the existing EF Core migrations to **that new database only**, and verify its migration history before running the test. This is a provisioning procedure, not an action taken in this run. Never use `vgpt_dev` as the test target.

### Standalone screenshot and browser evidence

Twelve PNG files were saved under [`outputs/role-management-browser-evidence`](role-management-browser-evidence/) and SHA-256 compared with their capture-stage originals; all matched. The captures are local evidence and include the signed-in account's profile information. They were not uploaded externally. Create Role and Edit Role have no accessible screen to capture; the Role Catalogue capture documents their read-only state.

| Screen | Implementation status | Automated/API evidence | Browser verification | Screenshot | Remaining blocker and exact revisit condition |
| --- | --- | --- | --- | --- | --- |
| 1. Role Catalogue | Implemented, pending full acceptance | Full integration 62/62; `/bff/api/roles` HTTP 200 in prior Chrome trace | Five roles; search `Company` returned Company Admin; Company scope filter worked; Custom type filter showed “No matching roles.” | [Catalogue](role-management-browser-evidence/01-role-catalogue.png), [Custom empty state](role-management-browser-evidence/01-role-catalogue-custom-empty.png) | No custom roles exist. Revisit custom-role behavior after Q-04 rules and authorized implementation. |
| 2. Create Role | Blocked by Q-04 | No authorized create API/UI test | No create action exposed; system roles remained read-only | [Catalogue restriction](role-management-browser-evidence/01-role-catalogue.png); no Create Role screen | Revisit after Q-04 custom-role lifecycle approval, implementation and isolated positive/negative tests. |
| 3. Edit Role | Blocked by Q-04 | No authorized edit API/UI test | No edit action exposed for protected system roles | [Catalogue restriction](role-management-browser-evidence/01-role-catalogue.png); no Edit Role screen | Revisit after Q-04 editing rules and a legitimately editable role exist. |
| 4. Role Details | Implemented, pending scoped verification | Catalogue API HTTP 200; scoped grant/member endpoints were not called without an authorized scope | Company Admin details showed protected system role and “No authorized scope.” | [Role Details](role-management-browser-evidence/04-role-details.png) | Revisit grant/member details with active scope and `rbac.catalog.read`/member-read authority. |
| 5. Permission Matrix | Implemented, pending scoped verification | Permission-definition API HTTP 200; full integration 62/62 | 28 definitions, default deny, zero grants; `audit` search narrowed to three audit-read keys. | [Permission Matrix](role-management-browser-evidence/05-permission-matrix.png) | Revisit exact-scope grant rows and mutation behavior with authorized isolated identities and Q-11 authority. |
| 6. User Role Assignment | Protected workflow, blocked for this identity | `/bff/api/access/me` HTTP 200; isolated integration covers approved assignment/revocation and denials | User Management showed active profile, zero company/project memberships, and read-only restrictions. | [User Management](role-management-browser-evidence/06-user-role-assignment.png) | Revisit UI assignment only with legitimate actor/target membership, exact-scope authority and valid independent approval. |
| 7. Company Access Management | Read-only state implemented; bootstrap protected | Tenant list HTTP 200 empty; member API not called without authorized tenant | “No active company access”; company member directory showed “No authorized scope.” | [Company Access](role-management-browser-evidence/07-company-access.png) | Revisit directory/pagination with an active company membership and `company.members.read`; first-admin activation needs trusted bootstrap evidence and Q-11 authority. |
| 8. Project Access Management | Read-only state implemented; writes protected | Project list HTTP 200 empty; member API not called without authorized project | “No active project access”; project-user directory showed “No authorized scope.” | [Project Access](role-management-browser-evidence/08-project-access.png) | Revisit directory/pagination with active tenant/project memberships and `project.members.read`. |
| 9. Effective Permissions | Read-only implementation verified for default-deny account | `/bff/api/access/me` HTTP 200; integration authorization cases passed | “No effective permissions” rendered from current backend result. | [Effective Permissions](role-management-browser-evidence/09-effective-permissions.png) | Revisit nonempty scope resolution with a legitimately authorized account. |
| 10. Approval Inbox | Read-only empty state verified; reviewer actions protected | Full integration approval lifecycle passed; live inbox API status not separately captured | Navigation, `role` search and “No requests” empty state worked. | [Approval Inbox](role-management-browser-evidence/10-approval-inbox.png) | Revisit detail/decision/pagination with a legitimately assigned eligible reviewer and visible request. |
| 11. Approval History | Read-only empty state verified | Full integration approval lifecycle passed; live history API status not separately captured | Navigation, `rejected` search and “No requests” empty state worked. | [Approval History](role-management-browser-evidence/11-approval-history.png) | Revisit details/filters/pagination with a completed request visible to this identity. |
| 12. Access Audit History | Authorization empty state verified | Integration audit assertions passed; live scoped audit API not called without permission | “No authorized audit scope” displayed; no audit records exposed. | [Access Audit](role-management-browser-evidence/12-access-audit.png) | Revisit records/search/pagination with exact active platform, company or project audit-read authority. |

The signed-in [dashboard capture](role-management-browser-evidence/00-dashboard.png) confirms the account has no company or project access; no business records or permissions were fabricated. Pagination of member, approval and audit lists, nonempty scoped data, protected writes and browser error handling were not demonstrated with this account. The 12-screen module remains **unaccepted**. The next browser acceptance run needs a legitimately provisioned, authorized account and Q-04/Q-11 prerequisites for protected operations; no access should be granted merely for this test.
