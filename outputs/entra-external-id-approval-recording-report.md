# Entra External ID Approval Recording Report

## Recorded owner approval

The project owner's explicit instruction dated **2026-12-19** is recorded as **AUTH-01**, a new Production identity-provider refinement linked to Q-03. Q-03's original Microsoft Entra/OIDC approval and text remain unchanged.

AUTH-01 records that Production registration/authentication use Microsoft Entra External ID; External ID owns Production password storage, email verification and password-recovery workflows; env-based local username/password authentication remains Development-only; successful provider authentication resolves/provisions only the internal user profile; no tenant/project memberships, roles or permissions are granted; and the approved 12-table MVP schema remains unchanged with no credential table or password fields.

## Remaining implementation prerequisites

- Verify External ID tenant type, subscription capability, application-registration structure and supported sign-up/sign-in, email verification/resend and password-recovery flows.
- Verify exact HTTPS redirect and logout URLs; issuer, audience, scopes, token lifetime and signing metadata; and stable `iss`/`sub` claims and mapping to `identity_issuer`/`identity_subject`.
- Verify email-verification claim semantics, unverified-account behavior and invalid/expired verification/reset handling through configured External ID user flows.
- Verify Azure subscription, licensing/billing model, service limits, monthly active-user estimate, email/custom-domain charges and expected cost. No price, entitlement or capability is assumed verified.
- Configure secure Production secrets, Data Protection key persistence/protection, session/logout behavior and External ID/BFF token handling for the selected deployment.
- Implement and test Production OIDC/BFF integration and idempotent internal profile resolution. Keep local credentials unavailable outside Development and preserve no-membership/no-role/no-permission provisioning.

## Next recommended step

Complete an External ID configuration/readiness review against the intended Azure subscription and deployment origins. Record verified tenant/app settings, user-flow capabilities, claims, costs and redirect/logout values before Production integration work begins. Do not change the database schema or provision resources during that review.

## Files changed

1. `docs/architecture/vgpt-architecture-decision-register.md` — added AUTH-01, linked to Q-03, updated index and validation summary; original Q-03 text remains unchanged.
2. `docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md` — distinguished approved identity direction from unverified External ID configuration and secret-provider choices.
3. `docs/architecture/vgpt-architecture-review-closure.md` — added a dated subsequent-approval note while preserving the historical review.
4. `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — recorded the AUTH-01 production-provider refinement and outstanding verification.
5. `outputs/q-03-identity-decision-closure.md` — added a separate linked-approval note without changing the original Q-03 outcome.
6. `outputs/final-authentication-architecture.md` — updated current Development/Production implementation distinction and External ID verification needs.
7. `outputs/authentication-integration-plan.md` — updated current state, Production External ID prerequisites and implementation sequence.
8. `outputs/authentication-registration-readiness-report.md` — marked its earlier blocker status as historical/superseded where AUTH-01 resolves it.
9. `outputs/local-authentication-implementation-report.md` — clarified the Development-only scope against the later Production direction.
10. `outputs/authentication-review-report.md` — added the current approved Production identity direction and remaining verification status.
11. `outputs/entra-external-id-production-authentication-decision-closure.md` — created the detailed AUTH-01 approval record and readiness checklist.
12. `outputs/entra-external-id-approval-recording-report.md` — this change report.

## Consistency and scope validation

- The register retains the original 20 decisions and identifiers, with one linked AUTH-01 entry (21 headings total). Q-03's approval wording and decision fields were not changed.
- AUTH-01 is approved only for the provider/responsibility direction explicitly stated by the owner. Tenant/app settings, flows, claims, URLs, licensing, price, capability and deployment readiness remain unverified.
- Q-04 grant details and other decision statuses remain unchanged.
- The 12-table MVP schema is explicitly preserved. No source code, database design/DDL, migration, seed data, authentication configuration, environment variable, package or Azure resource was changed.
- No tests or live Entra flows were run because this was a documentation-only task. Document checks verified decision references, status language, schema boundary and the list of files changed.
