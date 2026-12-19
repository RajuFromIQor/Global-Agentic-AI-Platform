# vGPT – Final Authentication Architecture Validation

**Status:** Architecture validation snapshot with current approval addendum below. Its original findings predate the Development-only local BFF implementation documented in `outputs/local-authentication-implementation-report.md`.

## 1. Decision summary

The proposed direction is **compatible with approved Q-03**: Microsoft Entra ID, OIDC Authorization Code + PKCE, a Secure HTTP-only web session, ASP.NET Core access-token validation, provider-neutral identity integration, and separate human/workload identities. A BFF is the recommended implementation boundary to keep tokens out of browser JavaScript while preserving bearer validation on resource APIs.

**Owner approval update (2026-12-19):** Linked decision AUTH-01 selects Microsoft Entra External ID for Production registration/authentication. Production password storage, verification and password recovery are delegated to External ID. Environment-variable-based local username/password authentication remains Development-only. This does not change Q-03's original approval or establish External ID tenant/app configuration, flows, claims, licensing, cost or deployment readiness.

Production is not implementation-ready. The repository has one ASP.NET Core host serving OIDC and bearer-protected API endpoints. A Development-only BFF/session surface now forwards local development bearer tokens for tenant/project list calls, but Production External ID token acquisition/cache and forwarding are absent. The Production BFF/API boundary, browser routing, Data Protection and token-cache deployment must be verified before implementation. AUTH-01 approves the Production identity provider but does not settle these implementation choices.

## 2. Existing implementation compared with the proposal

| Proposed element | Existing state | Validation |
|---|---|---|
| ASP.NET Core Entra OIDC, code + PKCE | `Program.cs` registers OIDC with `ResponseType="code"`, `UsePkce=true`, and scopes `openid`, `profile`, `email`. | Present in code; Entra app values and real callback are unverified. |
| Secure HTTP-only application cookie | Cookie `__Host-vgpt.session`, HttpOnly, Secure Always, SameSite=Lax, eight-hour sliding expiry. | Base settings present. Runtime path/domain and HTTPS behavior still need verification. |
| Server-side access/refresh token storage | `SaveTokens=false`; no token acquisition/cache configuration found. | Missing. No tokens are currently provided to a BFF or API caller. |
| Next.js uses session | Development login uses same-origin `/bff` routes and an HTTP-only cookie; current-user and active tenant/project lists are loaded through the BFF. Production External ID login is not integrated into the frontend. | Development local session path exists; Production sign-in path remains to implement. |
| ASP.NET Core BFF forwards bearer requests | Development local BFF stores a local bearer token in process memory and proxies tenant/project list calls to existing bearer APIs. Entra token acquisition/cache and Production forwarding are absent. | Partial, Development-only. |
| APIs validate tokens | JWT bearer validates issuer, audience, signing key, lifetime; HTTPS metadata required. | Configuration present. Real Entra token acceptance/rejection tests remain outstanding. |
| Persistent protected Data Protection | No production key persistence/protection configuration found. Tests use ephemeral keys. | Missing/unverified. A prior sandbox startup could not access its local key ring; host behavior is not established. |
| Logout, expiry, CSRF | Development BFF has CSRF-protected logout, in-memory token/session invalidation and expiry. Production External ID/BFF session and token-cache lifecycle remain unimplemented. | Development path present; production behavior remains outstanding. |
| Tenant/project authorization | Tenant list requires active tenant membership; project list requires active project and tenant membership. | Membership filters present. Role/resource permission enforcement remains incomplete under Q-04. |

## 3. Recommended flow and boundary

```mermaid
sequenceDiagram
    actor User
    participant Browser as Existing Next.js UI
    participant BFF as ASP.NET Core BFF/session boundary
    participant Entra as Microsoft Entra ID
    participant API as Bearer-protected resource API

    User->>Browser: Select Microsoft sign-in
    Browser->>BFF: Top-level navigation to login start
    BFF->>Entra: OIDC Authorization Code + PKCE
    Entra->>BFF: Redirect to registered HTTPS callback
    BFF->>BFF: Validate response; store tokens server-side
    BFF-->>Browser: Set Secure, HttpOnly session cookie; redirect to allowlisted UI route
    Browser->>BFF: BFF request with session cookie
    BFF->>BFF: Validate session; obtain delegated access token
    BFF->>API: Bearer request
    API->>API: Validate token and enforce tenant/project/resource authorization
    API-->>BFF: Authorized response
    BFF-->>Browser: Safe response without tokens
```

Keep the browser-facing cookie/session contract separate from the resource API bearer contract. The BFF validates the app session and obtains/forwards an access token; the resource API independently validates that token. Do not change protected resource endpoints to accept an unauthenticated request or use UI-selected tenant/project values as authorization.

