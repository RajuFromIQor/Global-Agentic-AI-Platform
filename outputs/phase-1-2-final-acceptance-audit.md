# Phase 1–2 Final Acceptance Audit

**Audit date:** 21 December 2026  
**Scope:** Authoritative tracker Steps 1–26  
**Formal disposition:** Phase 1 and Phase 2 are not ready for formal owner sign-off.  
**Tracker disposition:** No status was modified during this audit. Step 10 remains Completed. Step 24 remains Deferred — not completed. Phase 3 has not started.

## Current audit execution

The previously recorded acceptance review below contains row-by-row findings for Steps 1–26 and evidence collected from source, database, browser and prior automated runs. This audit rechecked the authoritative project tracker, decision register, README and that evidence report. A successful build alone is not treated as functional acceptance.

Current commands run:
- dotnet test .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false — started building and launched unit test execution, then produced no result for approximately 20 seconds. It was stopped. This invocation has no test total and is not a pass.
- dotnet vstest .\tests\Vgpt.IntegrationTests\bin\Debug\net10.0\Vgpt.IntegrationTests.dll .\tests\Vgpt.UnitTests\bin\Debug\net10.0\Vgpt.UnitTests.dll .\tests\Vgpt.SecurityTests\bin\Debug\net10.0\Vgpt.SecurityTests.dll — did not start because the expected security test assembly was absent.
- npm.cmd test — passed 12 tests in 3 files.
- npm.cmd run typecheck — passed.

The latest successful complete backend test evidence remains the prior recorded dotnet vstest run against an isolated build output: 23 integration tests, 6 unit tests and 3 security tests passed, 32 total. The focused database-backed local authentication test passed 10 tests in an earlier focused run. Those are prior test results, not results from the current dotnet test attempt.

Current test harness execution must be resolved before Phase 1/2 sign-off. Browser verification remains incomplete. A previously reported browser check found that the registration username field accepts a space while the backend rejects it. No application change is authorized by this audit.

## Audit findings
# vGPT Phase 1 and Phase 2 acceptance review

21 December 2026 · Both formal sign-offs are open · No Phase 3 work authorized

## Which plan controls

The project owner approved the [200-step tracker](../docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx) as the authoritative sequence for all future planning, implementation and progress reporting. Maintain the copy in `docs/roadmap/`. The [team roadmap](../docs/roadmap/vGPT_Master_Development_Roadmap_and_Team_Execution_Plan.docx) provides supporting engineering guidance. Its six historical phases use different boundaries. In particular, onboarding and agentic operations in those reference groups do not belong in tracker Steps 1–26. The UI specification and technical approvals remain requirements sources.

**Step 10 is Completed. Step 24 is Deferred — not completed.** The owner directed that Development must have no local email delivery provider, mock verification or simulated verification flow. A stored email address and a successful local login do not establish email ownership. Production email verification belongs to Microsoft Entra External ID. Tenant configuration and functional verification remain pending. Keep Steps 23, 25 and 26 independent of this deferral.

The owner subsequently limited changes to documentation. This review records verified behavior, defects and remaining decisions without altering implementation, registration, login, permissions, schema or migrations. No application fix or phase approval is implied.

## Tracker preservation

Compared all task rows against the source DOCX from Downloads. Both documents contain exactly 200 unique, consecutive task numbers with identical titles. All 199 other statuses match, including all of Steps 27–200. The original tracker still matches its pre-edit SHA-256 digest. The old provisional summary disagreed with the rows. The project copy counts the rows directly.

| Recorded row status | Count |
|---|---:|
| Completed | 12 |
| Approved, implementation report awaited | 3 |
| Pending Verification | 9 |
| Not Started | 175 |
| Deferred — not completed | 1 |
| **Total** | **200** |

These are recorded labels, not an acceptance percentage. In particular, the historical labels for Steps 18–20 remain in place by instruction, even though a registration report is now available. The review below records current evidence separately.

## Evidence key

All paths are relative to `vGPT/` unless specified. The step tables use the following references for files and checks. No step changed database objects or existing user records. The only changes are the documentation listed at the end.

