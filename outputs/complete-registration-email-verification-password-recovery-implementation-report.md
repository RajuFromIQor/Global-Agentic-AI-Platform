# vGPT Production Registration and Account Recovery — Implementation Report

## Summary

Implemented the application-side Production account journeys using the approved AUTH-01 direction. The existing Development-only local username/password flow remains separate. Production registration and recovery hand off to a Microsoft Entra External ID hosted user flow; vGPT does not collect or store Production passwords.

**Production authentication is not live or end-to-end verified.** No usable External ID tenant/application settings are configured in this environment, Azure CLI is unavailable, and no Azure resources were accessed or provisioned. The user flow, email delivery, identity claims and callback registrations require owner configuration and live verification.

## Implemented

- Production login, registration and forgot-password entry points under the ASP.NET Core BFF: `/bff/auth/login`, `/bff/auth/register` and `/bff/auth/forgot-password`.
- Registration and recovery pages linked from the existing login experience. They hand off to the configured provider flow. Name, email, password, verification and recovery remain provider-owned; the frontend does not ask for a Production password.
- Callback and sign-out callback rewrites through the existing Next.js same-origin BFF path. The backend uses the configured public origin to construct callback URLs.
- Fail-closed configuration checks. Production entry points return HTTP 503 until the authority, public origin, client ID and confidential-client credential are configured.
- OIDC callbacks and Entra bearer authentication reject identities without stable issuer and subject, email, and `email_verified=true`. The signed, validated issuer and subject map to `identity_issuer` and `identity_subject`.
- Idempotent internal profile resolution/creation using the existing `users` entity. A profile is created only after verified authentication. No tenant membership, project membership, role or permission is assigned.
- Production BFF current-user and active-membership reads. Users with no memberships receive empty tenant/project collections and no access is granted.
- CSRF-protected sign-out, secure HTTP-only session cookie behavior, generic provider-error/cancellation messaging, and no-store headers for authentication responses.
- `SaveTokens=false` remains in effect. Authentication tokens are not returned to or stored by browser JavaScript.
- No schema, migration, seed, credential/password field, package, or Azure resource was added.