**BFF/API topology must be resolved:** the current repository hosts the OIDC handler and resource APIs together. If BFF forwarding is a real bearer HTTP call, define a distinct resource API origin/route so the BFF does not recursively call itself. If the components remain one host, define a reviewed internal dispatch boundary and ensure the same server-side authorization rules apply; do not claim a bearer validation hop that does not occur. Do not add a separate project or service unless this boundary requires and receives review.

**Browser routing must also be resolved:** a browser cookie scoped to the ASP.NET host is not automatically sent by Next.js server-side requests. Prefer an approved same-origin route to the BFF. If origins differ, specify trusted CORS origins with credentials, `SameSite` behavior, cookie host scope, CSRF controls, and how the Next.js server forwards only the session cookie. No deployment host/reverse-proxy arrangement is assumed here.

## 4. Required Entra registrations and settings

Production provider direction is approved as Microsoft Entra External ID by AUTH-01. The following deployment/application settings remain unverified and must be validated against the selected External ID tenant; no tenant mode, account audience, app split or API scope is assumed here:

1. **Confidential web/BFF client registration:** OIDC authorization-code flow, PKCE, the backend callback URI `https://<approved-host>/signin-oidc`, and a client credential configured through a secret store. This matches the current OIDC handler location.
2. **API resource registration:** define an API audience and delegated access scope for the BFF. The final scope string and audience must match the issued token and `Entra__Audience`; do not rely on the current audience fallback to the client ID.
3. **External ID tenant and user-flow model:** verify the tenant type, supported sign-up/sign-in audience and supported registration, verification and recovery flows. Product company tenants are separate from the identity-provider boundary.

The existing backend configuration names are `Entra__Authority`, `Entra__ClientId`, `Entra__ClientSecret`, and `Entra__Audience`; whether these map directly to the selected External ID configuration must be verified. The client secret must not be committed, logged, or returned to a browser. Confirm exact HTTPS redirect and logout URLs, API consent/exposure, issuer/audience and scope, stable `iss`/`sub` claims, verification/recovery behavior, subscription capability/licensing, current billing and expected cost, and credential expiry/rotation before a live test. None of these values or capabilities is established as configured.

The current login endpoint defaults its post-login redirect to `/api/auth/me`, which is bearer-protected, and only accepts local-path return URLs. The BFF integration must redirect to an allowlisted frontend destination after setting the session, not to a bearer endpoint that the cookie cannot satisfy.

## 5. Token cache, Data Protection, and database scope

- Keep access and refresh tokens in a server-side cache keyed to the authenticated session/account. Encrypt the cache at rest, limit access to the app identity, evict on logout/revocation/expiry, and never place tokens in browser storage, URL parameters, audit payloads, or logs.
- The repository already references Microsoft.Identity.Web but does not configure token acquisition or token caches. Reuse existing capabilities where suitable; avoid adding a new identity framework. Choose the actual cache backing store based on deployment/scale requirements. An in-memory cache is development-only and loses sessions on restart; production persistence/sharing must be decided.
- Configure persistent ASP.NET Core Data Protection keys with protected-at-rest storage, restricted read/write access, and a rotation/recovery process. Instances that need to decrypt the same cookie must share the approved key ring. Ephemeral test keys remain test-only.
- **No additional relational database tables are inherently required.** Keep the approved 12-table schema unchanged. Treat the token cache as separate session infrastructure. If a future selected cache implementation requires its own storage schema, review that separately; do not add token/session tables to the approved MVP schema by assumption.

## 6. Required frontend and backend changes

### Frontend

- Preserve the existing `/login` screen and layout. Replace only the demo button action/copy with a top-level navigation to the BFF login-start route after configuration is ready.
- Add same-origin BFF calls for current session, tenant/project listing, and logout. Do not store bearer or refresh tokens in local storage, session storage, React state, or page responses.
- Add signed-out, loading, expired-session, login-failure, and access-denied states. Remove the hard-coded demo administrator identity when using the authenticated flow.
- Do not rely on route hiding for authorization; treat server responses as authoritative.

### Backend

- Keep the OIDC Authorization Code + PKCE callback and protected JWT validation. Add server-side token acquisition/cache, BFF session-facing routes, and a safe BFF-to-resource-API forwarding boundary.
- Keep bearer-only protection on resource APIs; use distinct cookie-session authorization on the BFF surface. Do not make the bearer API accept the browser cookie as a shortcut.
- Correct callback completion, return URL allowlisting, logout semantics, server-side token eviction, session-expiry handling, CSRF protection, and exact-origin CORS only if cross-origin hosting is approved.
- Keep human identity and project workload identity separate. BFF user tokens must never become agent/workload credentials.
- For Production, resolve or provision the internal user profile only after successful External ID authentication, keyed by validated `identity_issuer` and stable `identity_subject`. Do not use email as the identity key and do not create memberships, roles or grants. The approved 12-table schema remains unchanged.