- **A** · [Decision register](../docs/architecture/vgpt-architecture-decision-register.md), [enterprise proposal](../docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md), [gap analysis](../docs/architecture/vgpt-product-wide-architecture-gap-analysis.md), [review closure](../docs/architecture/vgpt-architecture-review-closure.md), [discovery baseline](../docs/discovery/phase-0-step-4-decision-register-and-baseline.md). Checked the decision outcomes against the product vision, the UI specification §§1–3, 6–7, 12–13, execution plan §§2–5, 11 and 14, and the owner instructions. The Step 1 review is in the parent workspace’s `docs/discovery/`. Review covered the discovery, frontend design, architecture and database records, implementation reports and prior test limitations.
- **I** · [Q-03](q-03-identity-decision-closure.md), [Q-04](q-04-authorization-decision-closure.md), [Q-12](q-12-audit-policy-decision-closure.md), [AUTH-01](entra-external-id-production-authentication-decision-closure.md), [authentication architecture](final-authentication-architecture.md) and [Development registration report](development-registration-implementation-report.md). Prior reports are dated snapshots.
- **D** · [Database proposal](../docs/database/vgpt-database-design.md), [audit FK closure](mvp-audit-schema-decision-closure.md), `backend/src/Vgpt.Infrastructure/{VgptDbContext,DesignTimeDbContextFactory,AuditWriter}.cs`, `Persistence/Migrations/` and the live read-only checks below. The 46-table proposal is separate from the implemented core.
- **B** · `backend/Vgpt.sln`, `global.json`, `src/Vgpt.Api/{Program,LocalDevelopmentAuth,LocalDevelopmentAuthEndpoints,ExternalIdAuthEndpoints,DatabaseReadinessProbe}.cs`, `Properties/launchSettings.json`, settings and User Secrets presence checks. Tested the built unit, integration and security assemblies from `backend/tests/`.
- **F** · `frontend/v-gpt-console/` package manifest, lockfile, `next.config.ts`, `middleware.ts`, `components/layout/{console-app,shell,external-auth-pages}.tsx`, `services/{auth-client,auth-context,demo-context,registration-flow}`, `features/dashboard/dashboard.tsx` and `tests/`. See automated checks, browser observations and defects below.
- **T** · The row comparison above, owner approval of the master sequence and explicit Step 24 deferral. The tracker, decision register and READMEs record these changes.

## Phase 1 · Product and Architecture Foundation

The following assessments describe the verification boundary for each item. They do not overwrite tracker statuses. Product scope and platform architecture are distinct from rollout of organization, project, permission, workflow or agent management.

| Step and original task | Existing state and initial gap | Work performed and evidence | Review result and remaining requirement |
|---|---|---|---|
| 1 · Finalize product requirements and scope | Global multi-tenant agent platform. Software development is one use case. Release scope is narrower than the vision. | A, T. Compared the README, approved vision and specification and corrected the outdated project overview. | Partially completed. Q-07 release boundary still needs an exact outcome. |
| 2 · Finalize multi-tenant, multi-company architecture | ARCH-01 defines company as tenant. Membership and access are separate. | A, D, B. Verified ownership keys and active membership filters in both endpoint paths. | Completed and verified for the architectural principle. No live multi-company isolation claim. |
| 3 · Finalize multiple-project architecture | A tenant can have multiple independent projects. | A, D. Verified tenant/project composite relationships, scoped membership links and ARCH-02 isolation direction. | Completed and verified for the ownership model. Layer C provisioning details remain open under ARCH-03. |
| 4 · Finalize technology stack | Owner confirmed the .NET stack, Next.js frontend and Microsoft Agent Framework for a later phase. | A, B, F. Checked pinned SDK, lockfile, installed packages and builds. | Completed and verified for the current stack. No cloud provider or model dependency selected. |
| 5 · Finalize system architecture and component boundaries | Shared control plane, separate Layer C, human and workload identities. API proposals predate the backend. | A, B, F. Verified actual API boundaries below and separation of frontend, API, application, domain and infrastructure. | Partially completed. ARCH-02/03 isolation and lifecycle, ARCH-04 precedence, contracts and deployment authority remain unresolved. |
| 6 · Finalize database architecture | Approved 12-table core and later Development credential extension. | D, B. Compared model, migration history, catalog and constraints. | Partially completed. Core verified. ARCH-09 and wider data design remain unapproved. No schema change needed for this review. |
| 7 · Finalize authentication and authorization architecture | Q-03, AUTH-01, Q-04 cover identity, five roles, least privilege and no automatic grants. | I, B. Checked cookie versus bearer boundaries, Development isolation and provider configuration. | Completed and verified for those decisions. Permission semantics, token handling and Production deployment choices remain open. |
| 8 · Finalize agent and orchestrator architecture | ARCH-05/06 establish a central coordinator, specialized agents, dependencies, retries, handoffs and approval checkpoints. | A. Compared the workflow and agent proposals with recorded outcomes. | Blocked on agent contracts, retry/recovery semantics, workflow format Q-09 and authority for protected actions Q-11. No runtime implementation in this scope. |
| 9 · Finalize security and governance requirements | Explicit access, separate audit streams and protected actions have baseline decisions. | A, I, B, D. Checked model and audit guards, active-user filters, status of Q-11/12. | Partially completed. Detailed protected-action rules, grants, retention review and operating responsibility remain open. |
| 10 · Approve master development roadmap | Original status Completed. The team document previously called itself authoritative. | T. Applied the owner's explicit sequencing decision and verified the original titles and numbering. | Completed and verified. Step 10 remains Completed. Formal phase acceptance is separate. |

