# vGPT Authentication Integration Plan

**Status:** Implementation plan with owner-approved identity direction; no Entra resource or configuration is claimed as created or verified.  
**Baseline:** Q-03 approves Microsoft Entra ID/OIDC Authorization Code + PKCE, Secure HTTP-only application sessions, API bearer validation and separate human/workload identities. Linked AUTH-01 approves Microsoft Entra External ID for Production registration/authentication. Environment-variable-based local username/password authentication remains Development-only.

## 1. Current state and implementation target

The existing Next.js login screen is connected to the Development-only local credential flow through same-origin `/bff` routes. The ASP.NET Core API has a local CSRF-protected login/logout/session surface, an HTTP-only cookie, an in-memory development token store, and a BFF proxy for tenant/project membership lists. This local provider is separate from Entra and unavailable in Production. Entra OIDC Authorization Code + PKCE and bearer validation remain configured, but External ID tenant/app values and a Production frontend/BFF sign-in path are not implemented or verified. OIDC token saving remains disabled; Production token acquisition/cache and safe BFF forwarding therefore remain outstanding.

The implementation must use External ID for Production, preserve Development-only local credentials and not weaken bearer validation on protected APIs. After successful External ID authentication, vGPT resolves or provisions only the internal user profile. No tenant/project membership, role or permission is granted. The approved 12-table schema remains unchanged.

## 2. Recommended browser flow

Use a Backend-for-Frontend (BFF) boundary. The browser keeps only an opaque, Secure, HTTP-only session cookie. The BFF handles OIDC and stores delegated access/refresh tokens on the server. The BFF calls the protected ASP.NET Core API with an access token in the `Authorization: Bearer` header. Tokens must never be returned to frontend JavaScript or stored in browser storage.

Recommended first placement is the existing ASP.NET Core host, which already contains the OIDC configuration. Keep resource API endpoints bearer-only. Add a distinct browser-facing BFF surface that authenticates the session cookie, obtains/refreshes a delegated token server-side, and forwards the caller's request to bearer-protected API operations. The exact BFF endpoint organization and host routing need design review before implementation.

```mermaid
sequenceDiagram
    actor User
    participant Browser as Next.js browser UI
    participant BFF as ASP.NET Core BFF/session
    participant Entra as Microsoft Entra ID
    participant API as ASP.NET Core resource API

    User->>Browser: Select Microsoft sign-in
    Browser->>BFF: Top-level GET /api/auth/login?returnUrl=...
    BFF->>Entra: Authorization Code + PKCE challenge
    Entra->>BFF: Redirect to registered /signin-oidc callback
    BFF->>Entra: Redeem code; validate OIDC response
    BFF->>BFF: Store tokens in protected server-side token cache
    BFF-->>Browser: Set Secure, HttpOnly session cookie; redirect to approved UI path
    Browser->>BFF: Same-origin BFF request + session cookie
    BFF->>BFF: Validate session; acquire/refresh delegated access token
    BFF->>API: Forward request with Bearer access token
    API->>API: Validate issuer, audience, signature, lifetime; enforce membership/resource scope
    API-->>BFF: Authorized result
    BFF-->>Browser: Safe application response; no token returned
```

If deployment keeps the browser and BFF/API on different origins, explicitly design same-site cookie behavior, credentialed CORS, trusted origins, and CSRF defenses. Prefer a deployment route that gives the browser a same-origin BFF endpoint; do not assume a host/reverse-proxy arrangement until it is approved.

## 3. Why a BFF is recommended

The approved combination of an HTTP-only session cookie, bearer-protected APIs, and server-side token handling needs a trusted server component to translate the browser session into a bearer-authenticated API call. A BFF provides that boundary and keeps bearer/refresh tokens outside JavaScript.

