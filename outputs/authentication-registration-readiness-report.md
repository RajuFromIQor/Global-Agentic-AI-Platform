# Authentication and Registration Readiness Report

## Status

**Historical status, superseded by owner approval dated 2026-12-19.** The owner has now approved Microsoft Entra External ID for Production registration/authentication (linked decision AUTH-01), delegation of Production passwords, email verification and password recovery to External ID, Development-only environment-variable local authentication, internal profile resolution after provider sign-in, and preservation of the 12-table schema with no credential fields. Therefore an app-managed credential table/password schema is not required by the approved direction. The Production External ID integration remains unimplemented and its tenant/app settings and capabilities remain unverified. The earlier blockers below are historical where superseded; see `outputs/entra-external-id-production-authentication-decision-closure.md` for current prerequisites. No application source, database, migration, configuration or frontend screen was changed for the later approval record.

## Existing functionality reused

- The existing Next.js login screen has a Development-only local credential form and uses same-origin `/bff` requests. Its login page and shell should be extended in place rather than recreated.
- The ASP.NET Core API has a Development-only local sign-in endpoint, CSRF protection, a Secure/HTTP-only cookie, an in-memory server-side session/token store, logout/session expiry, and a BFF proxy for active tenant/project membership lists.
- The local provider accepts one username/password configured through process environment variables. It is not a user-registration or password database.
- The API already has a Microsoft Entra OIDC Authorization Code + PKCE handler, and resource APIs validate bearer tokens. Existing Entra configuration must remain intact.
- The current user profile includes `DisplayName` and nullable `Email`; local sign-in creates/resolves a profile without assigning tenant memberships, project memberships, roles or grants.

## Source findings

### Approved identity and authorization

- `outputs/q-03-identity-decision-closure.md`: Q-03 approves Microsoft Entra ID as the initial provider, OIDC Authorization Code + PKCE, Secure HTTP-only web-session cookies, API token validation, provider-neutral OIDC integration, and separate user/workload identities. It does not approve an app-managed production password provider, email signup or password reset.
- `outputs/q-04-authorization-decision-closure.md`: Q-04 approves the five baseline roles and tenant/project/resource access boundaries. Registration must not assign any role, membership or permission. It does not define onboarding grants.
- `outputs/local-authentication-implementation-report.md`: documents the Development-only fixed-credential local login and explicitly keeps local auth separate from Entra.
- Existing authentication plans and reviews do not specify a registration flow, verification provider, verification state, password-reset flow or mail provider.

### Approved 12-table database

- `docs/database/vgpt-database-design.md` §1 and `outputs/mvp-database-schema-approval-package.md` §3 define the approved MVP scope as 12 required tables.
- `docs/database/vgpt-postgresql-ddl-proposal.sql` lines 10–16 defines `users` with `identity_issuer`, `identity_subject`, nullable `display_name` and `email`, status and timestamps, and only a unique `(identity_issuer, identity_subject)` constraint.
- `backend/src/Vgpt.Domain/Entities.cs` defines the corresponding `User` profile with no credential/hash or verification/reset state.
- `backend/src/Vgpt.Infrastructure/VgptDbContext.cs` maps no unique email constraint and no password-related fields.

The existing schema therefore cannot persist a password hash, enforce globally unique normalized email for local accounts, record verified status, or store verification/reset token hashes and expiry. Reusing `identity_subject`, logging a password, placing a hash in an unrelated column, or keeping registration credentials only in process memory would not provide a safe persistent registration implementation.

## Required decisions before implementation

### 1. Identity scope for registration

The current approval selects Entra as the initial identity provider and local authentication only for Development. Confirm whether registration is:

- Development-only local account registration, with Production sign-in remaining Entra; or
- Production user signup through a separately configured Entra account/self-service flow; or
- An approved app-managed email/password identity provider in Production.

The latter two options require distinct identity configuration and cannot be inferred from Q-03.

### 2. Credential schema

Secure registration needs a durable credential record. A proposed minimum is a dedicated `user_credentials` table linked one-to-one to `users`, with a unique normalized email, an ASP.NET Core Identity-compatible password hash, verified timestamp, hashed verification/reset tokens with expiry, and persistent failed-attempt/lockout state. Token values themselves must not be persisted or returned.

