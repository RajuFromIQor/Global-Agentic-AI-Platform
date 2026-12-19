# vGPT Authentication Review Report

**Later owner direction (2026-12-19, AUTH-01):** Production registration/authentication is approved to use Microsoft Entra External ID. Production password storage, email verification and password recovery are delegated to External ID. Environment-variable-based local authentication remains Development-only. External ID tenant/app/user-flow configuration and live Production integration remain unverified; this later approval supersedes earlier provider-choice ambiguity in this historical review without changing Q-03.

**Review scope:** Existing frontend login experience and ASP.NET Core authentication/authorization implementation. Read-only review; no code, configuration, database, migration, or test files were changed.

## Summary

The frontend login remains a local demonstration and is not connected to Entra or the backend. The backend contains OIDC Authorization Code + PKCE, cookie, and JWT bearer configuration, but the OIDC cookie session and bearer-only API policy are not connected into a complete browser login flow. The Entra settings are placeholders/empty in the checked-in development configuration and sample environment file. Production Data Protection key persistence is not explicitly configured. Existing automated tests assert selected authentication responses, but the latest test runs did not complete because the VSTest testhost could not connect.

## Existing implementation

### Frontend login and API integration

- `frontend/v-gpt-console/components/layout/shell.tsx` renders the `/login` screen with a notice that no identity provider is connected and an **Enter demo workspace** button that routes to `/`. It is not a Microsoft login button and does not call the API.
- The profile menu shows a demo administrator and **Demo sign out**, which navigates to `/login`; it does not call the backend logout endpoint.
- `frontend/v-gpt-console/middleware.ts` explicitly states that the local demo has no authentication or external services and allows requests through.
- A source-only search of the frontend found no use of `/api/auth/login`, `/api/auth/logout`, `/api/auth/me`, and no backend authentication client. The login is simulated.

### Backend authentication flow

Inspected `backend/src/Vgpt.Api/Program.cs` and `DevelopmentTestAuthenticationHandler.cs`:

- `GET /api/auth/login` is anonymous. It returns 503 when the Entra authority is missing/placeholder or the client ID is missing; otherwise, it challenges the OIDC scheme. Return URLs are restricted to local paths; the default is `/api/auth/me`.
- OIDC is configured for `code`, PKCE, `openid profile email`, and `GetClaimsFromUserInfoEndpoint`. `SaveTokens` is false. Successful sign-in uses the cookie scheme.
- `POST /api/auth/logout` is protected by `AuthenticatedApi` and calls `SignOutAsync` on the cookie scheme.
- `GET /api/auth/me` is protected by `AuthenticatedApi`; it resolves a user from issuer/subject and creates a profile if no matching row exists.
- `GET /api/tenants` and `/api/projects` also require `AuthenticatedApi`, resolve the identity, and return only active memberships.
- The development-only synthetic bearer handler accepts `Bearer dev:<subject>` only when both Development environment and `Authentication:DevelopmentTestMode=true` are active. It is not Entra authentication and the application rejects this flag outside Development.

### Authentication flow integration gap

`AuthenticatedApi` explicitly uses the JWT bearer scheme. OIDC sign-in creates the secure cookie, but API endpoints do not accept that cookie through this policy. Since OIDC token saving is disabled, this implementation does not provide an access token to the frontend for its bearer API calls. The default post-login redirect targets `/api/auth/me`, which is bearer-protected. The current frontend has no backend integration to bridge these schemes. Logout likewise requires a bearer-authenticated request while signing out the cookie scheme. The current pieces therefore do not yet form a working browser sign-in/current-user/logout journey.

This is an implementation integration gap to close consistently with the approved OIDC, HTTP-only cookie, and API token-validation direction; this review does not select a new architecture.

## Completed functionality

- Backend OIDC Authorization Code flow and PKCE registration.
- HTTP-only, Secure, SameSite=Lax cookie settings with an eight-hour lifetime and sliding expiration.
- JWT bearer validation configured for issuer, audience, signing key, and token lifetime; HTTPS metadata is required and clock skew is one minute.
- Login, logout, current-user, tenant-list, and project-list API routes exist.
- Login reports 503 if required basic Entra authority/client-ID configuration is missing.
- Tenant and project query results are constrained to active memberships; project visibility requires active project and tenant membership.
- Database readiness is checked separately by the anonymous `/health/ready` endpoint. It does not authenticate the caller and is not an authentication test.

## Missing Entra configuration

The checked-in `.env.example` has an authority template and blank client ID, client secret, and audience. The inspected `appsettings.Development.json` contains no usable Entra authority, client ID, secret, or audience. No runtime Entra credentials or registrations are assumed by this review.

Required for the current implementation:

