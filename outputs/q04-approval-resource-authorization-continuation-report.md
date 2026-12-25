# Q-04 approval and resource-ownership continuation

## Result

The Q-04 request and existing implementation were inspected. There is no approval-request entity, persistence table, approval endpoint, reviewer service or approval audit lifecycle. Q-11 remains approved only at the human-approval principle level. The decision register leaves the protected-action inventory, approver rights and expiry rules unresolved. Accordingly, this continuation did not add an approval table or enable protected writes; doing so would bake unapproved reviewer authority and lifecycle policy into the system.

The domain model has tenant, project, membership, role and grant entities but no generic document/agent/repository/resource ownership entity or ownership service. Arbitrary resource ownership cannot be proven. Resource-scoped grants remain denied. The isolated database integration fixture was extended to verify a matching project grant still does not bypass the missing resource ownership check.

## Changes made

- `backend/src/Vgpt.Api/RoleManagementCommandService.cs`: route denied platform actions to platform audit and denied tenant/project/resource actions to tenant audit; always provide a correlation ID, using the active trace or a generated ID.
- `backend/tests/Vgpt.IntegrationTests/RoleManagementDatabaseTests.cs`: add an exact-project positive permission evaluation; verify the other project is denied; add an otherwise matching resource grant and assert the resource is denied without ownership verification; assert tenant audit scope, actor/target payload and non-empty correlation for a rejected project assignment.
- `docs/architecture/vgpt-architecture-decision-register.md`: add Q-04 implementation recommendations under Q-11, clearly marked recommendation only; record specific owner decisions and resource-model boundary. Q-11 approval status is unchanged.
- `docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx`: append verification evidence only; statuses and original step titles remain unchanged.
- `outputs/q-04-final-completion-status.md`: appended current build/test limitation and code correction summary.
- `outputs/q-04-final-blocker-resolution-acceptance.md`: remains the prior acceptance baseline; this continuation is described here.

No migration was created. No database was changed by schema operations. No writes were directed to `vgpt_dev`. The DB integration command stalled before discovery and was interrupted, so the extended test assertions are compiled but not executed.

## Verification

- Full backend solution build using Visual Studio MSBuild 18.13.2: **passed**, exit 0. This compiled the API and updated integration test assembly.
- Post-change integration command: `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --no-restore --filter "FullyQualifiedName~RoleManagementDatabaseTests" --logger "console;verbosity=normal"` — stalled after test assembly match and before discovery; interrupted, exit 1, no test totals.
- Post-change unit/security command: `dotnet test .\tests\Vgpt.UnitTests\Vgpt.UnitTests.csproj --no-build --no-restore --logger "console;verbosity=minimal"` followed by the security project — stalled before unit discovery; interrupted, exit 1, no totals. No security suite result was produced in this attempt.
- Previous verified results remain historical only: unit 11/11, security 8/8, integration 50/50; they predate the audit/test changes above and do not validate them.
- Frontend was unchanged. Last verified: 21/21 tests, typecheck and production build passed. No browser E2E or visual acceptance was run.

## Q-11 owner decisions still required

1. Confirm that role permission grant/revoke, role assignment/revoke and initial Company Admin bootstrap are the protected Q-11 actions in this implementation.
2. Approve reviewer eligibility. Recommendation: different active user with independently established authority at the exact same scope and sufficient authority ceiling; no named approver is preassigned. The current catalog has no dedicated `rbac.approval.review` key, so the owner must approve whether to add one or derive review authority from existing scoped grant authority.
3. Approve the proposed one-hour pending-request expiry, or specify another duration.
4. Confirm reject/cancel semantics. Recommendation: requester may cancel only pending requests; rejected requests may be resubmitted only as a new request ID, preserving history.
5. Confirm single reviewer is sufficient for tenant/project operations and whether platform-level actions require multiple reviewers.
6. Confirm bootstrap root of trust: a specific authorized platform actor/process must authorize one-time assignment only to a verified existing user who already has active membership in that tenant. Registration must never create membership or admin role.

