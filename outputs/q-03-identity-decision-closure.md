# Q-03 Identity Decision Closure

## Status

**Q-03 is approved by explicit project-owner instruction.** This records the identity direction only. It does not approve Q-04 permission grants, implementation, deployment, a specific Entra licence, or the Phase 0 exit gate.

## Approved decision

The project owner approved the following Q-03 direction:

1. **Initial identity provider:** Microsoft Entra ID.
2. **Authentication standard:** OpenID Connect (OIDC).
3. **Authentication flow:** Authorization Code Flow with PKCE.
4. **Web application session:** Secure HTTP-only cookies.
5. **API behavior:** ASP.NET Core APIs validate access tokens and enforce authorization.
6. **Provider portability:** Keep identity integration provider-neutral to allow additional OIDC providers later.
7. **Identity separation:** Maintain separate user identity and project workload identity.

Approval evidence: the project owner's explicit instruction, “Record Q-03 Identity Architecture Decision.” This is the approved outcome, not merely a recommendation.

## Rationale

The owner selected an initial identity provider and standards-based OIDC flow while requiring a provider-neutral integration boundary for potential future providers. The approved session direction is an HTTP-only cookie session for the web application, with API access-token validation and authorization enforced by ASP.NET Core. Separating user and project workload identities preserves the distinction between an interactive user and project execution processes. These points restate the owner-approved scope; they do not select implementation details beyond it.

## Security considerations

- The web session must use secure, HTTP-only cookies. Cookie scope, lifetime, renewal, logout/revocation and CSRF protections remain implementation design items.
- APIs must validate access tokens and enforce authorization server-side. Token issuer, audience, signing-key and lifetime configuration must be defined for the deployment and validated before use.
- Do not treat UI visibility or selected company/project context as authorization. Authorization grants remain governed separately by Q-04.
- Keep user identity separate from project workload identity. Workload identity issuance, scoping, rotation/revocation and audit requirements remain to be designed consistently with project isolation.
- Do not expose tokens or credentials to browser-readable storage, logs or user-facing output.

These are security implications and implementation prerequisites, not newly approved permission rules or an implementation specification.

## Remaining implementation and deployment prerequisites

- Verify that the deployment Entra tenant has the capabilities required by the selected flow and that applicable licensing is available. **No specific Entra licence is assumed.** Record the verification evidence before deployment.
- Define the tenant/app registration, redirect URI, issuer/audience, claims and stable subject mapping configuration for the approved provider.
- Define cookie lifecycle and protections, including expiry/renewal, logout/revocation, CSRF handling and failure behavior.
- Define and validate ASP.NET Core access-token validation configuration and server-side authorization integration.
- Design the provider-neutral OIDC integration boundary without treating other providers as selected or supported at launch.
- Define the separate project workload-identity lifecycle and its relationship to Layer C isolation and least privilege.
- Complete Q-04's role × action × tenant/project/resource permission grants separately. Q-03 does not settle any of those grants.
- Complete security review and implementation verification before enabling authenticated production access. No such testing or implementation is claimed here.

## Related records and files modified

1. `docs/architecture/vgpt-architecture-decision-register.md` — Q-03 now records the complete approved direction, approval evidence, deployment prerequisite, and Q-04 boundary. Validation wording was updated to reflect the closure.
2. `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — Q-03 row and later approval note updated; identity technology inventory and status counts corrected. Q-04 remains unresolved.
3. `docs/frontend-design/vgpt-final-ui-ux-design-decisions.md` — Q-03 outcome recorded; Q-04 grants remain open.
4. `outputs/phase-0-architecture-approval-reconciliation.md` — Q-03 clarification removed and later explicit outcome incorporated; remaining open decisions retained.
5. `outputs/phase-0-exit-package-review.md` — superseding Q-03 status note added; older findings are identified as historical. Phase 0 remains unapproved.
6. `docs/architecture/vgpt-architecture-review-closure.md` — historical snapshot and Q-03 status clarified; other review items remain open.
7. `docs/frontend-design/vgpt-navigation-and-routing-design.md` — updated the Q-03 routing/authentication reference while preserving that no login UX is specified or implemented.
8. `outputs/q-03-identity-decision-closure.md` — this closure record.

Original specifications, execution plan, database proposals, application code, API contracts, frontend screens, and other decision entries were not changed.

## Validation

- Q-03 is recorded as **Approved** in the Architecture Decision Register and Step 4 register, with the complete seven-part owner-approved outcome.
- The Step 4 summary counts were reconciled to **15 Needs User Decision** and **9 Approved**; other count categories were not changed.
- Q-04 remains pending for the exact role/action/scope grants. No Q-04 permission matrix was added or approved.
- No unrelated architecture decision was promoted to approved. Existing owner-approved decisions and all other unresolved questions are preserved.
- Entra licensing/capability verification remains a deployment prerequisite; no licence, subscription capability or deployment readiness is claimed as verified.
- No authentication was implemented. No application source code, database design, SQL, frontend screen, package, backend project, or cloud resource was changed or created.
- Phase 0 exit and implementation authorization remain separate and unapproved.

## Subsequent linked approval — AUTH-01 (2026-12-19)

The project owner later approved Microsoft Entra External ID for Production registration and authentication, with production password storage, email verification and password recovery managed by that provider. Environment-variable-based local username/password authentication remains Development-only. vGPT resolves or provisions only its internal user profile after successful provider authentication; no memberships, roles or permissions are assigned, and the approved 12-table database schema remains unchanged. This later approval is recorded as **AUTH-01** in the Architecture Decision Register. It refines the production product selection within Q-03's Microsoft Entra direction; it does not amend Q-03's original approval or verify any tenant, app registration, flow, license, cost or deployment setting.
