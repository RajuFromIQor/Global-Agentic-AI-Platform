# Q-04 Approval Engine Implementation Report

## Summary

Implemented a persisted approval request/review lifecycle and wired authenticated API and same-origin BFF endpoints. Approved requests can execute role and permission mutations in the same serializable database transaction as approval consumption and audit recording, but only when both `Q04:PrivilegedExecutionEnabled` and `Q11:AuthorityConfigurationEstablished` are explicitly true. Both are absent by default. The test suite enables these flags only in in-memory test configuration against the isolated Q-04 test database.

The production authority configuration is not established and must remain disabled. No real approver or owner approval is claimed.

## Files changed

- `backend/src/Vgpt.Domain/Entities.cs` — added `ApprovalRequest` and `ApprovalReview` entities.
- `backend/src/Vgpt.Infrastructure/VgptDbContext.cs` — added the two sets, constraints, relationships and indexes.
- `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261222001507_Q04PersistedApprovalWorkflow.cs` and `.Designer.cs` — forward migration for the request and review tables.
- `backend/src/Vgpt.Infrastructure/Persistence/Migrations/VgptDbContextModelSnapshot.cs` — updated snapshot.
- `backend/src/Vgpt.Api/ApprovalWorkflowService.cs` — lifecycle, eligibility checks, scoped transactional execution, audit records and fail-closed configuration gates.
- `backend/src/Vgpt.Api/ApprovalWorkflowEndpoints.cs` — authenticated API and cookie/antiforgery-protected BFF endpoints.
- `backend/src/Vgpt.Api/Program.cs` — service registration and endpoint mapping.
- `backend/tests/Vgpt.IntegrationTests/RoleManagementDatabaseTests.cs` — controlled PostgreSQL lifecycle and mutation assertions.
- `backend/tests/Vgpt.UnitTests/DatabaseModelTests.cs` — model inventory now includes both approval tables.
- `frontend/v-gpt-console/services/auth-client.ts` — approval request, decision, cancel, execute and list calls.
- `frontend/v-gpt-console/features/settings/role-management.tsx` — approval request controls and reviewer inbox in the existing access-management screen.

## Implemented behavior

- States: pending, approved, rejected, expired and cancelled.
- One-hour expiry; rejection and cancellation require a reason; only the requester can cancel a pending request.
- Requester, target and reviewer separation; reviewers need current active account, exact-scope membership (for tenant/project scope) and an active exact-scope authority grant.
- Platform actions require two distinct eligible reviewers. Other scopes require one.
- Pending duplicates are constrained in PostgreSQL. Decision and execution use serializable transactions and row locks. Executed approvals cannot replay.
- Approval consumption, role/permission mutation and success audit are committed together.
- Exact scope and current authority are rechecked when executing. Self-target, self-review, self-assignment, cross-scope, inactive membership, stale authority and actor-ceiling checks fail closed.
- API routes use `AuthenticatedApi`; browser routes use `BrowserSession` and antiforgery validation.
- Every successful execution and most lifecycle/authorization denials are audited in the platform or tenant/project stream with actor, target, scope, action, outcome and correlation data.
- Company Admin assignment remains blocked because the application has no persisted trustworthy verified-identity evidence for an arbitrary target. The bootstrap execution path returns `verified_bootstrap_evidence_unavailable`.
- Resource-scoped permission changes remain blocked because the codebase has no trustworthy generic resource ownership source.

## Database migration and preservation

Migration `20261222001507_Q04PersistedApprovalWorkflow` adds `approval_requests` and `approval_reviews`, including status/scope/expiry/rejection checks, foreign keys and indexes. It was applied only to `vgpt_q04_test_1a377f93` using `dotnet ef database update`; the migration inventory then listed all four migrations through this migration. No command targeted `vgpt_dev`. No existing production or development records were deleted or reset. Test fixtures in the isolated database are retained.

## Verification results

- Backend API MSBuild command: `MSBuild.exe .\src\Vgpt.Api\Vgpt.Api.csproj -verbosity:minimal` — passed, exit 0.
- Backend solution was also built with Visual Studio MSBuild during test compilation; all API and test projects compiled without errors.
- `dotnet test .\tests\Vgpt.UnitTests\Vgpt.UnitTests.csproj --no-build --logger "console;verbosity=minimal"` — 11 passed, 0 failed, 0 skipped.
- `dotnet test .\tests\Vgpt.SecurityTests\Vgpt.SecurityTests.csproj --no-build --logger "console;verbosity=minimal"` — 8 passed, 0 failed, 0 skipped.
- `dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --logger "console;verbosity=minimal"` (isolated DB environment) — 50 passed, 0 failed, 0 skipped.
- Focused `RoleManagementDatabaseTests` — 1 passed, 0 failed, 0 skipped. It verifies request creation, exact-scope denial, self/target review denial, eligible reviewer approval, replay rejection, cancellation, rejection, expiry, default-disabled execution, authorized role assignment/revocation, permission grant/revocation, two-reviewer platform quorum and platform audit stream.
- `npm.cmd run test` — 4 files / 21 passed.
- `npm.cmd run typecheck` — passed.
- `npm.cmd run build` — passed.