Until these are decided, approval-bound mutation remains fail-closed. Separately, resource-specific ownership entities/services must be implemented before any resource-level grant can become effective.

## Roadmap status

Steps 33, 34, 44, 151 and 152 remain **Blocked**. No acceptance status is marked complete. Phase 1/2 sign-off remains open. Steps 10, 23 and 24 are unchanged; Phase 3 was not started.

## Final test-host recovery and acceptance status

The prior pre-discovery stall was an execution-environment loopback IPC restriction (SocketException 10013). After turn-scoped local network permission was granted, VSTest discovery and execution succeeded. SDK details: .NET SDK 11.0.101 with .NET 10.0.405 available; projects target net10.0; Microsoft.NET.Test.Sdk 17.14.1; VSTest adapter xUnit v3.1.4. No test configuration or dependencies were weakened or changed.

Executed after the audit/resource test changes:

- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --no-restore --filter "FullyQualifiedName~RoleManagementDatabaseTests" --logger "console;verbosity=normal"` with isolated DB variables: 1 passed, 0 failed, 0 skipped, exit 0.
- Full unit suite: 11 passed, 0 failed, 0 skipped, exit 0.
- Full security suite: 8 passed, 0 failed, 0 skipped, exit 0.
- Full integration suite: 50 passed, 0 failed, 0 skipped, exit 0.
- Full backend solution build using VS MSBuild: exit 0.
- Frontend `npm.cmd test`: 4 files / 21 tests passed, exit 0. `npm.cmd run typecheck`: exit 0. The latest `npm.cmd run build` attempt stalled after Next.js startup and was interrupted with exit 1/no completion output; a previous build passed before this latest attempt. No frontend source changed in this continuation.

`vgpt_dev` and the isolated test database were inspected in read-only transactions after tests. Both retain the three existing migrations. `vgpt_dev`: 5 roles, 28 definitions, 0 active grants, 0 platform/tenant/project role assignments. Isolated test DB: 5 roles, 28 definitions, 23 active test grants and 7 project role assignments; these are retained test fixtures, not production authorization evidence. No migration was created or applied in this continuation.

## Q-11 and Q-04 completion boundary

The approval lifecycle itself is still not implemented. This continuation did not add approval request/review entities, tables, APIs, atomic approval consumption, or approval-driven privileged execution. The user-provided defaults are documented as recommendations, not owner approval. Production/real reviewer identity, exact-scope authority and bootstrap remain gated. No successful privileged grant/assignment/revocation or first Company Admin bootstrap is claimed. The resource model has no generic owner records; the integration test verifies resource access remains denied even with an otherwise matching project grant.

Steps 33, 34, 44, 151 and 152 remain **Blocked**. Phase sign-off remains open; Step 10, Steps 23/24 and unrelated roadmap statuses remain unchanged. No Phase 3 work began.

**Frontend build retry:** `npm.cmd run build` completed successfully on the retry, exit 0. The earlier attempt was interrupted without a result. Current frontend verification is therefore tests 21/21, typecheck pass, production build pass.

## Superseding implementation update — approval engine

The preceding continuation's statements that approval entities, tables and lifecycle were absent describe the state at that time. They are superseded by [`q04-approval-engine-implementation-report.md`](q04-approval-engine-implementation-report.md). This update added the persisted request/review model, migration `20261222001507_Q04PersistedApprovalWorkflow`, API/BFF lifecycle endpoints, approval-gated transactional execution paths and frontend request/review controls. The migration was applied only to `vgpt_q04_test_1a377f93`. The full current unit/security/integration suites passed (11/11, 8/8, 50/50); frontend tests/typecheck/build passed (21/21, pass, pass). Actual production execution remains disabled because Q-11 authority configuration is not established. Steps 33, 34, 44, 151 and 152 remain Blocked.

### Later migration and database verification

The approval migration source sequence was restored and corrected after a duplicate model-sync migration was detected. `20261222001507_Q04PersistedApprovalWorkflow` is the request/review migration; `20261222005253_Q04ApprovalReviewerAssignments` is the single reviewer-assignment migration. The duplicate `20261222005347_Q04ApprovalReviewerAssignmentModelSync` was removed from source. Only the reviewer-assignment migration was applied in this continuation, and only to `vgpt_q04_test_1a377f93`. Read-only verification confirmed all three approval tables and all five expected migration-history rows there. No operation targeted `vgpt_dev`.

The previously missing source for the already-applied `20261222001507_Q04PersistedApprovalWorkflow` was reconstructed from the current EF model; the original source was unavailable for byte-level comparison. Read-only inspection confirmed the resulting approval schema, keys, constraints, indexes, and migration history. The restored migration was not applied again.

The latest solution build passed. Unit tests passed 13/13, security tests 8/8, and the full integration suite against the isolated database passed 50/50; the focused RoleManagementDatabaseTests passed 1/1 including concurrent execution of a single approved request (one success, one conflict). The focused run first exposed a retained-fixture collision on the unique global Platform Admin `rbac.role.assign` grant; the fixture now reuses a matching existing row. The concurrency test then exposed PostgreSQL serialization failure SQLSTATE 40001 escaping the service; the service retries only database-only approval transitions after serialization/unique conflicts and reloads state before deciding. No existing test data was deleted or reset. Steps 33, 34, 44, 151 and 152 remain Blocked because real Q-11 authority configuration and trustworthy Company Admin bootstrap evidence are still absent.

## Q-04 continuation — isolated approval verification

Q-11 remains pending. Execution requires both existing configuration gates. Confirm the protected actions, exact reviewer authority, one-hour lifetime, two independent platform reviewers and one scoped reviewer before activation. First Company Admin requires independent tenant-bound bootstrap authority, active membership and trusted target verification. Only the integration fixture provides IBootstrapEvidence. No production provider or real approval was established. Active project ownership is checked against the tenant. Generic resource access remains denied without authoritative ownership. Steps 33, 34, 44, 151 and 152 remain Blocked.

The isolated PostgreSQL database vgpt_q04_test_1a377f93 contained five migrations through Q04ApprovalReviewerAssignments and 17 application tables before testing. Only new isolated fixtures were used for writes. No migration, reset or development database write was requested. No before/after comparison of vgpt_dev was performed.

Backend commands from backend (exit 0 each)
- Visual Studio 18 Community MSBuild.exe Vgpt.sln /verbosity:quiet /p:UseSharedCompilation=false
- dotnet test tests/Vgpt.UnitTests --no-build (13 passed)
- dotnet test tests/Vgpt.SecurityTests --no-build (8 passed)
- dotnet test tests/Vgpt.IntegrationTests --no-build (50 passed)
- dotnet test tests/Vgpt.IntegrationTests --no-build --filter FullyQualifiedName~RoleManagementDatabaseTests (1 included above)
- Zero failures or skips. VGPT_RBAC_TEST_DATABASE and VGPT_DB_NAME pointed to the isolated database. Credentials were process-only.

The database scenario covered scoped grants, revocations, assignments, role removal, two platform decisions, expiry, cancellation, rejection, unauthorized review, replay, concurrent consumption, audit streams, project ownership and verified fixture bootstrap including missing authority and repeat denial. Review mutation and deletion were rejected by EF tests. This is service-level evidence.

Frontend commands from frontend/v-gpt-console
- npm.cmd run test (22 passed, exit 0), npm.cmd run typecheck (exit 0), npm.cmd run build (initial EPERM exit 1, retry and final build exit 0).
- Existing five tabs retained. Added detail, history, decision reasons, action eligibility, bootstrap request and grant ID binding. Client tests use mocked HTTP.
- node tests/q04-browser.cjs (exit 1). Chrome exited before DevTools opened. Edge reached the isolated account guard. The runner covers login, navigation, reload and inbox smoke checks only. No browser journey, privileged browser writes, visual comparison or live session accepted. The isolated Development API on HTTPS port 7443 failed before startup. dotnet dev-certs https --check --trust found no valid certificate in this context. The sandbox LOCALAPPDATA differs from the normal user directory. The existing user key directory is readable via its full path. Key decryption and session issuance remain unverified. Use the trusted Windows host and isolated HTTPS frontend on port 3443 with a legitimate isolated member account. Confirm the host database independently before browser testing.

## Q-04 browser acceptance rerun

All five steps (33, 34, 44, 151, 152) remain Blocked. Q-11 policy and legitimate authority, production bootstrap evidence, generic resource ownership and browser acceptance remain open.

Fresh regression results from backend, exit 0 for each
- Visual Studio 18 Community MSBuild.exe Vgpt.sln /verbosity:quiet /p:UseSharedCompilation=false
- dotnet test tests/Vgpt.UnitTests --no-build (13 passed)
- dotnet test tests/Vgpt.SecurityTests --no-build (8 passed)
- dotnet test tests/Vgpt.IntegrationTests --no-build (50 passed including isolated approval, scope, fixture bootstrap, audit and concurrency scenario)
- Frontend from frontend/v-gpt-console ran npm.cmd run test (22 passed), npm.cmd run typecheck (0), npm.cmd run build (EPERM exit 1 then retry exit 0). No failed or skipped automated tests in the final suites.

The isolated database vgpt_q04_test_1a377f93 had 5 migrations and 18 public tables including history before and after. Credential rows went from zero to one through an ephemeral random Development registration with no company membership. No migration, reset or vgpt_dev write. No real privileges enabled.

dotnet dev-certs https --check --trust returned 1. The sandbox lacked a valid default certificate. The existing localhost PEM from the earlier frontend verified against the previously identified mkcert CA. Kestrel used its existing PEM paths and the Windows user key directory via process configuration. Node 24.22.2 used NODE_EXTRA_CA_CERTS with that CA. No trust store or ACL changes. On localhost HTTPS port 7443 a Node fetch probe exited 0. Health and ready 200, anonymous API and BFF approvals 401, login without CSRF 400, CSRF 200, registration 201, login 200, Secure HttpOnly cookie, me twice 200, approvals 200, logout 204 and me 401.

node tests/q04-browser.cjs exited 1 on Chrome 158.0.8127.108 (process exit 4294930433 before DevTools port, underlying cause unresolved) and Edge 159.0.4402.72 (isolated account guard). A separate Edge CDP probe with a fresh profile reached the HTTPS frontend on localhost port 3443. Node received login 200 but Edge reported net::ERR_CERT_AUTHORITY_INVALID. No bypass. Zero browser journeys passed. No application screenshots, visual, accessibility, session or privileged UI acceptance. The current runner only covers navigation and session smoke checks. Resume under a Windows browser identity trusting the verified local CA with dedicated isolated requester and reviewer fixtures. Do not enable live Q-11 authority based on fixture results.

### Normal Windows browser runner preflight
Created tools/q04/Run-Q04-BrowserAcceptance.ps1. In the Codex Windows context the script stopped with internal exit 2 at certificate verification (PartialChain, RevocationStatusUnknown, OfflineRevocation). Evidence in outputs/q04-browser-acceptance/20261222-154841-583/results.json. No database connection, browser session, screenshots or privileged changes in this attempt. Browser source syntax passed. Run the script in the normal trusted Windows session with registered isolated q04-requester and q04-reviewer accounts. The runner checks navigation, session, inbox and available detail history. Privileged changes, decision scenarios, visual and isolation review remain outstanding. Q-11 and tracker statuses unchanged.
