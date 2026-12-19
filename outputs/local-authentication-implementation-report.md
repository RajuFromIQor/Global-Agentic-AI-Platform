# vGPT Local Authentication Implementation Report

**Later owner direction (2026-12-19, AUTH-01):** This report documents only the Development-only environment-variable local login implementation. Production registration/authentication is approved to use Microsoft Entra External ID; Production password storage, verification and recovery belong to External ID. The Production External ID integration is not implemented or configured by this local-authentication work. The approved 12-table schema and no-membership/no-role-on-registration rules remain in force.

## Summary

Implemented a Development-only local credential flow in the existing ASP.NET Core API and connected the existing Next.js login screen through same-origin `/bff` rewrites. The browser receives an HTTP-only session cookie and user/membership JSON only. A dedicated signed development JWT is kept in an in-memory server session store and is used only for calls to the existing bearer-protected resource APIs.

The existing Microsoft Entra OIDC configuration, bearer validation, API routes, database schema, migrations and screen layout were preserved. No role, tenant membership, project membership or permission grant is created during local sign-in.

## Files changed

Backend:

- `backend/src/Vgpt.Api/Program.cs` — local Development-only bearer scheme selection, strict local issuer/audience/signature/lifetime validation, browser BFF cookie policy, and Development-only endpoint mapping. The existing Entra OIDC and bearer configuration remains in place.
- `backend/src/Vgpt.Api/LocalDevelopmentAuth.cs` — environment-backed credentials, constant-time credential comparison, dedicated local JWT creation, in-memory session store and user-profile provisioner.
- `backend/src/Vgpt.Api/LocalDevelopmentAuthEndpoints.cs` — CSRF token, local login, session/current-user, logout and tenant/project BFF proxy endpoints.
- `backend/tests/Vgpt.IntegrationTests/LocalDevelopmentAuthenticationTests.cs` — focused tests for valid/invalid/missing credentials, cookie attributes, session/logout behavior, bearer rejection, Development-only exposure and preserved Entra settings.

Frontend:

- `frontend/v-gpt-console/next.config.ts` — same-origin `/bff/*` rewrite to the configured local API origin.
- `frontend/v-gpt-console/middleware.ts` — updated explanation; middleware remains non-authoritative and does not grant access.
- `frontend/v-gpt-console/services/auth-client.ts` — same-origin session requests; no bearer-token handling.
- `frontend/v-gpt-console/services/auth-context.tsx` — session/user state, sign-in/out and periodic/focus revalidation. It contains no credential or access-token state.
- `frontend/v-gpt-console/services/demo-context.tsx` — authenticated company/project context comes from active membership API responses; authenticated state does not load or persist seeded demo data.
- `frontend/v-gpt-console/components/layout/providers.tsx` — auth context wiring.
- `frontend/v-gpt-console/components/layout/console-app.tsx` — login gate and no-membership empty state.
- `frontend/v-gpt-console/components/layout/shell.tsx` — existing login layout now uses username/password, loading/error states and session logout; removed the demo administrator profile display.
- `frontend/v-gpt-console/app/globals.css` — login form styles consistent with the existing layout.
- `frontend/v-gpt-console/tests/auth-client.test.ts` — verifies same-origin cookie requests and that client results contain no password or bearer/refresh token.

This task changed the behavior inside the existing login and shell components but did not recreate the screens.

## Implemented flow and security

1. `GET /bff/auth/csrf` issues an antiforgery request token and an HTTP-only, Secure, SameSite=Lax CSRF cookie.
2. `POST /bff/auth/local-login` is mapped only in ASP.NET Core `Development`, validates the antiforgery token and compares configured credentials on the server. Invalid or missing credentials return the same empty `401` response.
3. A successful login creates/resolves only the local `users` profile. It does not assign roles, tenant memberships, project memberships or permission grants.
4. The API creates a signed local-development JWT with its own issuer and audience, stores it with an opaque random session ID in a process-memory session store, and sets the existing `__Host-vgpt.session` cookie with `HttpOnly`, `Secure`, `SameSite=Lax`, `Path=/` and no `Domain` attribute.
5. The frontend follows with `/bff/auth/me`, `/bff/api/tenants` and `/bff/api/projects`. The BFF uses the stored bearer token to call the existing protected API routes. The token is not included in any browser response, React state, web storage or logs.
6. Existing API tenant/project queries still require active membership (and project queries also require active tenant membership). A signed-in user with no active company membership sees an empty access state.
7. Logout removes server-side session/token state and clears the cookie. Session state expires after eight hours and is revalidated at application load, browser focus and every five minutes.

The BFF proxy currently exposes only the existing tenant and project list APIs. Other console data/screens retain their existing demo implementation; this task does not implement the resource APIs.

## Environment variables

Required by the Development API process:

- `VGPT_LOCAL_AUTH_USERNAME`
- `VGPT_LOCAL_AUTH_PASSWORD`
- `VGPT_LOCAL_AUTH_SIGNING_KEY` — at least 32 UTF-8 bytes; generate a fresh random value for local use.

Existing database settings must also be available to that same API process (`VGPT_DB_USER`, `VGPT_DB_PASSWORD`, and optional `VGPT_DB_HOST`, `VGPT_DB_PORT`, `VGPT_DB_NAME`). The API defaults to loopback host, PostgreSQL port 5432 and database `vgpt_dev`. No values were read into this report.

Optional local endpoint origins:

