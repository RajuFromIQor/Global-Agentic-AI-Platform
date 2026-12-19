# vGPT API and Authentication Validation Report

**Validation date:** 2026-12-18  
**Scope:** Read-only inspection and validation of the existing backend. No source, schema, migration, frontend, or test files were changed.

## Summary

The existing solution builds successfully for `net10.0` using the installed .NET 11 SDK's `latestMajor` roll-forward. The API process starts and listens, but a health request from this execution environment is blocked by its loopback socket policy. The solution test run aborts because VSTest cannot connect to its testhost; no current test pass count can be reported. The database is not reachable from this process configuration: `VGPT_DB_USER` and `VGPT_DB_PASSWORD` are not present in the execution process. Their values were not read or printed, and no database connection probe was attempted.

## Build results

- `dotnet --list-sdks` reports only SDK `11.0.101`; SDK `10.0.203` requested by `backend/global.json` is not installed. The .NET 10 runtime `10.0.16` is installed.
- `dotnet build Vgpt.sln --no-restore -m:1 -v:minimal -p:UseSharedCompilation=false` succeeded with **0 warnings and 0 errors**. The output projects target `net10.0`; this was not a build using the .NET 10 SDK.
- An initial CLI invocation failed during telemetry initialization due restricted registry access. Setting process-local `DOTNET_CLI_TELEMETRY_OPTOUT=1` allowed the build to complete; no persistent environment setting or source change was made.

## Test results

- `dotnet test Vgpt.sln --no-build --no-restore -m:1 --logger 'console;verbosity=normal'` was attempted.
- VSTest aborted the UnitTests run after its testhost did not connect within 90 seconds. The IntegrationTests project began afterward and was cancelled before a result was produced. SecurityTests did not run. **No latest test pass/fail totals are available.**
- Tests were not modified to bypass this issue. Earlier test counts from prior runs are not treated as current validation.

## API startup and endpoints

- Running the built `Vgpt.Api.dll` succeeded and logged that the application started, with `http://127.0.0.1:5088` as its listener. The process was stopped after the request attempt.
- `GET /health` is the only health/diagnostic endpoint found. It is anonymous and uses `AddHealthChecks()` without a registered DbContext/database health check; a successful response would not prove PostgreSQL connectivity.
- The attempted `GET /health` request failed before reaching the app because this execution environment denied loopback socket access. Therefore HTTP health status is **unverified in this run**.
- Other inspected routes: `/api/auth/login`, `/api/auth/logout`, `/api/auth/me`, `/api/tenants`, and `/api/projects`.

## Database connectivity

- The existing configuration reads `VGPT_DB_USER`, `VGPT_DB_PASSWORD`, and optional `VGPT_DB_HOST`, `VGPT_DB_PORT`, `VGPT_DB_NAME`; defaults are host `127.0.0.1`, port `5432`, database `vgpt_dev`. The API also accepts `ConnectionStrings__Vgpt`, which takes precedence. The EF design-time factory reads the `VGPT_DB_*` variables directly.
- In this execution process, presence checks reported `VGPT_DB_USER` and `VGPT_DB_PASSWORD` **not set**. The owner has separately reported that PostgreSQL and the database are ready on the Windows host, but those host process variables are not inherited here.
- No database connection attempt was made and no credentials were displayed. As a result, API/DbContext database connectivity is **not validated** by this run. The migration is not part of this validation task and was not applied.
- `/health` does not test the database. A database-backed authenticated API request or a dedicated health check would be needed to prove connectivity; the former also requires a valid configured identity.

## Authentication validation

Inspected `backend/src/Vgpt.Api/Program.cs` and `DevelopmentTestAuthenticationHandler.cs`:

- The API authentication policy uses the JWT bearer scheme and requires an authenticated principal. JWT validation enables issuer, audience, signing-key, and lifetime validation; HTTPS metadata is required and clock skew is one minute.
- Browser sign-in uses OpenID Connect Authorization Code flow with PKCE. Token saving is disabled. The session cookie is named `__Host-vgpt.session`, HTTP-only, `SecurePolicy.Always`, `SameSite=Lax`, with an eight-hour expiry and sliding expiration.
- No live Entra redirect, callback, cookie issuance, or signed-token validation was possible because Entra registration values are not configured and loopback requests are blocked.
- Existing integration tests assert HTTP 401 for missing bearer tokens on `/api/auth/me`, `/api/tenants`, and `/api/projects`; they also test malformed development identities. The tests did not complete in this run, so those assertions are inspected but not newly verified.

## Authorization validation

- A fallback policy requires an authenticated user. The `AuthenticatedApi` policy explicitly selects JWT bearer authentication (or the development-only test scheme) and requires an authenticated user.
- `/api/auth/logout`, `/api/auth/me`, `/api/tenants`, and `/api/projects` require `AuthenticatedApi`; `/health` and `/api/auth/login` are anonymous.
- Tenant/project endpoints additionally filter results by active membership; project visibility requires both active project membership and active tenant membership. No endpoint-level role policy (`RequireRole` or role-specific authorization policy) was found in the inspected API routes. This is membership filtering, not a complete resource-permission implementation.
- The existing tests cover missing-token 401 behavior, but there is no applicable 403 assertion or implemented role-gated route to validate a 403 outcome. Q-04 resource-level grants remain unresolved; no role grants were inferred or added.

## Entra ID login readiness

The app reads these environment configuration keys; values were not inspected or logged:

1. `Entra__Authority` — tenant authority/issuer URL, normally the tenant-specific Microsoft identity platform v2 authority.
2. `Entra__ClientId` — registered application/client ID.
3. `Entra__ClientSecret` — confidential web-client credential supplied through a secure environment/secret store, not source control.
4. `Entra__Audience` — expected API token audience; configure to match the registered API and issued access tokens.
5. An HTTPS application base URL and matching Entra redirect registration at **`https://<application-host>/signin-oidc`**. `/signin-oidc` is the OIDC handler's default callback path; no custom callback path is configured.

The implementation requests `openid`, `profile`, and `email`; it does not save tokens. Entra tenant/application registration, API exposure/audience, redirect URI registration, and any required licensing/capability verification remain prerequisites. No real-login test has been represented as successful.

## Startup security observation

The process logged an access-denied error while ASP.NET Core Data Protection tried to create/read its key ring under the sandbox user profile. The API continued startup, but persistent key protection is not validated. Before relying on OIDC state/correlation or session cookies in a real environment, configure a writable, persistent, appropriately protected Data Protection key store for that deployment. This report does not choose or implement a storage architecture.

## Actual blockers and next actions

1. Run build/tests on the Windows host with the .NET 10 SDK installed, or resolve the testhost IPC restriction; current test results are incomplete.
2. Run the API in the same host process context as the configured database variables and verify database-backed behavior through the existing DbContext. Do not send credential values into logs or chat.
3. Verify `/health` from the host; note that its current check is not database-aware.
4. Configure the Entra authority, client ID, confidential-client secret, API audience, HTTPS redirect registration, and persistent protected Data Protection key storage; then complete a real browser sign-in/callback and token validation test.
5. Define and approve resource-level authorization semantics before claiming role-based 403 enforcement. No schema or architecture change was made in this validation.

## Files inspected

- `backend/global.json`
- `backend/src/Vgpt.Api/Program.cs`
- `backend/src/Vgpt.Api/appsettings.json`
- `backend/src/Vgpt.Api/appsettings.Development.json`
- `backend/src/Vgpt.Api/DevelopmentTestAuthenticationHandler.cs`
- `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`
- `backend/src/Vgpt.Infrastructure/DesignTimeDbContextFactory.cs`
- `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261218211807_InitialMvp.cs`
- `backend/tests/Vgpt.UnitTests/`
- `backend/tests/Vgpt.IntegrationTests/`
- `backend/tests/Vgpt.SecurityTests/`

**No implementation, schema, migration, frontend, or test files were modified.**
