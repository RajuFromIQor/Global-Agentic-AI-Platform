# AUTH-01 — Production Entra External ID Approval Record

## Decision and evidence

**Status:** Approved for the stated identity-provider and responsibility direction by explicit project-owner instruction dated **2026-12-19**. This is a separate linked decision in the Architecture Decision Register. It refines production-provider specificity under Q-03; it does not change Q-03's original approval.

The owner approved:

1. Production registration and authentication use Microsoft Entra External ID.
2. Production password storage, email verification, forgot-password and password-reset workflows are managed by Entra External ID.
3. Environment-variable-based local username/password authentication remains Development-only.
4. Following successful identity-provider authentication, vGPT resolves or provisions only its internal user profile.
5. Registration grants no tenant membership, project membership, role or permission.
6. Preserve the approved 12-table MVP schema; do not add a credentials table or password fields.

Q-03 remains approved for Microsoft Entra identity, OIDC Authorization Code + PKCE, Secure HTTP-only sessions, API access-token validation, provider-neutral OIDC integration, and separate user/workload identities. Q-04's role boundaries remain applicable; no role or permission grants are implied by AUTH-01.

## Current implementation boundary

- Existing environment-variable local username/password login and its BFF/session/token behavior are Development-only. They are not Production registration or authentication.
- Existing Entra OIDC and JWT bearer configuration remains in the API, but a successful Production External ID flow has not been configured or tested.
- Production identity-provider account credentials, verification and recovery are to be handled by External ID. vGPT maps the validated identity to the existing internal `users` profile using validated issuer and stable subject. Email is profile data, not the identity key.
- User-profile creation/resolution must be idempotent. It must not create tenant/project memberships, role assignments or permission grants.
- The approved 12-table schema remains unchanged. No credential fields/table or migration is needed for the approved direction.

## Verification required before implementation/deployment

No External ID detail below is marked configured, available, tested or approved by the provider-direction decision.

### Tenant, subscription and billing

- Confirm the Azure subscription, billing ownership and ability to create/use the required External ID tenant; identify whether the selected tenant and user-flow capabilities are available in the intended region/organization.
- Verify current licensing/billing model, free/paid thresholds, monthly active user estimates, email/custom-domain charges and expected monthly cost. Do not assume a free tier or existing entitlement.
- Record service limits, quotas, data location/residency and operational owners relevant to this tenant.

### Applications, flows and URLs

- Verify the required External ID tenant type and whether web/BFF and API resource registrations are separate or combined for the actual deployment boundary.
- Configure and test supported user journeys for sign-up/sign-in, email verification, resend verification, forgot password and reset password. Confirm invalid/expired-link outcomes and unverified-account behavior.
- Register exact Production HTTPS redirect and post-logout URLs. The current OIDC handler uses its default `/signin-oidc` callback unless changed by a separately reviewed implementation; verify the deployed host, callback path, logout callback and allowlisted return URLs against the provider's current requirements.
- Determine token type, API audience, scopes/consent, issuer metadata, signing-key discovery, token lifetimes and refresh behavior. Match runtime configuration to the actual issued tokens; do not infer values from placeholders.

### Claims and profile mapping

- Verify the actual validated `iss` and stable `sub` claim values for External ID accounts, their stability across supported user flows and any account-linking/tenant migration behavior.
- Map the validated issuer to `identity_issuer` and stable subject to `identity_subject`; preserve the existing unique identity-pair constraint and ensure profile resolution is idempotent.
- Verify whether email and display name claims are present and whether an email-verification claim is emitted and trustworthy for the configured flow. Do not key account identity on mutable email or assume email is verified.
- Test duplicate/collision behavior for existing Entra profiles without silently merging identities.

### Secure runtime configuration

- Keep client credentials and other secrets outside source, browser code and logs, using the deployment's separately approved secret mechanism. Key Vault remains only a candidate unless approved under the infrastructure decision.
- Require HTTPS for Production callback and browser sessions. Configure persistent protected ASP.NET Core Data Protection keys, restricted workload access, rotation/recovery, and appropriate session/token-cache lifecycle for the selected deployment topology.
- Confirm Production cannot map or invoke Development local-auth endpoints and does not render local credential/registration controls. Keep local auth environment-variable-based and Development-only.
- Apply the approved session, CSRF, logout and server-side authorization boundaries; do not treat UI company/project selection as authorization.

## Remaining implementation and test work

1. Configure the approved External ID tenant, applications, user flows and secure runtime settings only after the verification items above are recorded.
2. Implement the Production OIDC/BFF callback, session/logout path and server-side access-token handling while retaining independent bearer validation on resource APIs.
3. Resolve/provision the internal user profile from validated issuer/subject after successful authentication. Verify repeated callbacks/sign-ins do not create duplicate profiles and create no memberships, roles or grants.
4. Connect the Production login/registration/recovery UX to External ID user flows without collecting or storing Production passwords in vGPT. Preserve the Development-only local sign-in path separately.
5. Test successful and failed sign-up/sign-in; verification/resend and reset success/failure/expiry; issuer, audience, signature, lifetime, state, nonce and PKCE validation; cookie attributes, CSRF, logout and session expiry; local-auth Production exclusion; duplicate/idempotent profile mapping; and no-role/no-membership provisioning.
6. Test authorized/unauthorized company and project access using existing membership records, with no inferred grants. Complete a real approved External ID test-account flow and record actual evidence before deployment approval.

## Remaining decisions and limits

- The provider direction is approved; External ID tenant/account topology, registrations, user-flow feature set, API audience/scope, claims, URLs, runtime secret store, session/token persistence, costs and deployment target are not yet decided or verified.
- Entra External ID capabilities and pricing must be checked against the actual subscription, region, usage and current service terms. No licensing, price or free allowance is asserted here.
- Q-04 concrete permission grants remain unresolved. AUTH-01 grants no application authorization.
- This approval does not authorize source changes, schema changes, migrations, cloud provisioning or Production enablement.