Without a BFF, a direct SPA flow would have to acquire and hold an access token in the browser and attach it to API requests. That does not meet the requested server-side token-handling goal. The BFF pattern is therefore recommended for this integration. Confirm its placement and hosting boundary as part of implementation planning; this proposal does not mark a new architecture decision approved.

## 4. Entra registrations and configuration

The Production provider direction (Microsoft Entra External ID) is approved by AUTH-01. The concrete tenant/app design below remains proposed until verified and reviewed:

1. **Web/BFF confidential client:** OIDC Authorization Code flow, PKCE, HTTPS redirect URI, client credential stored in the approved secret store. Use the current backend client configuration as the starting point.
2. **API resource registration:** expose an access-token audience and delegated scope for the BFF to request. Keep the actual audience/scope string consistent across the Entra registration, token issuance, and `Entra__Audience` validation setting; do not infer the final scope name.
3. **External ID tenant and flow model:** verify the tenant type, supported registration/sign-in audience and built-in user flows for email verification and password recovery. Product-company tenants and identity-provider directories are distinct boundaries; do not infer their relationship.

Required backend settings already named by the implementation:

- `Entra__Authority`: approved tenant/directory authority and issuer.
- `Entra__ClientId`: BFF/web client application ID.
- `Entra__ClientSecret`: confidential-client credential using the existing code path; store outside source and logs.
- `Entra__Audience`: API resource audience. Do not depend on the existing fallback to client ID for production configuration.
- Public HTTPS callback: `https://<approved-bff-host>/signin-oidc`, matching the OIDC handler's default callback path exactly.
- Approved post-login and post-logout frontend URLs. Validate them against an allowlist; retain the current local-path restriction unless a reviewed safe allowlist is implemented.

Before implementation, verify: External ID tenant and web/API app registration requirements; supported sign-up/sign-in, email verification, resend and recovery flows; exact HTTPS redirect and logout URLs; issuer, audience, scopes and token lifetimes; stable claims and mapping from validated `iss`/`sub` to `identity_issuer`/`identity_subject`; email claim verification semantics; Azure subscription/capabilities, licensing/billing model, expected monthly active users and expected cost; and secure secret, Data Protection, network and deployment configuration. No value, capability, subscription, price or registration is marked complete by this plan.

## 5. Secure session and token handling

- Browser cookie: opaque session only; `Secure`, `HttpOnly`, least-permissive `SameSite`, narrow host/path, explicit idle and absolute lifetime, and renewal/expiry handling. The current `__Host-vgpt.session`, HttpOnly, Secure, Lax, eight-hour sliding settings are a baseline to preserve where compatible with the final origin topology.
- Server token cache: store access and refresh tokens only server-side, indexed by an opaque session/account key, encrypted at rest, access-controlled, and cleared on logout, revocation, or expiry. Never write token values to the 12-table MVP schema, audit payloads, frontend local/session storage, URLs, or logs.
- The selected cache backing store is unresolved. An in-memory cache is suitable only for isolated single-instance development and loses sessions on restart; it is not a production persistence decision. Choose a durable/shared cache only after reviewing the deployment and data/security implications. Do not add tables or infrastructure as part of this plan.
- ASP.NET Core Data Protection: configure persistent keys protected by an approved key-encryption mechanism; restrict read/write access to the app identity; share the key ring only among instances in the same trust boundary; monitor rotation and recovery. The current app has no explicit production persistence/protection configuration. Ephemeral keys are test-only. Select the concrete store and protection method after deployment constraints are approved.
- Add CSRF defenses to cookie-authenticated state-changing BFF operations. Continue validating `Origin`/trusted host policy and use anti-forgery tokens or an equivalent reviewed mechanism. `SameSite` is defense in depth, not the only CSRF control.

## 6. Middleware and API responsibilities