The integration web-host tests emitted existing Development Data Protection key-ring access-denied warnings. Their test assertions passed, but this report does not claim a clean live browser cookie/session run. No browser acceptance was performed.

## Remaining blockers and exact status

1. **Q-11 owner decision:** identify the protected-operation inventory and confirm reviewer authority, review quorum, expiry and reviewer assignment policy. The implementation defaults are conservative recommendations, not owner approval.
2. **Legitimate authority configuration:** establish the real reviewer authority process and explicitly configure both gate values only after that process is verified. They are not configured by this change.
3. **Company Admin bootstrap:** establish a trustworthy verified-identity evidence source and legitimate bootstrap authority. Until then the operation is denied.
4. **Resource ownership:** implement only after a trustworthy resource ownership model exists.
5. **Live production Entra, authorized-user and browser validation:** not performed; do not infer from database fixtures.

Steps 33, 34, 44, 151 and 152 remain **Blocked**. No roadmap status was changed because production authority, bootstrap identity and full acceptance evidence remain outstanding. Phase 1/2 sign-off remains open; no Phase 3 work began. No Git commands were run.

## Continuation verification — persisted reviewer assignments and recovered migration sequence

The approval migration sequence is now consistent in source and in the isolated database:

1. `20261222001507_Q04PersistedApprovalWorkflow` creates `approval_requests` and `approval_reviews`.
2. `20261222005253_Q04ApprovalReviewerAssignments` creates `approval_reviewer_assignments`.

The accidental duplicate `20261222005347_Q04ApprovalReviewerAssignmentModelSync` source migration was removed because it repeated the same `CREATE TABLE`. The historical designer for the first migration excludes the later reviewer-assignment entity; the model snapshot includes all current approval entities. EF reports no pending model changes.

At the start of this continuation the source for the already-applied `20261222001507_Q04PersistedApprovalWorkflow` migration was missing. Its migration source was restored from the current EF mappings and approval model, retaining the migration ID already present in the isolated database. The former source file was unavailable for byte-for-byte comparison. Read-only database checks confirmed the persisted approval columns, FK/check constraints, indexes (including `NULLS NOT DISTINCT` pending-request uniqueness), all three approval tables, and history row. The restored migration was not re-applied to the database; only the pending reviewer-assignment migration ran.

### Current continuation evidence

- Visual Studio MSBuild solution build: passed, exit 0.
- Unit tests: 13 passed, 0 failed, 0 skipped, exit 0.
- Security tests: 8 passed, 0 failed, 0 skipped, exit 0.
- Full integration tests against `vgpt_q04_test_1a377f93`: 50 passed, 0 failed, 0 skipped, exit 0.
- Focused PostgreSQL `RoleManagementDatabaseTests`: 1 passed, 0 failed, 0 skipped, exit 0. It verified pending/approved/rejected/cancelled/expired lifecycle paths, self/target and scope denials, eligible reviewers, approval replay denial, default-off execution, successful authorized role assignment/revocation and permission grant/revocation, and two concurrent attempts to execute one approval producing exactly one success and one conflict. Platform execution required two distinct eligible reviewers. Test fixtures were inserted only in the isolated test database.
- EF migration inventory against the isolated database: all five migrations listed as applied, including the reviewer-assignment migration. Read-only SQL confirmed `approval_requests`, `approval_reviews`, and `approval_reviewer_assignments` exist.
- EF model check: “No changes have been made to the model since the last migration.”
- No command in this continuation targeted `vgpt_dev`; no database was reset or dropped.

The first focused integration attempt failed before exercising approval behavior because the retained isolated database already contained the global platform authority grant from an earlier test run. The fixture now reuses that matching existing grant rather than reinserting the unique row. A subsequent concurrent-consumption test exposed PostgreSQL serialization failures (SQLSTATE 40001) escaping the service as exceptions. The service now retries only database-only approval state transitions after serialization/unique conflicts, clearing rolled-back EF tracked state before re-reading the row lock; replay remains rejected by the persisted terminal state. The focused test and full integration suite then passed. The fixture does not remove or rewrite existing records.

Frontend source was not changed in this continuation. The prior recorded frontend checks (21 tests passed, typecheck passed, production build passed) remain the latest frontend evidence.

The underlying Q-11 owner authority configuration and trustworthy Company Admin bootstrap evidence remain unset. No privileged execution configuration is enabled outside test-only in-memory test setup. Steps 33, 34, 44, 151 and 152 therefore remain **Blocked**, not Completed.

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
