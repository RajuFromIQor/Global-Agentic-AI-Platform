# vGPT backend foundation

ASP.NET Core Web API targeting .NET 10, with EF Core and Npgsql against local PostgreSQL. The solution separates API, application, domain and infrastructure code, with unit, integration and security test projects.

## Configuration

Copy `.env.example` as a reference only. Supply values through process environment variables or an approved secret manager; do not commit secret files. Database variables are `VGPT_DB_HOST`, `VGPT_DB_PORT`, `VGPT_DB_NAME`, `VGPT_DB_USER` and `VGPT_DB_PASSWORD`. Defaults are local host, port 5432 and database `vgpt_dev`; username and password have no default.

Microsoft Entra settings are `Entra__Authority`, `Entra__ClientId`, `Entra__ClientSecret` and `Entra__Audience`. Configure a registered web/API application and callback URI `/signin-oidc`; the registered redirect must use HTTPS. License and tenant capability verification remains a deployment prerequisite. The OIDC code flow uses PKCE and an HTTP-only, Secure cookie; tokens are not saved to the session or PostgreSQL. API JWT validation requires issuer, audience, signing key and token lifetime validation.

`Authentication__DevelopmentTestMode=true` enables a synthetic `Bearer dev:<subject>` scheme only in the Development environment. It is for isolated local tests and is rejected outside Development. It is not Entra authentication. Keep the setting false otherwise.

## Database

The initial EF Core migration creates only the 12 approved MVP tables. `roles` contains the five approved baseline roles; no role permission grants are seeded. Development tenant/project seed data is opt-in and creates no user, membership, administrator or credentials. It requires a prior migration.

After PostgreSQL 19 is running and the local database user has suitable privileges, create `vgpt_dev` if it does not exist (never drop or reset an existing database), then apply the migration:

```powershell
dotnet tool install dotnet-ef --tool-path .tools --version 10.0.15
dotnet restore Vgpt.sln
dotnet build Vgpt.sln
.\.tools\dotnet-ef database update --project src/Vgpt.Infrastructure --startup-project src/Vgpt.Api
```

To seed the non-sensitive local tenant/project, set `Database__SeedDevelopmentData=true` only for a local Development run after applying the migration. Role seeds are migration-managed and idempotent.

## Run and test

```powershell
dotnet run --project src/Vgpt.Api
dotnet test Vgpt.sln
```

The health endpoint is `GET /health`. Authenticated API endpoints are `GET /api/auth/me`, `GET /api/tenants`, and `GET /api/projects`; `GET /api/auth/login` initiates Entra sign-in and `POST /api/auth/logout` clears the app cookie. Tenant and project lists require active explicit memberships. Platform role assignment alone does not provide customer project data access.

## Audit and authorization limits

Audit writes pass through `IAuditWriter`; payload fields are allowlisted and records are append-only through the EF context. Platform and tenant/project streams remain separate, and run/session IDs have no foreign keys in this phase. No business permission grants are seeded. Protected-action audit handling remains disabled pending Q-11 closure. Database-level audit update/delete permission separation, configurable retention enforcement, and legal-hold handling still require a dedicated runtime database principal/role and an approved operational/legal process; application-level append-only checks are present but do not replace PostgreSQL privileges.

## Current validation boundary

Build, model, test and migration validation status is tracked in `../outputs/mvp-database-backend-foundation-report.md`. Applying the migration and testing real PostgreSQL constraints require the owner-provided local database environment variables. Real Entra login validation requires configured tenant/application registration and a live sign-in round trip.
