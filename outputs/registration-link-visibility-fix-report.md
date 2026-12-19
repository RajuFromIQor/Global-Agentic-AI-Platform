# Registration Link Visibility Fix

## Root cause

The login component in `frontend/v-gpt-console/components/layout/shell.tsx` rendered account links only in the Production branch of a `NODE_ENV === "development"` conditional. At `http://localhost:3000/login`, the Development username/password form branch rendered instead, so Create Account and Forgot Password were omitted. The links were not hidden by CSS, and no feature flag or missing route caused the issue.

## Fix

Moved the account links outside the environment-specific login control conditional. The Development username/password form and Production sign-in button remain unchanged. Both links now render under either branch and navigate to the existing public routes:

- **Create Account** → `/register`
- **Forgot Password?** → `/forgot-password`

Those routes render the existing External ID registration and recovery pages. In Development, those pages explain that Production account actions are unavailable there; they do not simulate success or change local authentication behavior.

## Files changed

- `frontend/v-gpt-console/components/layout/shell.tsx`
- `outputs/registration-link-visibility-fix-report.md` (new)

No authentication architecture, API, database schema, migration, or unrelated screen was changed.

## Validation

- Frontend TypeScript typecheck: **passed**.
- Frontend tests: **passed** — 9 tests across 2 files.
- Next.js production build: **passed**.
- Existing auth-client tests confirm the registration and recovery intents map to `/bff/auth/register` and `/bff/auth/forgot-password`.
