# vGPT MVP Audit Schema Decision Proposal

**Status: Owner approved the FK-only adjustment; implementation recorded in the DDL. Overall schema approval remains separate.**

## 1. Decision requested

The owner approved removal of only the two `audit_events` foreign keys that point to deferred `sessions` and `agent_runs`. The execution-specific columns remain without database-level FK validation, as do tenant/project integrity constraints and the separate platform audit table.

**Approved outcome:** For MVP, remove only the two composite `audit_events` foreign-key constraints to `agent_runs` and `sessions`. Retain `run_id`, `session_id`, the project-scope check, generic `resource_type`/`resource_id`, `correlation_id`, tenant/project integrity constraints, and separate `platform_audit_events`. This approval is limited to this schema adjustment; it does not approve the overall database schema or database creation.

## 2. Current schema evidence

Source: `docs/database/vgpt-postgresql-ddl-proposal.sql`, `CREATE TABLE audit_events` and `CREATE TABLE platform_audit_events` (approximately lines 370–388).

Before the approved adjustment, the proposed `audit_events` definition had:

- `tenant_id uuid NOT NULL REFERENCES tenants(id)`.
- Nullable `project_id` and composite `FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id)`.
- `resource_type text NOT NULL`, nullable `resource_id text`, and nullable `correlation_id text`.
- Nullable `run_id` and `session_id`.
- Composite foreign keys `(tenant_id,project_id,run_id)` to `agent_runs(tenant_id,project_id,id)` and `(tenant_id,project_id,session_id)` to `sessions(tenant_id,project_id,id)`.
- A check requiring `project_id` whenever a run or session ID is populated.

The two referenced tables are outside the approved MVP 12-table list and are classified as deferred in `outputs/mvp-database-implementation-assessment.md`. The SQL file describes a 46-table proposal; the overall schema remains unapproved for database creation. The owner-approved narrow adjustment is recorded in the closure report.

`platform_audit_events` is already separate. It has an optional FK to `tenants` through `target_tenant_id` and does not contain project, run or session references. This proposal leaves it unchanged.

## 3. Exact proposed before-and-after difference

### Before — original proposed DDL

```sql
  correlation_id text, run_id uuid, session_id uuid, safe_payload jsonb NOT NULL DEFAULT '{}',
  occurred_at timestamptz NOT NULL DEFAULT now(),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id),
  CHECK(jsonb_typeof(safe_payload)='object'),
  CHECK(project_id IS NOT NULL OR (run_id IS NULL AND session_id IS NULL))
```

### After — owner-approved MVP-compatible form (applied to proposal DDL)

```sql
  correlation_id text, run_id uuid, session_id uuid, safe_payload jsonb NOT NULL DEFAULT '{}',
  occurred_at timestamptz NOT NULL DEFAULT now(),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(jsonb_typeof(safe_payload)='object'),
  CHECK(project_id IS NOT NULL OR (run_id IS NULL AND session_id IS NULL))
```

All other `audit_events` columns remain as proposed, including the tenant FK, the composite tenant/project FK, actor and action fields, generic `resource_type`/`resource_id`, and `safe_payload`. `platform_audit_events` remains unchanged and separate.

## 4. Impact of the proposal

| Area | Proposed effect |
|---|---|
| MVP table count | Remains 12. Does not add `sessions` or `agent_runs`. |
| Tenant integrity | Retains `tenant_id` FK to `tenants`. |
| Project integrity | Retains composite `(tenant_id, project_id)` FK to `projects`; a project reference remains tenant-bound. Project may remain nullable for tenant-scoped events as in the current DDL. |
| Audit separation | Keeps platform events in `platform_audit_events`; tenant/project events remain in `audit_events`. |
| Future traceability | Retains generic `resource_type`/`resource_id` to identify the resource being audited and `correlation_id` to group related events. Future session/run records could be referenced generically and correlated without an MVP FK dependency. |
| Referential validation | Removes database existence and same-project validation specifically for session/run identifiers. Generic resource references are polymorphic and cannot be enforced by a single FK. A future implementation must not claim those generic IDs are FK-validated. |
| Querying and semantics | Does not define whether a generic resource reference means “audited subject” or “execution context.” If both are needed on one event, a separate decision and schema proposal are required; this proposal does not add fields for that. |
| Migration behavior | Enables creation of the selected 12 tables without references to deferred tables, subject to all other schema decisions and owner approval. |

