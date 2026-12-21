# vGPT Database Migration Review and Validation Report

Reviewed on 21 December 2026.

**Fresh installation passed on PostgreSQL 19.0.** Use only `C:\GIT\Global-Agentic-AI-Platform\docs\database\migrations\vgpt_complete_database_migration.sql` for a new server. The earlier review of the populated development database remains incomplete. The fresh installation used a separate PostgreSQL cluster and left the existing database untouched.

## Fresh installation evidence

The reviewer created an isolated, password-protected temporary cluster with a separate data directory. The first launcher stalled while collecting subprocess output. That instance was stopped and its directory removed. The successful run verified the new server's data directory, port 53640 and absence of `vgpt_dev` before executing the delivered file with `psql -X -v ON_ERROR_STOP=1` from `postgres`. The script created and connected to `vgpt_dev` and finished with `COMMIT` and exit code 0. Rerunning the file in that temporary cluster stopped at `CREATE DATABASE` with exit code 3. History was unchanged.

A separate empty database in the same isolated cluster was initialized from `dotnet ef dbcontext script` for `VgptDbContext`. PostgreSQL catalog comparison showed identical application table names and definitions, column names, types, nullability, defaults, constraints, indexes and role rows. The comparison included foreign key targets and actions, check expressions, index uniqueness and predicates. All constraints were validated and all indexes were valid and ready.

| Object | Application | EF history | Total |
|---|---:|---:|---:|
| Tables | 13 | 1 | 14 |
| Columns | 103 | 2 | 105 |
| Primary keys | 13 | 1 | 14 |
| Unique constraints | 5 | 0 | 5 |
| Foreign keys | 26 | 0 | 26 |
| Check constraints | 19 | 0 | 19 |
| Indexes including key backing indexes | 49 | 1 | 50 |

The temporary database contained five approved role definitions and two EF history rows with version `10.0.15`. The remaining 12 tables contained zero rows. `dotnet ef migrations list --json` connected only to the isolated instance and confirmed both source migrations applied with none pending. The latest migration designer and snapshot model bodies matched. The EF model check reported no pending changes. The temporary server stopped and its test data directory was removed after comparison.

The following local database observations refer to the earlier, separate review of the existing installation.

## Scope and database configuration

- Backend project: `backend/Vgpt.sln`.
- EF context: `VgptDbContext` in `backend/src/Vgpt.Infrastructure/VgptDbContext.cs`.
- Design-time context factory reads `VGPT_DB_*` environment variables first and then Vgpt.Api User Secrets; host/port/database fallbacks in the factory are `127.0.0.1:5432/vgpt_dev`. No secret values or connection strings are reproduced here.
- Expected local database name: `vgpt_dev`.
- Live connection attempt from this execution environment failed to connect to `127.0.0.1:5432`. Thus actual server version, actual migration history, actual tables/catalog constraints, and existing row integrity could not be inspected in this run.

## Migration inventory

Static inspection found exactly two migration classes and the current snapshot in `backend/src/Vgpt.Infrastructure/Persistence/Migrations/`:

1. `20261218211807_InitialMvp`
2. `20261219081132_AddDevelopmentUserCredentials`
3. `VgptDbContextModelSnapshot.cs` (latest snapshot)

There are no additional migration `.cs` files in that directory. The first migration defines the 12-table MVP core and approved baseline role seed rows. The second adds only `development_user_credentials`, with its FK to `users`, one-to-one ownership, normalized username/email unique indexes, and required checks. It does not store credentials in `users`.

`dotnet ef migrations list --project .\src\Vgpt.Infrastructure\Vgpt.Infrastructure.csproj --startup-project .\src\Vgpt.Api\Vgpt.Api.csproj --context VgptDbContext --no-build` listed both IDs, but reported it could not determine applied status because the database connection failed. Therefore it does **not** prove both migrations are applied to `vgpt_dev`, nor that no migration is pending in that database.

## Model and migration consistency

- `dotnet ef migrations has-pending-model-changes --project ... --startup-project ... --context VgptDbContext --no-build` returned: **“No changes have been made to the model since the last migration.”** This verifies the current EF model against its latest model snapshot, not against the live database.
- Static migration/model inspection shows 13 application tables: `tenants`, `users`, `roles`, `tenant_memberships`, `tenant_membership_roles`, `projects`, `project_memberships`, `project_membership_roles`, `platform_role_assignments`, `role_permission_grants`, `audit_events`, `platform_audit_events`, and `development_user_credentials`. `__EFMigrationsHistory` is an additional EF-managed table.
- The generated migration body contains 31 explicit `CREATE INDEX` statements, 26 foreign-key definitions and 19 check constraints. PK/unique constraints also create backing indexes in PostgreSQL.
- Static definitions include tenant/project relationship constraints and separate `platform_audit_events` and `audit_events`; `development_user_credentials.user_id` is the credential table PK and FK to `users`. No password column is mapped on `users`.
- No PostgreSQL extension, application trigger or database function creation is present in the migration definitions. The initial migration inserts the five approved baseline role rows. No user or credential records are inserted.
- Because the live catalog was unreachable, these are migration/model findings, not confirmation of the actual database catalog or data integrity.

## Consolidated fresh-install SQL export

