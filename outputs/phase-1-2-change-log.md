# vGPT Phase 1–2 Change Log

**Date:** 21 December 2026  
**Scope:** Completion and acceptance evidence only; no Phase 3 work.

## Changes made in this continuation

- Added a focused Development registration integration test in `backend/tests/Vgpt.IntegrationTests/LocalDevelopmentAuthenticationTests.cs`. It covers registration, password hash storage, duplicate identity rejection, absence of automatic roles/memberships, login and logout with test-owned identity cleanup. The test compiled but did not execute because VSTest failed before discovery; it is not counted as passed.
- Updated the project-owned tracker copy `docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx` based on evidence. The task names and 200-step sequence were preserved. Step 10 remained Completed; Step 24 remained Deferred — not completed. No formal sign-off was added.
- Updated `outputs/phase-1-2-final-completion-report.md` and the existing `outputs/phase-1-2-final-acceptance-audit.md` and `outputs/backend-test-stall-diagnostic.md` to include latest build/test/host diagnostics and limitations.
- Created this change log plus `outputs/phase-1-2-final-test-results.md` and `outputs/phase-1-2-final-acceptance-report.md`.

## Tracker status reconciliation

Within Steps 1–26, the project tracker records 15 Completed, 8 Pending Verification, 2 Blocked and 1 Deferred — not completed. Across all 200 steps, the recorded summary is 15 Completed, 10 Pending Verification, 2 Blocked, 172 Not Started and 1 Deferred — not completed (200 total). No In Progress rows are recorded.

Changed statuses were limited to the evidence-backed registration, logout/session and authentication-security rows documented in the completion report. Step 24 was not changed from its owner-approved deferred state. No step was marked complete based solely on a build.

The original tracker in Downloads was not edited or deleted. No process was terminated. A prior attempt to render the project copy could not run because LibreOffice/`soffice.exe` is unavailable; the document's visual layout therefore has not been rendered for inspection.

## No implementation/database changes

No database schema, migration, migration history, existing user record, application behavior, Entra configuration, credential, permission grant or frontend source file was changed. No migration was applied, no database reset occurred, and no Git operation was performed.

## Outstanding evidence

- Trusted browser E2E cannot be claimed: no browser automation framework is installed and Computer Use was explicitly stopped by the owner. HTTPS certificate trust is also unresolved.
- The new registration integration test has build evidence only, not test execution evidence.
- Fresh PostgreSQL migration-history verification is blocked by localhost connectivity from this execution environment.
- Entra External ID live sign-in/registration/email verification/recovery cannot be tested without the intended tenant/app configuration.

Phase 1 and Phase 2 remain Partially Completed. Formal owner sign-off is not recommended; Phase 3 remains unstarted.

## Update after owner trusted the development certificate

The owner reports successful trust of the existing localhost development certificate. The previous manual trust instruction is complete on the owner's host. From this restricted environment, TLS-validated requests to `https://localhost:7005/health/ready`, `https://localhost:7005/health`, and `https://localhost:3000/login` failed before HTTP response because localhost socket access is denied. This is an environment limitation, not an observed application or certificate failure. The owner should now perform the browser journey on the host and report actual outcomes; until then, the relevant steps remain Pending Verification.

### Certificate scope clarification

The reported `dotnet dev-certs` trust covers the ASP.NET Core development certificate. It does not trust the separate mkcert CA used by Next.js HTTPS. Earlier inspection found the mkcert CA absent from `Cert:\CurrentUser\Root`; frontend certificate trust and browser acceptance therefore remain pending. The report's owner-trust update must be read with this distinction.

## Owner verified frontend CA trust

Owner-provided PowerShell output confirms the existing mkcert CA is installed and its expected thumbprint is present in `Cert:\CurrentUser\Root`. This closes the frontend CA trust prerequisite. Browser E2E is still outstanding and has not been claimed as passed.
