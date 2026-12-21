# vGPT Phase 1–2 Final Acceptance Report

**Review date:** 21 December 2026  
**Scope:** Authoritative master tracker Steps 1–26  
**Decision:** Do **not** recommend formal Phase 1 or Phase 2 sign-off. Phase 3 has not started.

## Acceptance outcome

There is credible evidence for the platform foundation and Development authentication at the API and automated-test levels. The last completed backend run passed 32/32 tests, the frontend suite passed 12/12, typecheck and production build passed, and health/readiness checks returned HTTP 200. The latest backend build, including the newly added registration integration test, also succeeded with 0 warnings and 0 errors.

Acceptance remains incomplete because there is no trusted browser E2E result, the new registration endpoint integration test did not execute, live PostgreSQL migration history was not rechecked in this execution environment, and Production Entra External ID is not configured for live verification. These gaps prevent claims that registration-to-login, browser session persistence, logout, protected-route behavior, or Production identity have passed end to end.

## Verified acceptance evidence

- Backend suite: 32 passed, 0 failed, 0 skipped in the last complete run (6 unit, 23 integration, 3 security), including a PostgreSQL-backed authentication integration test.
- Backend build after the added registration test: passed, 0 warnings, 0 errors.
- Frontend tests: 12 passed in 3 files.
- Frontend typecheck and production build: passed.
- API `/health/ready` and `/health`: HTTP 200 in the prior verified run.
- Frontend `/login`: HTTP 200 in a direct request. Direct HTTP status is not browser functional acceptance.
- Development local auth and approved database migration have prior verification records; this follow-up made no database changes.

## Acceptance gaps and required actions

| Area | Status | Required evidence/action |
|---|---|---|
| HTTPS trust | Blocked | Install the existing mkcert root CA and trust the ASP.NET Core development certificate from the normal Windows user session. Sandbox certificate-store write was denied. Never ignore TLS warnings. |
| Browser registration | Pending Verification | Submit a fresh registration in a trusted browser; verify success and safe duplicate/error handling. |
| Browser login and invalid credentials | Pending Verification | Verify valid sign-in and generic invalid-credential failure without token leakage. |
| Dashboard/protected routes | Pending Verification | Verify authorized dashboard access and denial/redirect behavior for anonymous users. |
| Refresh/session persistence | Pending Verification | Refresh after login and confirm session remains, using the intended secure cookie/BFF behavior. |
| Logout | Pending Verification | Log out, then verify session invalidation and protected-route denial. |
| New registration database test | Pending Verification | Run `Development_registration_creates_a_hashed_unprivileged_account_and_supports_login_and_logout` in an environment where VSTest IPC works. It compiled but was not discovered/executed here. |
| PostgreSQL migration history | Pending Verification | Read-only check via a host that can reach the configured PostgreSQL instance. Prior evidence remains, but current EF CLI connection attempt failed at localhost. |
| Entra External ID production authentication | Blocked | Provide tenant/application configuration, stable claims, redirect/logout URLs and a usable test account; run real sign-in, registration, verification and recovery tests. |
| Broader Phase 1 architecture closure | Pending | Resolve remaining architecture decisions and acceptance criteria documented in the decision register. |

## Step-by-step disposition

The authoritative tracker copy keeps these statuses for Steps 1–26:

- **Completed:** 1–4, 7, 10–16, 19–21.
- **Pending Verification:** 5–6, 8–9, 17–18, 22, 26.
- **Blocked:** 23, 25.
- **Deferred — not completed:** 24.

Status reflects the tracker copy after the evidence-based reconciliation; the per-step evidence and acceptance notes are in [the final completion report](phase-1-2-final-completion-report.md) and [the existing detailed acceptance audit](phase-1-2-final-acceptance-audit.md). Step 10 remains Completed. Step 24 remains deferred. No formal sign-off is recorded.

## Formal recommendation

- **Phase 1:** Partially Completed; **do not sign off** until remaining architecture decisions and their acceptance evidence are closed.
- **Phase 2:** Partially Completed; **do not sign off** until browser E2E, registration integration-test execution, TLS trust, and the required production identity acceptance evidence are resolved or explicitly scoped out by the owner.
- **Phase 3:** Not started; no authorization to proceed.

## Next owner action

From a normal Windows PowerShell session under the developer account, install the local mkcert root CA (`mkcert -install`) and trust the ASP.NET Core development certificate (`dotnet dev-certs https --trust`), then verify trust and open the app without bypassing browser security. After that, run the browser acceptance journey. If a VSTest-permitted environment or PostgreSQL host route is not available, provide one before treating those checks as complete. Entra live acceptance additionally requires the owner to provide/approve the intended External ID tenant and application setup.

## Owner-provided certificate update

The owner reported that Windows found and successfully trusted the localhost ASP.NET Core development certificate using `dotnet dev-certs https --check --trust` and `dotnet dev-certs https --trust`. I recorded this as owner-provided evidence, not as independently verified from the Codex execution environment. A fresh HTTPS request from this environment to the local API and frontend failed at loopback socket access, so current endpoint availability and browser E2E remain pending. Certificate trust appears addressed on the owner's host; browser-based registration, login, refresh, logout, and protected-route acceptance is now the next action.

### Certificate scope clarification

The successful `dotnet dev-certs https --trust` applies to the ASP.NET Core development certificate, not automatically to the separate mkcert CA that signed the Next.js frontend certificate. Earlier inspection found the mkcert issuer absent from the Windows current-user Root store. Thus frontend HTTPS trust and browser E2E are still pending. The owner should install/trust the existing mkcert root CA with `mkcert -install` from the same Windows account, verify the trust store, and browse without ignoring certificate warnings.

## Owner verification: frontend certificate trust

The owner confirmed the existing mkcert CA is installed and its expected thumbprint is present in the current-user Root store. The frontend certificate trust prerequisite is now owner-verified. Browser access and all login journey behaviors remain unverified until exercised in a browser without ignoring certificate warnings.