**Phase 1 gate remains open.** The owner has not accepted the outstanding detailed decisions or signed the phase. The independent Phase 2 evidence below is a review of existing work and does not finalize the phase.

## Phase 2 · Platform Foundation and Authentication

| Step and original task | Existing state and initial gap | Work performed and evidence | Review result and remaining requirement |
|---|---|---|---|
| 11 · Create frontend application | Next.js 15, React 19, TypeScript and existing routes. Prior build evidence included an output lock. | F. Compared installed versions with lockfile, ran frontend checks and anonymous HTTPS navigation. | Completed and verified for the foundation. Build directory reliability and validation findings are below. |
| 12 · Create ASP.NET Core backend | Seven projects with API, application, domain, persistence and tests. | B. Built all seven projects and ran all three test assemblies. | Completed and verified. No package upgrade. |
| 13 · Configure PostgreSQL | Local Development configuration and User Secrets. Prior reports had connectivity blockers. | B, D. Confirmed local server version, connection, secrets presence and actual readiness. | Completed and verified for local Development. |
| 14 · Configure Entity Framework Core | Npgsql runtime context and design-time factory. | B, D. Verified shared User Secrets ID, model tests, live query and pending-model check. | Completed and verified for the current model. |
| 15 · Create initial database schema and migrations | InitialMvp plus a separately approved extension. | D. Inspected migration bodies, history and table count. | Completed and verified for the approved core. No migration was applied during this review. |
| 16 · Implement backend health and readiness endpoints | Liveness and EF query probe exist. | B. Live HTTPS 200 on both endpoints. Success and unavailable responses exercised in integration tests. | Completed and verified. The 503 probe failure test uses an injected failing probe, without stopping PostgreSQL. |
| 17 · Implement authentication foundation | Development cookie BFF and bearer APIs, Production OIDC and bearer handlers. | B, I. Verified schemes, PKCE, secure cookie, CSRF, token validation settings and Production negative tests. | Partially completed. General Production token acquisition/forwarding, durable key deployment, user versus workload handling and provider portability need evidence. |
| 18 · Implement Development-only user registration | Existing guarded form and serializable transaction with duplicate checks. | F, B, D. Reviewed actual registration code. Verified CSRF and four invalid input rejections. Exercised form and failure behavior. | Partially completed. Native username validation failed. Fresh successful registration, competing duplicates and integrated redirect still need a controlled run. |
| 19 · Create development_user_credentials table and migration | Credential table and incremental migration already exist. | D. Verified installed migration, PK, FK and both unique indexes against PostgreSQL. | Completed and verified. No schema change. |
| 20 · Implement secure password hashing | Registered credentials use ASP.NET Core PasswordHasher. | B, D. Model and hash test plus rollback-only PostgreSQL hash verification. | Completed and verified for the hash mechanism. No existing user's password or hash was retrieved. |
| 21 · Implement Development login using individual credentials | Lookup uses normalized username or email and active local issuer/subject. | B. Tested both identifiers with a temporary hashed account, wrong password, authenticated profile and protected lists. | Completed and verified at the API level. Fresh registration-to-browser login remains open. |
| 22 · Implement logout and session management | Local session dictionary, bearer token, secure cookie and CSRF-protected logout. | B, F. Verified request persistence, fresh CSRF on logout and subsequent denial. Reviewed refresh, expiry and storage paths. | Partially completed. Browser refresh, session expiry, restart and workspace isolation need additional acceptance evidence. |
| 23 · Implement forgot-password functionality | Production recovery entry and hosted flow handoff exist. Development shows unavailability. | I, B, F. Verified public navigation and missing-provider 503. | Blocked. A configured External ID flow, actual recovery and live cancellation, expiry and reset checks are required. No local recovery has been approved here. |
| 24 · Implement Development email verification | Local registration collects an email identifier only. | T, I. Recorded the explicit deferral in the tracker, register and authentication documents. | **Deferred — not completed.** No local provider, mock or simulated verification. Production verification belongs to Entra External ID and remains unverified. |
| 25 · Integrate Microsoft Entra External ID for Production | OIDC, provider routes, claim checks and profile provisioning code exist. | B, I. Checked configuration availability, scheme isolation and fail-closed behavior. | Blocked by missing tenant/app registration, verified claims, configuration and live test access. No successful Production authentication claimed. |
| 26 · Implement authentication and session security tests | Existing tests cover CSRF, credentials, cookie/session, missing/expired/invalid tokens and Production isolation. | B, F. Ran the suites, inspected the credential test transaction and checked the running HTTPS services. | Partially completed. Positive browser journey, multi-company fixtures, expiry/restart and live External ID remain outstanding. |

