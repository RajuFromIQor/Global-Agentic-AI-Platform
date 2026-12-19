# Development Registration Feasibility Report

## Finding

Secure Development registration is **not feasible with the current approved schema and existing implementation**. The existing `users` entity has no password-hash field, and no existing credential store or application password-hashing implementation was found. No source code, configuration, database object, schema or migration was changed.

## Current registration behavior

- `/register` is routed by `frontend/v-gpt-console/components/layout/console-app.tsx` to `ExternalAuthPage`.
- In `frontend/v-gpt-console/components/layout/external-auth-pages.tsx`, the Development branch displays: “Production account registration and recovery are unavailable in Development.” It does not call an API or create a user.
- Production registration remains a handoff to the Microsoft Entra External ID flow. This investigation did not change that behavior.

## Current Development login credential storage

- `backend/src/Vgpt.Api/LocalDevelopmentAuth.cs` reads `VGPT_LOCAL_AUTH_USERNAME`, `VGPT_LOCAL_AUTH_PASSWORD` and `VGPT_LOCAL_AUTH_SIGNING_KEY` from ASP.NET Core configuration. The username and password are one configured Development credential pair, not individual user accounts. The signing key is required to be at least 32 UTF-8 bytes.
- These values are not persisted in PostgreSQL. The configured password is held as a .NET string in runtime configuration/options and compared directly with the submitted password. This is not a password hash and does not support self-service creation of distinct credentials.
- `SecretEquals` uses `CryptographicOperations.FixedTimeEquals` after byte conversion and zeroes the temporary byte arrays. This is a constant-time equality check; it does not hash or persist a password.
- `backend/src/Vgpt.Api/LocalDevelopmentAuthEndpoints.cs` checks the configured pair, then invokes `ILocalDevelopmentUserProvisioner`. It does not retrieve a per-user password or verify a password hash.
- `EfLocalDevelopmentUserProvisioner` in `LocalDevelopmentAuth.cs` creates/resolves a profile with the local-development issuer and the configured username as `identity_subject`. It writes only the internal profile. It adds no password, membership, role or permission.

## Existing user schema and EF model

- `backend/src/Vgpt.Domain/Entities.cs`: `User` contains `Id`, `IdentityIssuer`, `IdentitySubject`, `DisplayName`, `Email`, `Status`, `CreatedAt` and `UpdatedAt`. There is no password or hash property.
- `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`: maps only those fields and the unique `(identity_issuer, identity_subject)` index (`users_identity_uq`). Email and username have no independent unique constraints in this model.
- `docs/database/vgpt-postgresql-ddl-proposal.sql`: the approved `users` table contains `id`, `identity_issuer`, `identity_subject`, `display_name`, `email`, `status`, `created_at` and `updated_at`; it has no password/hash column or credentials table.
- `backend/src/Vgpt.Infrastructure/Persistence/Migrations/VgptDbContextModelSnapshot.cs` reflects the same model. The approved 12-table schema has no credential storage entity.

## Existing password-hashing implementation

No application use or registration of `PasswordHasher<TUser>`, `IPasswordHasher<TUser>`, `HashPassword`, `VerifyHashedPassword`, or another password-hashing algorithm was found under `backend/src` or `backend/tests`. `SecretEquals` and HMAC signing of Development JWTs are not password hashing. Existing package references do not constitute a configured per-user password store or password-hashing service.

## Can the current design support registration?

No. It can create a profile after the single environment-configured Development credential pair authenticates, but cannot accept, hash, persist and later verify distinct registered-user passwords. Reusing `identity_subject` to store a hash would corrupt its role as the external identity subject and would not provide a safe credential model. Storing hashes in `email`, another profile field, or an environment variable is not an appropriate alternative. An in-memory hash would not survive a restart and therefore would not support the requested persistent accounts.

The existing email field also has no uniqueness constraint. Duplicate email/username requirements would need explicit identity rules and corresponding enforcement; they cannot be presumed from the current schema.

## Exact technical blocker

There is no approved persistent storage location for per-user Development password hashes. The existing 12-table schema must remain unchanged, and the task prohibits adding a credential table or password column. Without a storage decision, secure registration and subsequent password login cannot be implemented while meeting all constraints.

## Minimum changes after the storage decision

The owner must first approve a persistent credential-storage design compatible with the product’s identity model and decide whether the approved schema may change or an already-approved external credential store may be used. No such external Development credential store was found in the inspected repository.

After approval, the minimum implementation would require: a vetted password-hashing/verifying service with reviewed work-factor settings; registration and login APIs using that service; normalized username/email duplicate handling; generic authentication errors; Development-only route enforcement; profile creation without role/membership grants; and focused registration, login, duplicate, isolation and Production-denial tests. This report does not select or approve a specific schema or store.

## Validation and scope

- Inspected: `ExternalAuthPage`, login routing, Development auth options/endpoints/provisioner, `User`, EF mapping, approved PostgreSQL DDL and EF model snapshot, and backend source/test references for hashing or credentials.
- Build/tests: not run; this was an investigation only and no implementation was made.
- Files changed: only `outputs/development-registration-feasibility-report.md`.
- Database schema, migrations, seed data, authentication configuration, Development login, Production External ID flow and role/membership assignments: unchanged.