- `VGPT_LOCAL_API_BASE_URL` — defaults to `http://localhost:5119/` for the BFF's server-side resource API calls.
- `VGPT_BACKEND_ORIGIN` — Next.js rewrite target; defaults to `http://localhost:5119`.

The existing `http` launch profile binds loopback port 5119. The existing `https` profile uses port 7005, but the ASP.NET development certificate check in this execution environment reported no trusted certificate. Use the loopback HTTP profile for the local flow unless the certificate is trusted and both origins are configured to HTTPS. The API rejects non-HTTPS local sign-in from non-loopback hosts.

## PowerShell setup and launch

Use one PowerShell window for the API. Enter the username and password interactively; the password prompt is masked. Generate the signing key in memory. Do not print these environment variables or paste their values into chat or source files.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:VGPT_LOCAL_AUTH_USERNAME = Read-Host 'Local development username'
$securePassword = Read-Host 'Local development password' -AsSecureString
$passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try {
    $env:VGPT_LOCAL_AUTH_PASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
    $securePassword.Dispose()
}
$signingBytes = [Security.Cryptography.RandomNumberGenerator]::GetBytes(48)
$env:VGPT_LOCAL_AUTH_SIGNING_KEY = [Convert]::ToBase64String($signingBytes)
[Array]::Clear($signingBytes, 0, $signingBytes.Length)
$env:VGPT_LOCAL_API_BASE_URL = 'http://localhost:5119/'
Set-Location 'C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\backend'
dotnet run --project .\src\Vgpt.Api\Vgpt.Api.csproj --launch-profile http
```

Ensure the existing `VGPT_DB_USER` and `VGPT_DB_PASSWORD` variables are also set in that PowerShell process before starting the API. The command above does not display or alter their values.

In a second PowerShell window:

```powershell
$env:VGPT_BACKEND_ORIGIN = 'http://localhost:5119'
Set-Location 'C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\frontend\v-gpt-console'
npm run dev -- --hostname localhost --port 3000
```

Open **http://localhost:3000/login**. These local credentials are separate from Microsoft Entra credentials.

After both processes are running, the read-only PostgreSQL readiness check is:

```powershell
Invoke-RestMethod -Uri 'http://localhost:5119/health/ready' -TimeoutSec 5
```

## Validation results

| Validation | Result |
| --- | --- |
| `dotnet build Vgpt.sln --no-restore -m:1 -v:minimal -p:UseSharedCompilation=false -p:BaseOutputPath=bin\local-auth-build\ -p:UseAppHost=false` | **Passed** — solution and all three test projects built; 0 warnings, 0 errors. Target framework is .NET 10. |
| `npm run typecheck` | **Passed**. |
| `npm test` | **Passed** — 8 tests across 2 files. |
| `npm run build` | **Passed** — Next.js production build. |
| Backend unit/integration/security test execution | **Blocked by test runner** — VSTest could not connect to its spawned testhost. The full solution run aborted after 90 seconds; a focused integration run reproduced the failure with `VSTEST_CONNECTION_TIMEOUT=10`. The new backend tests compiled but did not execute; no backend test pass is claimed. |
| PostgreSQL/API readiness from this execution environment | **Not verified here** — a single GET to `http://127.0.0.1:5088/health/ready` failed with `HttpRequestException`. The project owner had previously reported HTTP 200; this environment cannot reach that local host/API. No credentials were available in the Codex process environment. |
| Actual browser login/logout | **Not run** — local auth and database environment variables are not available to this execution process, the local API is unreachable here, and the HTTPS development certificate is not trusted in this environment. |

The new backend test source covers valid login response/cookie attributes, generic invalid and missing-credential responses, current-user access, session persistence, logout invalidation, missing/invalid/expired bearer tokens, production non-exposure and preservation of Entra OIDC/bearer options. Because VSTest could not connect to testhost, these remain compiled tests rather than executed evidence.

## Database, Entra and scope preservation

- No database schema, migration, seed, DDL or database object was changed or created.
- No permission grants, roles, tenant memberships or project memberships were added.
- Existing tenant/project resource API filters remain unchanged.
- Microsoft Entra OIDC Authorization Code + PKCE, `SaveTokens=false`, cookie scheme and strict Entra bearer validation remain configured. New tests assert those options but could not execute due to the testhost issue.
- The local credential endpoint and local bearer handler are registered only when the ASP.NET Core environment is `Development`; the local form is rendered only in a Next.js development build. No production local-auth bypass was added.
- No packages were installed, no cloud resources provisioned and no frontend layout/screens were recreated.

## Remaining blockers and next actions

1. Configure the three local-auth environment variables and existing PostgreSQL credentials in the PowerShell process that launches the API, then start the API with the `http` launch profile and the frontend with the commands above.
2. From that same host, verify `GET /health/ready` returns HTTP 200, then test login, refresh, logout and post-logout access in a browser at `http://localhost:3000/login`.
3. Resolve the VSTest testhost connection restriction in the test execution environment and run `dotnet test Vgpt.sln` so the compiled backend tests produce actual results.
4. If HTTPS is required for local browser-to-BFF traffic, trust the existing ASP.NET development certificate and configure both `VGPT_BACKEND_ORIGIN` and `VGPT_LOCAL_API_BASE_URL` to the HTTPS launch origin before testing. Until that certificate is trusted, keep the HTTP API bound to loopback only.

The implementation is ready for host-side verification, but live database readiness and browser login/logout are not confirmed from this Codex execution environment.
