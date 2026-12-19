# Development Registration Implementation Report

## Summary

Implemented the Development-only registration path and its persistence model. The approved 12 application tables are unchanged; an EF Core migration adds one separate `development_user_credentials` table. The migration has **not** been applied because this execution environment cannot reach the configured local PostgreSQL host. No database was reset or recreated.

## Changes

- Added `DevelopmentUserCredential` entity and EF mapping in `backend/src/Vgpt.Domain/Entities.cs` and `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`.
- Added migration `20261219081132_AddDevelopmentUserCredentials` and updated the EF model snapshot under `backend/src/Vgpt.Infrastructure/Persistence/Migrations/`.
- Added `POST /bff/auth/local-register`, Development-only because the route set is mapped only in Development. It validates CSRF, input, and duplicate account data; creates the user and credential in a serializable transaction; and returns only a registration confirmation. It creates no memberships or roles.
- Updated `POST /bff/auth/local-login` to accept the registered username or email and verify the stored password hash, while preserving the existing environment-configured Development login. The existing session cookie, in-memory server session, bearer forwarding, `/bff/auth/me`, logout, and antiforgery mechanisms are reused.
- Registered ASP.NET Core `PasswordHasher<User>` for Development credential storage.
- Replaced the Development `/register` notice with a real form, field validation, show/hide controls, duplicate/error feedback, success feedback, and sign-in navigation. Production continues to use the existing Entra External ID flow.
- Added frontend registration-request coverage and backend password-hash/model-constraint coverage.

## Table and constraints

`development_user_credentials` contains `user_id` (PK and cascading FK to `users`), `username`, `username_normalized`, `email_normalized`, `password_hash`, and `created_at`. Unique indexes enforce normalized username and email uniqueness within this credential table. Check constraints reject empty username, normalized username/email, and password hash. The endpoint also checks the user profile email across `users` to prevent conflicts with existing identities and prevents username/email login-key collisions. Password values are never persisted or logged; only `PasswordHasher<User>` output is stored.

The separate credential table does not add password fields to `users`. Production routes do not map Development credential endpoints, and Production identity remains Entra External ID.

## Validation and test results

- Backend solution build: **passed** with .NET 10 using `dotnet build .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false -p:OutDir=C:\Users\ashmi\Documents\Codex\vgpt-registration-build\` (0 warnings, 0 errors). An earlier repeat using nested output directories encountered path-length errors due recursively collected artifacts; the final build used an external output folder and succeeded.
- Frontend tests: **passed**, 10 tests across 2 files.
- Frontend typecheck: **passed** (`npm run typecheck`).
- Frontend production build: **passed** (`npm run build`).
- Backend focused/integration test execution: **not verified**. The test runner started, then remained without results and was stopped; the focused run behaved likewise. No pass is claimed. All backend test projects, including the added hash/model test, compiled in the final successful solution build; execution remains outstanding.
- Live registration/login, database uniqueness/FK checks, session expiry/logout behavior against the registered account, and Production-route rejection: **not exercised** end-to-end.
- Migration application: **not performed**. Earlier environment checks found the PostgreSQL host unavailable from this execution environment (`127.0.0.1:5432` unreachable and `VGPT_DB_*` values unavailable here). No connection credentials were printed or written.

## Environment configuration

The existing signing key remains required for local session JWT issuance: `VGPT_LOCAL_AUTH_SIGNING_KEY` (at least 32 UTF-8 bytes). The legacy Development credential login continues to use `VGPT_LOCAL_AUTH_USERNAME` and `VGPT_LOCAL_AUTH_PASSWORD` when configured. Registered account credentials are stored only as hashes in the new table. Database connection variables remain the existing `VGPT_DB_HOST`, `VGPT_DB_PORT`, `VGPT_DB_NAME`, `VGPT_DB_USER`, and `VGPT_DB_PASSWORD`; secret values must be supplied locally and must not be logged.

Password policy implemented: 12–128 characters, at least one letter and one digit. Usernames are 3–64 characters and limited to ASCII letters, digits, `.`, `_`, and `-`. Email is normalized to lowercase. These local-development validations do not constitute a Production registration policy.

## Outstanding work/blockers

1. Provide a supported host-to-PostgreSQL connection and apply the migration to the existing `vgpt_dev` only after confirming its current migration state. Do not reset the database.
2. Run the complete backend test suite. Add/run database-backed registration, duplicate email/username, credential login, session/logout, CSRF, no-membership/role, and Production endpoint tests once a test database is reachable.
3. Verify the migration foreign key and both unique indexes against PostgreSQL, then run local registration/login/logout in a browser.
4. Validate the optional legacy environment-configured login and newly registered-account login together if both are configured, especially username collision handling.

No application roles or memberships are granted during registration. The 12 approved application tables, Entra External ID configuration, frontend routes outside the registration page, and unrelated functionality were not changed.