The proposal does not resolve Q-12 audit event coverage, actor representation, append-only controls, redaction, retention, export or deletion. It does not add a permission matrix or change Q-04 grant semantics.

## 5. Approval scope and remaining choices

1. **Owner approved the FK-only MVP adjustment.** Keep only the 12-table MVP; retain nullable run/session identifier columns without FK validation, along with tenant/project integrity constraints and generic resource/correlation identifiers.
2. **Keep the DDL unchanged and do not implement the 12-table migration yet.** Preserve exact current DDL constraints; wait until schema scope includes the referenced tables or a separate schema revision is approved.
3. **Provide another owner-approved audit schema.** Specify exact columns, constraints and linkage semantics. No alternative is inferred here.

The owner has now approved removing only the two audit FKs to deferred tables. No `sessions` or `agent_runs` table is added to MVP. The proposal DDL reflects this narrow approval; no other FKs are removed.

## 6. Environment readiness recheck

| Item | Finding | Status |
|---|---|---|
| .NET SDK | 10.0.203 and 11.0.101 installed. | Available. |
| ASP.NET Core runtimes | 8.0.26, 10.0.7, 10.0.16 and 11.0.1 installed. | Available; this does not establish a project/package target. |
| PostgreSQL executables | `psql`, `postgres`, `pg_ctl`, `pg_isready` unavailable on PATH. | Not available on PATH. |
| PostgreSQL listener | `127.0.0.1:5432` unreachable. Service discovery could not be verified due access denied to Service Control Manager in prior check. | Local DB availability not confirmed. |
| Docker | CLI unavailable on PATH. | Not available as an alternate local DB path. |
| Relevant NuGet cache | EF Core 8.0.11 and EF Core Design 8.0.11 cached; `Npgsql.EntityFrameworkCore.PostgreSQL`, `Npgsql` and EF Core Tools absent. | PostgreSQL EF provider/tooling not cached. |
| NuGet feed connectivity | HEAD request to `https://api.nuget.org/v3/index.json` failed with `No such host is known (api.nuget.org:443)`. | Feed could not be reached from this environment during the check; no restore or install was attempted. |

No software, package, database or infrastructure was installed, restored, provisioned or modified.

## 7. Files inspected and changed

Inspected:

- `docs/database/vgpt-postgresql-ddl-proposal.sql`
- `outputs/mvp-database-schema-approval-package.md`
- `outputs/mvp-database-implementation-assessment.md`
- `outputs/mvp-database-backend-foundation-report.md`

Created:

- `outputs/mvp-audit-schema-decision-proposal.md` — this proposal.

Updated:

- `outputs/mvp-database-backend-foundation-report.md` — appended this task’s environment recheck and proposal status; retained its original findings.

No approved schema, DDL, implementation file, frontend file, or unrelated documentation was modified.

## 8. Validation status

- The approved change removes exactly the two `audit_events` FKs to deferred tables, while retaining both nullable ID columns and the project-scope check.
- Tenant and tenant/project integrity FKs, generic resource fields, correlation identifier and separate platform audit remain.
- The 12-table MVP scope is preserved.
- Overall schema/database creation approval and remaining Q-12 audit policy decisions are separate.
## Owner approval record

The owner approved the FK-only adjustment in this proposal. The exact changes applied to `docs/database/vgpt-postgresql-ddl-proposal.sql` and validation evidence are recorded in `outputs/mvp-audit-schema-decision-closure.md`. This proposal does not approve Q-12 retention/export policy, grant values, or overall database creation.