1. **Authentication middleware:** OIDC callback validation and cookie issuance for the BFF; cookie validation on browser-facing BFF endpoints; JWT bearer validation on resource API endpoints. Preserve issuer, audience, signature, and lifetime validation; require HTTPS metadata; reject malformed, expired, wrong-issuer, and wrong-audience tokens.
2. **Authorization middleware:** deny by default. Keep protected resource APIs explicitly bearer-authenticated. BFF cookie authorization is limited to the user's own session and must not bypass API resource authorization.
3. **API authorization:** resolve stable identity by issuer + subject, then enforce active tenant membership, active project membership, resource scope, and approved permission grants server-side. Company membership must not imply project membership; project membership must not imply all resource permissions. Platform Admin must not automatically gain customer project data.
4. **Workload identity:** agent/service calls use separate workload credentials and policies, never a copied human cookie or user refresh token. Agent-specific permissions remain out of scope for this integration.
5. **Audit:** record login success/failure, logout, session expiry/revocation, authorization decisions, and sensitive token/cache administration without recording credentials or token values. Keep platform and tenant/project streams separate under the approved audit policy.

## 7. Frontend integration using the existing screen

- Preserve the existing `/login` layout and styling. In Production, the sign-in/register/recovery controls must start the approved External ID flows; in Development, retain the separate environment-variable local sign-in. Never render or accept local credentials in Production.
- Make the Microsoft sign-in control perform a top-level browser navigation to the BFF login start route; do not use `fetch` for the OIDC redirect.
- Use a safe, allowlisted return path for the post-callback redirect. Do not accept arbitrary external return URLs.
- The browser calls only same-origin BFF endpoints with credentials included by the browser. It never receives tokens or calls protected resource APIs with a JavaScript-held token.
- Load current-user/session state from the BFF after navigation. Render loading, signed-out, signed-in, expired-session, and access-denied states without fabricating an authenticated demo identity.
- Sign out through a CSRF-protected BFF POST. Clear the local cookie and server-side token-cache entry; redirect to a safe frontend route. Decide whether to also invoke Entra single sign-out; local application logout must work independently.

## 8. Current user, expiry, and tenant/project behavior

- After successful External ID authentication, resolve or create the internal profile idempotently using validated issuer and stable subject, not email. Do not create tenant/project memberships, roles or grants. The internal profile schema remains within the approved 12 tables.
- Session expiry returns the browser to a sign-in-required state while preserving only a safe local return path. Refresh tokens remain server-side; handle revocation, consent removal, and refresh failure by clearing the session and requiring sign-in.
- The BFF may expose safe current-user/session metadata, but the APIs remain authoritative for company/project access. Fetch tenant and project lists from the existing membership-scoped API behavior; do not infer permissions from UI state.
- Keep resource-level grants and role operations unresolved until Q-04 is closed. The integration must not invent role grants or make a frontend-only access decision.

## 9. API and implementation changes anticipated

Production External ID integration work remains; the local Development BFF/login has already been implemented and is documented in `outputs/local-authentication-implementation-report.md`. Production work includes:

- Configure External ID callback/post-login/logout redirects with the existing Next.js origin and safe return paths.
- Add server-side External ID token acquisition/cache and Production BFF forwarding while preserving bearer-only resource endpoints.
- Make Production logout/session revocation compatible with the browser cookie and server-side token cache; add/verify CSRF protection.
- Expose a minimal Production current-session response suitable for the login screen, without tokens or secrets.
- Configure persistent protected Data Protection keys and the selected token-cache backing store through deployment configuration, not committed secrets.
- Add exact-origin browser/BFF routing and CORS/credential configuration only if the approved deployment is cross-origin.
- Keep authentication settings separate from PostgreSQL credentials and keep all sensitive values outside source control.

## 10. Required tests

### Automated tests

