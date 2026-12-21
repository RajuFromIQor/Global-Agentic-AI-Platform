# vGPT | PostgreSQL installation on a new system

Copy **only `vgpt_complete_database_migration.sql`** to the new system. It includes database creation, the connection switch, and every change in the current EF Core migrations. No other files, .NET SDK, or EF tools are needed to install it.

## One command

Use a running PostgreSQL server with the `psql` client. This file was tested with PostgreSQL 19.0 on Windows. Use a role that can connect to the maintenance database `postgres` and create databases. The role will own `vgpt_dev`. Supply credentials at the PostgreSQL prompt if requested.

On the **new server**, `vgpt_dev` must be absent. From PowerShell in the directory containing the SQL file, run the following command using the PostgreSQL 19 installation path.

```powershell
& 'C:\Program Files\PostgreSQL\19\bin\psql.exe' -X -h 127.0.0.1 -p 5432 -U postgres -d postgres -f '.\vgpt_complete_database_migration.sql'
```

If `psql` is on PATH you can use `psql` in place of the executable path and `&`. Adjust the host, port or role for the new installation. Exit code 0 indicates success. The command starts in `postgres` so it can create `vgpt_dev` from the clean `template0` template. It reconnects to `vgpt_dev` and installs the schema in `public`. Run the file with `-f` and without `--single-transaction`. PostgreSQL requires database creation to run outside a transaction.

**Fresh installations only.** If `vgpt_dev` exists, the script stops before connecting to it. If a later command fails, database creation and earlier commits may have persisted. Inspect the first error before taking further action. Preserve existing installations and use a separately reviewed upgrade procedure for them.

## pgAdmin

The complete file requires psql. From pgAdmin's PSQL Tool, if available, connect to `postgres` on the new server and run `\i 'C:/path/to/vgpt_complete_database_migration.sql'` with the actual file path. The Query Tool cannot process `\set` or `\connect`. For a manual Query Tool installation, create a new `vgpt_dev` from `template0` in the object browser, open a new Query Tool connection to that database, and execute the file from `SET search_path TO public;` through its end. Use only one of these installation methods.

## Installed schema

| Area | Tables |
|---|---|
| Identity and role definitions | `users`, `development_user_credentials`, `roles` |
| Companies | `tenants`, `tenant_memberships`, `tenant_membership_roles` |
| Projects | `projects`, `project_memberships`, `project_membership_roles` |
| Access | `platform_role_assignments`, `role_permission_grants` |
| Audit | `audit_events`, `platform_audit_events` |
| EF Core metadata | `__EFMigrationsHistory` |

The two migrations install 13 application tables and one EF history table. Initial rows comprise five role definitions and two history records. All users, credentials, assignments, memberships, grants, projects, tenants, and audit tables start empty. No additional extensions, application functions or triggers are required.

| Order | Migration | EF Core |
|---|---|---|
| 1 | `20261218211807_InitialMvp` | 10.0.15 |
| 2 | `20261219081132_AddDevelopmentUserCredentials` | 10.0.15 |

## Verify the installation

In psql or pgAdmin Query Tool connected to `vgpt_dev`, run these read-only queries before starting the application. Expect `vgpt_dev`, 14 tables, the two migration IDs above, five roles, zero users and zero credentials.

```sql
SELECT current_database();
SELECT count(*) FROM pg_tables WHERE schemaname = 'public';
SELECT "MigrationId", "ProductVersion" FROM public."__EFMigrationsHistory" ORDER BY "MigrationId";
SELECT (SELECT count(*) FROM public.roles) AS roles,
       (SELECT count(*) FROM public.users) AS users,
       (SELECT count(*) FROM public.development_user_credentials) AS credentials;
```

## Validation record

On 21 December 2026, psql executed the entire file on an isolated PostgreSQL 19.0 cluster with no existing `vgpt_dev`. Exit code was 0. Catalog comparisons with a second database created from `VgptDbContext` matched all 13 application tables, 103 columns, data types, nullability, defaults, 13 primary keys, 5 unique constraints, 26 foreign keys, 19 check constraints, 49 application indexes including backing indexes, and five role definitions. The EF history table contributes two columns, one primary key and its index. EF reported both migrations applied and none pending. A second run stopped on the existing database before reconnecting. This check used only temporary databases.

SHA-256 of `vgpt_complete_database_migration.sql`

```text
1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D
```