The backend file `backend/vgpt_complete_database_migration.sql` existed. A fresh idempotent script was generated with `dotnet ef migrations script --idempotent` and matched that file byte-for-byte (SHA-256 `ED772B884CFD170FB87D50246EC0C2004742604089F4C2BB9232CC05170C70C5`). The exported file adds a psql header that creates `vgpt_dev` from `template0`, connects to it and selects the `public` schema before the unchanged EF-generated body. It is designed for a **new empty database** and stops if `vgpt_dev` already exists.

The export uses psql meta-commands (`\set`, `\connect`) and is therefore a psql script, not SQL that can be run unchanged in pgAdmin Query Tool. See the export README for the one-command psql path and pgAdmin limitation.

- SQL path: `C:\GIT\Global-Agentic-AI-Platform\docs\database\migrations\vgpt_complete_database_migration.sql`
- SQL SHA-256: `1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D`
- README path: `C:\GIT\Global-Agentic-AI-Platform\docs\database\migrations\README.md`
- The exported SQL body text was compared with the current EF-generated idempotent script and matched exactly; only the psql setup header was added.
- The file contains no DROP, DELETE or TRUNCATE statements. Its INSERT statements seed only approved role rows and EF migration history; none insert users or credentials.

### Exported migration artifact SHA-256 checks

Each copied migration source file and the model snapshot matches its backend source file exactly:

| File | SHA-256 |
|---|---|
| `20261218211807_InitialMvp.cs` | `441100478C18ABE263E958E4439C09FBA7DFF70A2258653A8ADC4810B375C7DE` |
| `20261218211807_InitialMvp.Designer.cs` | `D4CDD1211CC3CD6DAA7879B37A0EBBB94385431B37200FCF83BD71174C71BAF8` |
| `20261219081132_AddDevelopmentUserCredentials.cs` | `14A3BFFD755CC5E6F0EB0FF97737995FC91B2CD0DEAD9C31845A23F4E5AC2B67` |
| `20261219081132_AddDevelopmentUserCredentials.Designer.cs` | `BE1BE403B0B510432D556727E11B6D0F57F52483D9E6FD4DF1F856442F38C9CF` |
| `VgptDbContextModelSnapshot.cs` | `33A4F452CB922060F7994511209992AFA879368404B2A26CA287FB4E1A873AD8` |

The database design, design review, screen mapping, ER diagram and DDL proposal were also copied to the requested database migration folder and SHA-256 compared with their source copies. The DDL proposal remains a proposal; executable schema comes from the EF migration body.

## Earlier backend build and integration checks

- **Backend build:** `dotnet build .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false "-p:OutDir=C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\backend\artifacts\database-validation\"` — **passed**, 0 warnings, 0 errors.
- **EF model/snapshot check:** `dotnet ef migrations has-pending-model-changes ... --no-build` — **passed**, no pending model changes.
- **Migration list:** both source migrations listed; **applied status unknown** due failed PostgreSQL connection.
- **Database integration tests:** targeted attempts did not execute tests. A normal build attempt hit file-sharing errors because the running API held assemblies. A no-build attempt from the separate build output reached test-file matching but then VSTest's data collector failed to connect to the console after 90 seconds, before test discovery/results. This is an infrastructure blockage, not a test assertion failure; test total is unavailable.
- **Fresh installation** passed in the subsequent isolated run described above.

- EF CLI tool is 10.0.12 while runtime/packages are 10.0.15; the CLI emitted a version warning. No tools or packages were installed or upgraded.

## Remaining scope of the earlier review

The populated local database's applied migration history, live catalog and existing data integrity still require their own read-only review. The earlier VSTest run produced no test totals. These findings are independent of the successful fresh installation test. Do not run the installer against the populated database.

## Command record

Commands executed from `backend/` (secret values were never printed):

```powershell
dotnet ef migrations list --project .\src\Vgpt.Infrastructure\Vgpt.Infrastructure.csproj --startup-project .\src\Vgpt.Api\Vgpt.Api.csproj --context VgptDbContext --no-build
dotnet ef migrations has-pending-model-changes --project .\src\Vgpt.Infrastructure\Vgpt.Infrastructure.csproj --startup-project .\src\Vgpt.Api\Vgpt.Api.csproj --context VgptDbContext --no-build
dotnet build .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false "-p:OutDir=C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\backend\artifacts\database-validation\"
dotnet test .\tests\Vgpt.IntegrationTests\Vgpt.IntegrationTests.csproj --no-build --no-restore -m:1 --filter 'FullyQualifiedName~LocalDevelopmentAuthenticationTests.Registered_account_can_use_username_and_email_without_configured_local_secrets|FullyQualifiedName~LocalDevelopmentAuthenticationTests.Development_registration_creates_a_hashed_unprivileged_account_and_supports_login_and_logout' --logger 'console;verbosity=minimal' --blame-hang-timeout 90s
```

The integration-test command matched the built test assembly but the data collector failed to connect to VSTest after 90 seconds; no test case result or total was produced. `dotnet ef migrations list` printed both migration IDs but could not determine database-applied status. `dotnet ef migrations has-pending-model-changes` completed successfully. The standard EF CLI tool version warning (10.0.12 CLI versus 10.0.15 runtime) was recorded; no upgrade was attempted.