## Verification evidence

### Backend and database

- From `backend/`, ran `dotnet build .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:OutDir=<isolated-output>\` with the pinned .NET SDK 10.0.405. All seven projects built with zero warnings and zero errors.
- Ran `dotnet vstest` against the new `Vgpt.IntegrationTests.dll`, `Vgpt.UnitTests.dll` and `Vgpt.SecurityTests.dll` in that output. **32 passed, 0 failed, 0 skipped** (23 integration, 6 unit, 3 security). VSTest used a user-private temporary directory for artifacts. The runner emitted a fallback notice.
- `LocalDevelopmentAuthenticationTests.Registered_account_can_use_username_and_email_without_configured_local_secrets` creates a credential fixture directly in an uncommitted transaction. It exercises real PostgreSQL reads, password verification, cookie sign-in, current user, bearer validation, empty permitted lists and logout. It bypasses the registration HTTP handler. The transaction rolled back. The post-run check found zero matching temporary credentials. Other tests include `Explicitly_short_signing_key_keeps_login_unavailable`, `Session_persists_between_requests_and_logout_invalidates_server_side_state` and `Local_authentication_route_is_not_available_outside_development`.
- Ran `.\.tools\dotnet-ef.exe migrations has-pending-model-changes --no-build --project .\src\Vgpt.Infrastructure --startup-project .\src\Vgpt.Api`. EF reported no model changes since the last migration. This compares the model to its snapshot. The separate live catalog check confirms the named tables, constraints and history, without asserting full physical equivalence of every SQL expression.
- Read-only PostgreSQL inspection found version 19.0 on loopback, database `vgpt_dev`, 13 application tables plus EF history and both `20261218211807_InitialMvp` and `20261219081132_AddDevelopmentUserCredentials` recorded at EF 10.0.15. The credential table has a user-ID primary key, validated FK to users, and unique indexes on normalized username and email. Before and after checks showed one user, one credential, five baseline roles, zero companies, projects, company/project memberships, platform assignments and grants. No existing user or credential was edited. Normal audit activity continued. No audit history was cleared.
- Runtime configuration takes `ConnectionStrings:Vgpt` first, then `VGPT_DB_*`. The design-time factory reads the individual database settings from environment variables before the same User Secrets store. Database user and password keys were present in User Secrets and absent from the checking process environment. No secret values are recorded. No migration or data reset was run.

### HTTP, session and browser checks

- The normal sandbox trust store rejected the local certificates. The API checks used the installed public ASP.NET localhost certificate as the client trust anchor. The Next.js checks used the existing local development CA. The isolated Chrome session pinned the frontend certificate public key for that session after a normal browser trust failure. These checks do not certify the default trust store. No machine or application trust configuration was changed.
- `GET https://localhost:7005/health` returned 200 Healthy. `GET /health/ready` returned 200 ready through the EF Core read-only probe. The Next.js server at `https://localhost:3000` proxies same-origin `/bff/*` requests to the Development API on 7005. `GET /bff/auth/csrf` returned 200 and issued the Secure, HTTP-only antiforgery cookie. Missing CSRF on both local POSTs returned 400. An empty login with a valid CSRF header returned 401. Anonymous `/bff/auth/me` and `/bff/api/projects` returned 401.
- With valid CSRF, invalid email, invalid username, weak password and password mismatch each returned 400 at `POST /bff/auth/local-register`. No successful live account was created in this review. A successful registration is intended to return 201 without a session, followed by the two-second frontend redirect. Duplicate status 409 and the no-automatic-grant rule are supported by source inspection. The positive registration branch and duplicate races were not exercised live.
- Chrome opened the application and followed the anonymous redirect to `/login`. It reached the five-field registration form, rejected malformed email and displayed the confirmation mismatch without leaving the form after two seconds. The Development recovery notice appeared. Direct anonymous navigation to `/projects` returned to login. **One check failed**. The browser accepted a username containing a space as valid. The server rejected that input. See `components/layout/external-auth-pages.tsx` and `LocalDevelopmentAuthEndpoints.cs`.
- The API creates one in-memory signing key per Development host if the configured key is absent or empty. Signing and validation share it. Explicitly weak keys fail closed. The eight-hour server session has its own expiry and ends on process restart because the in-memory store is lost, including when a configured signing key survives. In-memory sessions require the same running host. This is a code review conclusion about restart behavior. No running service was restarted.