## 7. Security controls required

1. Enforce OIDC state, nonce, PKCE, issuer and callback validation; use HTTPS for metadata and registered redirect URIs.
2. Validate API token signature, issuer, audience, lifetime and allowed claims; reject missing, malformed, expired and wrong-audience tokens.
3. Keep BFF cookies Secure and HttpOnly, with host/path constraints, explicit expiry/renewal and session revocation. Confirm `__Host-` requirements in the emitted cookie.
4. Apply CSRF protection to cookie-authenticated state-changing BFF requests; validate origin and use anti-forgery tokens or an approved equivalent. SameSite is defense in depth.
5. Redact Authorization headers and OIDC/token callback data from logs, traces and errors. Use generic client errors; do not return provider exceptions or credentials.
6. Restrict token-cache and Data Protection key access to the app workload identity. Define secret rotation, token revocation, cache eviction, key rotation and incident response.
7. Enforce tenant/project/resource authorization server-side. Q-04 resource grants remain unresolved; this architecture does not invent role permissions or grant Platform Admin customer-data access.
8. Keep workload identities distinct and least-privileged; do not allow browser/user sessions to be reused by agents.

## 8. Implementation order

1. Resolve the BFF/API boundary, browser routing/origin, Entra supported-account audience, registration split/scope, token-cache backing store, Data Protection storage/protection, and profile onboarding behavior. Record any required owner decisions before implementation.
2. Create/configure Entra web-client and API resource registrations; set secure runtime values and HTTPS redirect URIs. Verify licensing/capabilities as required.
3. Implement BFF login/callback/session and server-side token cache. Keep existing resource APIs bearer-protected and add the reviewed forwarding boundary.
4. Configure persistent protected Data Protection keys and the selected token-cache persistence; verify restart and multi-instance behavior for the approved topology.
5. Connect the existing Next.js login screen and session states to BFF routes without recreating screens. Add CSRF and CORS/origin controls according to the approved routing model.
6. Implement logout, session expiry/revocation, current-user response, and existing membership-scoped tenant/project reads through the BFF. Keep unresolved Q-04 grants open.
7. Run automated security/integration tests and a real Entra test-account flow. Do not treat development test authentication as Entra validation.

## 9. Acceptance tests

- Login button navigates to Entra through the approved BFF; valid callback passes state/nonce/PKCE checks and returns to an allowlisted frontend route.
- Session cookie is Secure, HttpOnly, correctly scoped, and absent from JavaScript access. Tokens do not appear in frontend responses/storage, URLs, logs, or audit payloads.
- BFF obtains/refreshes tokens server-side and forwards bearer calls. Resource APIs independently accept valid tokens and reject missing, malformed, expired, wrong-issuer, and wrong-audience tokens.
- Logout clears the cookie and server-side token-cache record; expired/revoked sessions require reauthentication. CSRF attempts against state-changing BFF routes are rejected.
- Persistent protected keys decrypt valid sessions after restart; unauthorized identities cannot read the key ring or token cache.
- Tenant and project results remain limited to explicit active memberships; cross-tenant/project access is denied. Resource-role tests wait for Q-04 grant semantics.
- Human sessions cannot be used as workload identity, and workload identity cannot silently become a human session.
- Real Entra round-trip test succeeds using an approved test account; configuration/credential values remain secret.

## 10. Decisions and limitations

- Q-03 remains approved and unchanged. AUTH-01 separately approves Entra External ID for Production and local environment-variable credentials for Development only. Development local BFF endpoints exist; Production External ID/BFF integration remains to implement.
- No database tables, migrations, or schema changes are required by this design as stated.
- External ID tenant and application registration requirements, supported user flows, exact redirect/logout URLs, token/claims configuration and `iss`/`sub` mapping, email verification/recovery capability, Azure subscription/licensing/current costs, secret handling and production Data Protection/token-cache deployment remain to verify. Profile provisioning must be idempotent and grant no membership, role or permission.
- Q-04 permission grants remain separately unresolved. This proposal does not authorize any new permission.

**Reviewed inputs:** `outputs/authentication-review-report.md`; `outputs/authentication-integration-plan.md`; `outputs/q-03-identity-decision-closure.md`; `backend/src/Vgpt.Api/Program.cs`; `backend/src/Vgpt.Api/DatabaseReadinessProbe.cs`; `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`; `frontend/v-gpt-console/components/layout/shell.tsx`; `frontend/v-gpt-console/middleware.ts`.

No implementation or schema work was performed.