Registration, duplicate-account rejection, verification email delivery, resend-code behavior and password recovery are intentionally delegated to the Entra hosted user flow. The application cannot truthfully simulate those provider operations when tenant configuration is absent. Microsoft documents hosted sign-up/sign-in user flows, email/password and email-code options, profile attributes, and password recovery [here](https://learn.microsoft.com/entra/external-id/customers/how-to-user-flow-sign-up-sign-in-customers) and [here](https://learn.microsoft.com/en-us/entra/external-id/customers/how-to-enable-password-reset-customers).

## Azure readiness findings

- Entra settings are absent from the Production app settings and process environment. The Development settings contain no usable External ID client configuration. Presence checks did not print configuration values.
- Azure CLI is not installed, so no signed-in Azure subscription or External ID tenant could be inspected. The intended subscription, tenant availability, permissions, billing relationship and licensing/cost approval remain unverified.
- The OIDC authority must be the selected external tenant authority on its `*.ciamlogin.com` domain. Microsoft documents the External ID authority format and Authorization Code + PKCE support in its [supported-features reference](https://learn.microsoft.com/en-us/entra/external-id/customers/concept-supported-features-customers).
- The user must create/select an External ID external tenant; register the ASP.NET Core web application; associate its registration with one sign-up/sign-in user flow; enable email/password and verified email; configure required name and email attributes; and enable self-service password reset. A verification-code resend is available within the hosted verification step where the selected provider flow supports it.
- The web registration must include the callback and logout URLs derived from the chosen HTTPS public origin:
  - Redirect URI: `{Entra:PublicOrigin}/signin-oidc`
  - Post-logout/front-channel callback: `{Entra:PublicOrigin}/signout-callback-oidc`
  The frontend rewrites those paths to the ASP.NET Core host. Register exact matching URLs in Entra; these formulas are not actual configured URLs. Microsoft explains redirect URI registration [here](https://learn.microsoft.com/entra/identity-platform/how-to-add-redirect-uri).
- Configure a client ID and a server-held confidential-client credential. Keep the credential in the approved deployment secret source; do not put it in appsettings, frontend configuration, source control or browser responses.
- Confirm the actual token contains stable `iss`, `sub`, `email` and `email_verified=true` claims for newly registered and existing users. The implementation rejects missing/unverified claims. Do not weaken this check to accommodate an unconfigured token shape.
- Configure `Entra:Audience` for the protected API registration and verify issuer/audience/signature/lifetime for API bearer tokens. The existing API still enforces bearer validation. The current frontend demo does not yet proxy general protected API operations through a production BFF token-acquisition layer.
- Configure durable, protected ASP.NET Core Data Protection keys for the deployed session-cookie lifetime and instance topology. No production key persistence or protection service is configured here.
- Microsoft’s current External ID pricing describes a basic MAU model, including the first 50,000 MAUs at no cost; paid usage/add-ons and final charges vary. Confirm the selected subscription, region, expected MAU volume, email/SMS choices and applicable agreement in Microsoft’s [pricing information](https://www.microsoft.com/en-us/security/pricing/microsoft-entra-external-id) and [billing overview](https://learn.microsoft.com/entra/external-id/external-identities-pricing). This report does not claim licensing or cost approval.

### Configuration names expected by the implementation

ASP.NET Core configuration/environment-variable names:

- `Entra__Authority` — HTTPS authority for the selected External ID tenant (`*.ciamlogin.com`).
- `Entra__PublicOrigin` — HTTPS origin for the public Next.js/BFF site, with no path/query/fragment.
- `Entra__ClientId` — registered web application client ID.
- `Entra__ClientSecret` — server-side confidential-client credential, delivered through the approved secret source.
- `Entra__Audience` — protected API audience used by the existing bearer validation.
- `VGPT_BACKEND_ORIGIN` — backend origin consumed by the existing Next.js rewrites.

No values were supplied or written. The hosted user flow must be associated with the web application in Entra; the current code does not guess a user-flow ID or tenant identifier.

## Security and data boundaries

- Development local credentials are still only mapped when the ASP.NET Core environment is Development. Production does not map the local login endpoints.
- Unverified identities fail OIDC and bearer authentication before they can reach protected functionality.
- Production account resolution uses the existing unique issuer/subject identity pair and stores only the existing profile fields. It does not add passwords or verification codes to PostgreSQL.
- Profile provisioning is not company/project provisioning. No memberships, role assignments or permission grants are created.
- Provider errors are mapped to generic application messages; raw provider error descriptions and tokens are not returned to the browser.
- Existing 12-table schema and migration history were not changed.

## Files changed

- `backend/src/Vgpt.Api/Program.cs`
- `backend/src/Vgpt.Api/ExternalIdAuthEndpoints.cs` (new)
- `backend/tests/Vgpt.IntegrationTests/ApiAuthenticationTests.cs`
- `frontend/v-gpt-console/app/globals.css`
- `frontend/v-gpt-console/components/layout/console-app.tsx`
- `frontend/v-gpt-console/components/layout/external-auth-pages.tsx` (new)
- `frontend/v-gpt-console/components/layout/shell.tsx`
- `frontend/v-gpt-console/next.config.ts`
- `frontend/v-gpt-console/services/auth-client.ts`
- `frontend/v-gpt-console/services/auth-context.tsx`
- `frontend/v-gpt-console/tests/auth-client.test.ts`
- `outputs/complete-registration-email-verification-password-recovery-implementation-report.md` (new)

No architecture decision, database DDL, migration, seed data, appsettings file, or package manifest was changed. The pre-existing running API process was not stopped or overwritten.

Validation regenerated the existing ignored Next.js `.next` build output and TypeScript incremental metadata. The temporary backend validation output directory was removed after the build.

## Validation results

- **Backend solution build:** Passed; 0 warnings and 0 errors. Built to a separate output directory because the already-running API process held the normal output assemblies open. Temporary build outputs were removed after validation.
- **Frontend production build:** Passed once during validation. A final rerun after a copy-only wording adjustment could not write the existing `.next` output and stopped with `EPERM` creating `.next/server/app/[...segments]`; the running frontend process/output was left untouched. Typecheck and tests passed after that adjustment.
- **Frontend TypeScript typecheck:** Passed.
- **Frontend tests:** Passed, 9 tests across 2 files.
- **Backend tests:** Not verified. The built unit and integration test assemblies compiled, but VSTest aborted before executing assertions because it could not connect to the testhost after 90 seconds. This is reported as a runner failure, not as passing tests.
- **Live External ID login/registration/email verification/recovery:** Not run; required tenant/app/user-flow settings are unavailable.
- **Database schema and migrations:** Unchanged; no SQL or migration execution occurred.

## Remaining blockers and next actions

1. Owner configures the intended External ID tenant, subscription, web app registration, user flow, verified email attribute, recovery method, exact callback/logout URLs, and server credential source.
2. Provide the runtime values by secret/configuration management, including the HTTPS public origin and API audience. Confirm the user flow is linked to the web app and emits the required validated claims.
3. Configure and protect persistent Data Protection keys for the deployment. Confirm the production host/proxy routes BFF and OIDC callback paths through the same public origin.
4. Rerun backend tests where VSTest can connect to its testhost; run profile-provisioning and no-membership assertions against a disposable development database.
5. Run live provider tests for sign-up, duplicate-account response, verification, expired/resend code, sign-in, password recovery, cancellation, logout, disabled profile denial, and a new profile with zero memberships/roles.

Until these Azure and runtime prerequisites are completed and live tests pass, Production registration and account recovery must be considered **implemented at the application handoff/security-gating layer but not operationally ready**.
