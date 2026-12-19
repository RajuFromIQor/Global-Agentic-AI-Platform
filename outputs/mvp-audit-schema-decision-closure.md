# vGPT MVP Audit Schema Decision Closure

**Owner decision: Approved.** The limited adjustment was applied to the PostgreSQL DDL and reconciled across the database design and decision records. This does not approve database creation, migration execution, the remaining full schema, Q-12 audit policy, or application implementation.

## Approved outcome

The owner approved removing exactly two composite FK constraints from `audit_events`:

1. `(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id)`
2. `(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id)`

The nullable `run_id` and `session_id` columns remain, as does the existing check requiring `project_id` when either identifier is populated. The tenant FK and composite tenant/project FK remain. Generic `resource_type`/`resource_id`, `correlation_id`, and the separate `platform_audit_events` table remain unchanged. No `sessions` or `agent_runs` tables were added to MVP.

**Validation implication:** In this phase, PostgreSQL does not verify that a supplied run/session ID exists or belongs to the referenced project. The columns are traceability identifiers only at the database layer. The project-scope check is retained, but it does not validate the IDs against the deferred tables.

## Files modified

- `docs/database/vgpt-postgresql-ddl-proposal.sql` — removed only the two target FK clauses within the `audit_events` table definition.
- `docs/database/vgpt-database-design.md` — clarified that run/session IDs remain without FK validation and preserved project-scope requirement.
- `docs/database/vgpt-entity-relationship-diagram.md` — removed the two FK relationship edges and marked the identifiers as non-FK fields.
- `docs/database/vgpt-database-design-review.md` — recorded the limited approval, its effects and the unchanged overall schema approval state.
- `outputs/mvp-database-schema-approval-package.md` — documented this narrow approved adjustment while keeping overall database creation/schema approval separate.
- `outputs/mvp-database-implementation-assessment.md` — clarified audit table integrity and validation limits; table classification unchanged.
- `outputs/mvp-audit-schema-decision-proposal.md` — reconciled the proposal's after-state with the precise FK-only approved outcome and recorded approval.
- `outputs/mvp-database-backend-foundation-report.md` — closed the audit FK blocker and retained remaining environment/security blockers.
- `docs/architecture/vgpt-architecture-decision-register.md` — added a Q-12 context note; Q-12 status remains pending.
- `outputs/mvp-audit-schema-decision-closure.md` — this closure record.

## Validation results

- **Proposed DDL table count:** 46 `CREATE TABLE` declarations remain.
- **MVP classification:** 12 required, 4 optional/conditional, 30 deferred; the arithmetic remains 12 + 4 + 30 = 46.
- **Target references removed:** `audit_events` contains no FK to `agent_runs` or `sessions`.
- **No unrelated FK removal:** The edit was restricted to the `audit_events` block and the two specified clauses. The remaining DDL retains four FK references to `agent_runs` and three to `sessions` elsewhere, reflecting the unchanged relationships for tables that remain in the full proposal.
- **Tenant/project integrity:** `audit_events.tenant_id` still references `tenants(id)` and `(tenant_id,project_id)` still references `projects(tenant_id,id)`.
- **Project-scope check:** The check requiring project scope when `run_id` or `session_id` is populated remains.
- **Traceability fields:** `resource_type`, `resource_id`, `correlation_id`, `run_id`, and `session_id` remain in `audit_events`.
- **Audit separation:** `platform_audit_events` is still a distinct table and its DDL was not changed.
- **Documentation consistency:** Database design, ER diagram, schema review, approval package, implementation assessment, decision proposal, blocker report and Q-12 context describe the same approved adjustment and validation limitation.
- **Unrelated decisions:** Q-12 remains pending for event policy, retention, deletion, immutability, redaction and export. Grant semantics and other open schema decisions are unchanged.
- **Execution:** No SQL was executed. No migration, database, application code or frontend file was created or changed. No packages or infrastructure were installed/provisioned.

## Remaining blockers

1. The overall database schema and database creation remain separately unapproved.
2. Q-12 audit coverage, immutable-write controls, redaction, retention, export and deletion remain unresolved.
3. The previous environment assessment still applies: no local PostgreSQL endpoint or Docker CLI was available, Npgsql/EF Core tooling was not cached, and NuGet feed DNS resolution failed. These prevent migration application and database integration/security validation until the environment is made ready.
4. Authorization grant values/effective semantics and other unresolved schema decisions remain as recorded in the existing approval package and assessment.

**Stop point:** The approved audit FK adjustment is recorded and validated. No database or migration work was started.