This would add a thirteenth table and an EF Core migration, changing the owner-approved 12-table MVP scope. Alternatively, the owner could approve a specific extension to `users`; that still changes the approved schema and requires a migration. No schema path is approved by this task, so neither has been implemented.

### 3. Email verification and recovery delivery

Email verification and forgot/reset-password links require an email delivery mechanism. No approved provider, secret configuration, sender identity, or development-only verification behavior was found in the inspected project records. A fake success, printing tokens to logs, or exposing them through an unauthenticated endpoint would be unsafe.

Email verification is **not implemented**. Password reset and resend verification are **not implemented**. Owner approval is needed for the delivery provider and for whether registrations remain unusable until verified. If mail delivery is deferred, the owner must approve the safe Development behavior or defer those flows; the current documents contain no such approved behavior.

### 4. Abuse controls

Registration/login should use server-side validation and the ASP.NET Core password hasher. Login rate limiting and lockout also need an approved enforcement scope. Persistent lockout state belongs with credential records; process-only limits can be bypassed by restarts or multiple API instances. No rate-limit policy or lockout thresholds are currently approved.

## Recommended implementation sequence (proposal, not approval)

1. Record the registration identity scope and confirm Production remains Entra-only unless a separate identity decision is approved.
2. Approve either a credential table or a defined `users` schema extension, including unique normalized email, hash parameters/version, verification/reset state, lockout fields and migration scope.
3. Approve an email delivery provider and sender configuration, or explicitly defer verification/recovery and define safe Development behavior.
4. Implement API validation, duplicate-email handling, password hashing, one-time hashed tokens, rate limits/lockout, and no-role/no-membership provisioning.
5. Extend the existing login screen with registration, verification, resend, forgot-password and reset-password states while preserving its layout.
6. Add unit, integration and security tests; then validate against a development database and real approved email test delivery without exposing tokens.

## Files inspected

- `outputs/q-03-identity-decision-closure.md`
- `outputs/q-04-authorization-decision-closure.md`
- `outputs/mvp-database-schema-approval-package.md`
- `outputs/local-authentication-implementation-report.md`
- `outputs/authentication-integration-plan.md`
- `outputs/final-authentication-architecture.md`
- `outputs/authentication-review-report.md`
- `docs/architecture/vgpt-architecture-decision-register.md`
- `docs/database/vgpt-database-design.md`
- `docs/database/vgpt-database-design-review.md`
- `docs/database/vgpt-postgresql-ddl-proposal.sql`
- `backend/src/Vgpt.Api/Program.cs`
- `backend/src/Vgpt.Api/LocalDevelopmentAuth.cs`
- `backend/src/Vgpt.Api/LocalDevelopmentAuthEndpoints.cs`
- `backend/src/Vgpt.Domain/Entities.cs`
- `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`
- `backend/src/Vgpt.Infrastructure/Persistence/Migrations/`
- `frontend/v-gpt-console/components/layout/shell.tsx`
- `frontend/v-gpt-console/components/layout/console-app.tsx`
- `frontend/v-gpt-console/services/auth-client.ts`
- `frontend/v-gpt-console/services/auth-context.tsx`

## Change and validation record

- Application/source files changed: **none**.
- Database design, DDL, migrations and database objects changed: **none**.
- Dependencies installed: **none**.
- Authentication/registration/verification/reset tests executed: **none**; no implementation was made during this review.
- Registration grants no role, tenant membership, project membership or permission by design; the eventual implementation must preserve this.

## Owner decisions requested

1. Confirm the registration identity scope: Development-only local registration with Entra-only Production, or another approved Production identity flow.
2. Approve a persistent credential schema change: dedicated `user_credentials` table (13th table) or an owner-specified `users` extension. This is required before password registration can be implemented safely.
3. Select/approve an email delivery provider and sender configuration, or explicitly defer email verification/recovery and specify the safe Development behavior. Also confirm whether an unverified account may authenticate (recommendation: no, pending approval).
4. Approve abuse-control policy/thresholds or authorize a proposed rate-limit and lockout policy for review.