1. `Entra__Authority` — tenant-specific authority/issuer URL.
2. `Entra__ClientId` — registered web client application ID.
3. `Entra__ClientSecret` — confidential-client secret required by the current OIDC setup, provided through a secure environment or secret store; never source control.
4. `Entra__Audience` — expected API token audience, aligned with the API registration and issued access token.
5. An HTTPS callback registration matching the OIDC handler's default callback path: `https://<backend-host>/signin-oidc`.
6. Entra application configuration that issues tokens with the intended issuer and API audience, plus confirmation of tenant licensing/capabilities where required.

The exact runtime values and real Entra registration status remain unverified.

## Cookie, JWT, and Data Protection review

- Cookie name: `__Host-vgpt.session`; `HttpOnly=true`, `SecurePolicy=Always`, `SameSite=Lax`, eight-hour expiry, sliding expiration. No cookie is read by the frontend demo.
- JWT bearer configuration validates issuer, audience, lifetime, and signing key, requires HTTPS metadata, and disables inbound claim remapping. No real Entra-issued token has been validated in this review.
- OIDC does not save tokens. This avoids retaining access/refresh tokens in the cookie ticket but leaves the frontend with no current bearer-token acquisition/integration path.
- No explicit production Data Protection key persistence/protection is configured in the API source or settings. Tests use an ephemeral key provider. A prior sandbox startup logged access denied while attempting to create/read a local key ring; that does not establish the Windows host's runtime result. Durable, protected key persistence and restart/multi-instance behavior are unverified and must be configured for the selected deployment before relying on OIDC correlation/state and cookie decryption across restarts or instances.

## Tenant and project authorization

- API endpoints require an authenticated principal through the `AuthenticatedApi` policy.
- Tenant results filter to active tenant memberships. Project results require active project membership and active tenant membership.
- Membership filtering is present, but no endpoint role policies or `RequireRole` checks were found. The five baseline roles are not used by these routes to authorize operations.
- No resource-level permission grant enforcement is implemented; Q-04 permission details remain unresolved. There is no applicable role-gated endpoint or automated 403 assertion in the inspected API/tests. Do not treat an empty membership result as proof of a 403 denial.
- The API audit middleware records API outcomes; `/health/ready` is outside the `/api` path and does not exercise authorization or audit persistence.

## Authentication and security test status

Existing `ApiAuthenticationTests` include checks for anonymous health, missing-token 401 responses on `/api/auth/me`, `/api/tenants`, `/api/projects`, malformed development test identities, and 503 when Entra configuration is missing. Security tests inspect model scope/relationship invariants; they do not validate real Entra login or endpoint-level role authorization. No real Entra callback, JWT signature/audience/issuer/expiry scenario, browser cookie lifecycle, or logout flow is covered by a completed test run.

Latest available execution evidence:

- The integration test project did not produce results: VSTest failed to connect to its testhost (15-second focused attempt; prior full attempt timed out after 90 seconds and was stopped before later projects completed).
- The full-suite attempt aborted at UnitTests, cancelled IntegrationTests, and did not run SecurityTests. No current authentication test pass/fail totals are available.
- Test assertions listed above are inspected source, not newly verified results. No tests were modified or represented as passed.

## Security and integration gaps

1. The frontend has no real authentication boundary or backend API integration; all screens identify as demo data.
2. OIDC cookie sign-in and bearer-protected API routes lack a defined working bridge. Login redirect and logout requirements do not match the explicit bearer policy.
3. Entra client/app registration settings and HTTPS callback registration are missing/unverified.
4. Data Protection key persistence/protection is not explicitly configured or validated on the host.
5. Authorization is membership-based for list reads; role/resource-level enforcement remains incomplete and Q-04 grants are unresolved.
6. Authentication-specific runtime tests are blocked by testhost IPC, and real Entra sign-in and token validation have not been tested.

## Recommended next steps, in priority order

1. **Resolve the existing flow contract** against the approved identity decisions: specify how the Next.js login establishes the HTTP-only session and how API requests satisfy the JWT bearer policy without exposing tokens in browser storage. Reconcile login redirect and logout semantics under that same contract.
2. **Complete Entra registration/configuration** for the web client and API: set tenant authority, client ID, confidential client credential through the approved secret mechanism, API audience/scopes, and HTTPS `/signin-oidc` redirect URI. Verify tenant licensing/capabilities as already required.
3. **Configure protected, durable Data Protection keys** for the selected deployment and validate cookie/OIDC round trips after restart; keep this decision aligned with the approved deployment direction.
4. **Connect the existing login UI and app shell** to the approved backend flow without rebuilding or replacing completed screens; add current-user/session loading and failure handling using that agreed contract.
5. **Complete server-side authorization** only within approved Q-04 semantics; add tests for authorized membership and denied scope/role cases without inventing grants.
6. **Restore an executable test path** on the Windows host or resolve the VSTest testhost communication issue, then run the authentication, security, and integration suites and capture actual results.
7. **Run a real Entra verification** with a test account: redirect, callback/state validation, secure cookie attributes, protected API authentication, logout, and invalid/expired/wrong-audience token rejection. Do not substitute a development identity for this test.

No code or configuration changes are included in this report.