### Frontend

- The lockfile matched installed Next.js 15.5.31, React and React DOM 19.3.1, TypeScript 5.9.3 and Vitest 3.2.7. No package installation or upgrade was performed. Checks ran in an isolated copy of the working frontend and its installed modules to avoid replacing the running server's output.
- `npm.cmd test` passed 12 tests across `auth-client.test.ts` (4), `registration-flow.test.ts` (2) and `demo-service.test.ts` (6). They check request shape, same-origin credentials, CSRF, redirected success timing, failure and demo logic. Stubbed responses are not live identity evidence.
- `npm.cmd run typecheck` passed. `npm.cmd run lint` reported no errors or warnings from ESLint. The Next.js CLI reported a deprecation notice for the lint command. `npm.cmd run build` first failed with EPERM creating `.next/server/app/projects`. An unchanged rerun passed and generated five static pages. The transient filesystem error remains recorded.

## Outstanding acceptance boundaries

1. **Browser journey.** Complete a controlled, successful Development registration with authorized disposable data, test duplicate username and email, check that no grants were created, observe the two-second redirect, then test username login, logout, email login, wrong password, dashboard refresh, expiry, logout and denial after navigating back. Only the isolated API fixture and anonymous browser portions were verified. The existing database has no authorized company workspace. The expected result for a new user is “No company access.” A populated dashboard needs an authorized fixture. Do not provision memberships or grants to manufacture a pass.
2. **Browser storage and session handling.** Review `services/demo-context.tsx`. When auth changes to anonymous, the effect that writes demo data can run with the preceding workspace state before the reset completes. This is a potential cross-session exposure requiring a controlled two-user test and review before acceptance. No actual customer data leak was demonstrated. Also verify expiry, stale requests and what the UI shows if logout fails. Backend authorization remains decisive.
3. **Production identity.** Supply the approved External ID tenant, application registrations, hosted user flow, verification and recovery settings, issuer, API audience, delegated authorization requirements and callback/logout registrations. The expected keys are `Entra__Authority`, `Entra__PublicOrigin`, `Entra__ClientId`, `Entra__ClientSecret`, `Entra__Audience` and server-side `VGPT_BACKEND_ORIGIN`. Provide secrets only through approved secure configuration. Check `/signin-oidc` and `/signout-callback-oidc` at the selected public HTTPS origin. Confirm actual stable issuer/subject and verification semantics. Test verified and unverified identities, human versus workload isolation, token audience and scope enforcement, durable Data Protection and logout. No live registration, verification, recovery, token acquisition or login was performed against Entra.
4. **Governance.** Complete outstanding decision details and assign accountable reviewers under Q-15. No reviewer acceptance, cloud provisioning, release approval or sign-off is implied. No production credential store, local email provider, simulated verification or organization-management changes were made.

## Files changed and next action

The owner-directed changes in this review are documentation only.