- OIDC options: code response type, PKCE enabled, callback path, exact redirect/return URL allowlist, no token values in responses/logging.
- OIDC callback/session: valid callback creates a Secure, HttpOnly cookie; invalid state/nonce, issuer, signature, or callback is rejected.
- Cookie flags, idle/absolute expiry, renewal, logout clearing, token-cache eviction, refresh failure, and session revocation.
- BFF: cookie required, CSRF rejected on state-changing operations, access token forwarded server-side, response never includes access/refresh tokens.
- JWT API: valid issuer/audience/signature/lifetime accepted; missing, malformed, expired, wrong-issuer, and wrong-audience tokens rejected.
- Authorization: unauthenticated API returns 401; authenticated but out-of-scope principal is denied; tenant/project/resource boundary tests enforce approved memberships/grants. Include 403 cases only after the corresponding permission policy is implemented and approved.
- Tenant/project enumeration does not leak records across companies/projects; workload credentials cannot be treated as human sessions.
- Data Protection key ring survives process restart and can be read only by authorized app instances in the approved boundary.

### Environment verification

- Complete one real Entra sign-in with an approved test account and verify redirect URI, callback, PKCE/state/nonce validation, session cookie, current-user response, membership-scoped lists, and logout.
- Test access token audience/issuer/expiry rejection with Entra-issued tokens; never use a fake successful Entra test as evidence of provider readiness.
- Run integration/security suites on a host where the testhost can communicate with the runner. Previous VSTest attempts did not complete, so current authentication test pass status is unknown.

## 11. Implementation sequence

1. Confirm implementation/deployment details for the approved External ID production direction: tenant type, user flows, app-registration split/scope, exact redirect/logout URLs, stable claim mapping, same-origin routing, token-cache persistence, Data Protection store/protection, profile provisioning, and local-vs-Entra sign-out behavior.
2. Create/configure External ID tenant/app registrations and supported user flows only after verifying subscription capability, licensing/billing and expected costs; record redirect, audience/scope, consent, key/secret rotation, and email verification/recovery behavior. Do not commit secret values.
3. Implement backend OIDC callback/session and server-side token-cache handling; preserve API JWT bearer validation and add BFF forwarding endpoints with CSRF protection.
4. Add secure Data Protection persistence and token cache backing configuration for the approved deployment; verify restart/instance behavior.
5. Connect the existing frontend login screen to External ID in Production and retain local environment-variable login only in Development; connect Production session loading and logout without recreating screens.
6. Add and run the automated security/integration tests; resolve the testhost execution blocker and capture actual results.
7. Complete the real Entra test-account flow and owner/security acceptance before production use.

## 12. Acceptance criteria

- The existing login screen starts a real Entra authorization-code flow with PKCE and returns to an allowlisted frontend route.
- Browser-visible cookies are Secure and HttpOnly; browser JavaScript, URLs, frontend storage, API responses, and logs contain no access/refresh tokens or secrets.
- BFF calls use server-side delegated tokens; protected ASP.NET APIs independently validate JWT issuer, audience, signature, and lifetime.
- Missing or invalid authentication is denied; tenant, project, and resource access are enforced server-side using approved authorization rules.
- Login, current-user, expiry, refresh failure, logout, and CSRF behavior pass automated tests and a real Entra round trip.
- Protected Data Protection keys and token-cache state meet the approved durability, confidentiality, access, restart, and multi-instance requirements.
- Human and workload identities remain separate; no agent/MCP/RAG functionality is added by this work.

## 13. Open approvals and dependencies

- BFF boundary and same-origin routing arrangement.
- Entra supported-account audience and whether registrations are separate for web client and API.
- API audience and delegated scope values.
- Server-side token-cache implementation/backing store and retention/revocation behavior.
- Data Protection key store, encryption, access, recovery, and rotation arrangements.
- First-login profile provisioning/invitation behavior.
- Whether logout also signs out of the Entra browser session.
- Final Q-04 resource-level grants and role enforcement; this plan does not resolve them.
- Entra tenant/application registration, HTTPS redirect host, secret lifecycle, and license/capability verification.

No source files, frontend screens, configuration, database schema, migrations, Entra resources, or architecture approval records were modified.