- `docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx` is the verified project copy. The Downloads tracker was preserved. Its SHA-256 digest before and after review was `245ca145a5860351329c6ba4f362e0cd011d12f719c40248d7225587fdd0e0c4`. The project copy digest at publication was `fb95e5f0dc0d97239fded008c7a75f41659e6cb596323a587fc5f284df5d3ba1`.
- `docs/roadmap/vGPT_Master_Development_Roadmap_and_Team_Execution_Plan.docx` and the corresponding supporting guide in Downloads identify the tracker as authoritative. Reference work tables and historical statuses were retained. The original UI specification and development execution plan were untouched.
- `README.md`, `docs/architecture/vgpt-architecture-decision-register.md`, `backend/README.md` and `frontend/v-gpt-console/README.md` record the applicable sequence and authentication boundaries.
- Under `outputs/`, updated `authentication-integration-plan.md`, `authentication-registration-readiness-report.md`, `development-registration-implementation-report.md`, `entra-external-id-production-authentication-decision-closure.md` and `final-authentication-architecture.md`. This review is `outputs/phase-1-2-acceptance-review.md`.
- Both project DOCX packages passed ZIP and XML checks. All task rows and reference work tables were compared programmatically. Visual pagination remains unverified. The packaged renderer could not find LibreOffice and Windows denied Word automation.

**Next action.** The owner and architecture reviewers should resolve the open Phase 1 items in Steps 1, 5–6 and 8–9 and assign reviewers. Keep the authentication defects and missing live environment evidence on the Phase 2 review list. Both formal gates stay open. Step 24 remains deferred. Phase 3 has not started.


## Final continuation update (21 December 2026)

The earlier audit's record of an interrupted backend run is historical. Subsequent evidence now includes a complete backend suite result of **32 passed, 0 failed, 0 skipped** (6 unit, 23 integration, 3 security) and a successful PostgreSQL-backed authentication integration test. The frontend suite passed 12 tests; frontend typecheck and production build passed. A later full backend build, after adding a dedicated registration integration test, passed with 0 warnings and 0 errors.

The newly added registration test has not executed: VSTest's data collector could not connect to the console process before test discovery (90-second timeout); a second attempt produced no test result. Thus browser or new registration endpoint acceptance is not claimed. API readiness/liveness and the frontend login URL returned HTTP 200 in the previously verified run. A later PostgreSQL EF CLI check could not reach `127.0.0.1:5432`, so applied migration history was not freshly checked here.

Browser E2E remains unverified. No Playwright/Puppeteer/Cypress/Selenium package is installed in the project. Computer Use was explicitly discontinued. The local mkcert CA issuer was absent from the current user's Root store, and this restricted environment denied writing the store. No certificate validation bypass was used. The exact manual trust action is documented in `outputs/phase-1-2-final-test-results.md` and `outputs/phase-1-2-final-acceptance-report.md`.

The project copy of the authoritative tracker has been reconciled using the current evidence; it records 15 Completed, 10 Pending Verification, 2 Blocked, 172 Not Started and 1 Deferred — not completed (200 total). Steps 1–26: 15 Completed, 8 Pending Verification, 2 Blocked, 1 Deferred. Step 10 remains Completed, Step 24 remains deferred, and no formal Phase 1/2 sign-off or Phase 3 start is recorded. The earlier statement that tracker status was untouched describes the audit snapshot at that time; the later reconciliation is documented separately in `outputs/phase-1-2-change-log.md`.

Do not recommend sign-off until the pending trusted browser journey, focused test execution, current migration-history verification, and Phase 1 architecture closure are addressed. Production authentication acceptance also requires the actual Entra External ID environment and configuration.

## Certificate trust follow-up (21 December 2026)

Owner-provided PowerShell output confirms the existing localhost ASP.NET Core development certificate was found and successfully trusted. This resolves the prior manual certificate-trust action as reported by the owner. The Codex execution environment then attempted standard TLS-validated requests to the API readiness, API liveness and frontend login URLs, but loopback socket access was denied; the requests did not establish service reachability. No TLS-validation bypass was used. Browser E2E remains unverified, and tracker statuses remain unchanged pending functional evidence.

### Certificate scope clarification

The owner-trusted .NET certificate is distinct from the frontend certificate generated by Next.js/mkcert. The mkcert CA had previously been found absent from the current-user Root store. The ASP.NET trust output does not resolve that frontend certificate trust finding. Keep the frontend trust/browser acceptance pending until the existing mkcert CA is trusted in the user store and the browser opens the site without certificate warnings.

## Owner verification: frontend CA trust

The owner supplied PowerShell evidence that the cached mkcert executable reported its CA already installed and that the expected CA thumbprint is present in the current-user Root store. Frontend CA trust is therefore recorded as verified from owner-provided evidence. This does not change authentication/browser-related tracker statuses; browser end-to-end behavior remains untested.
