# vGPT MVP Database Schema Approval Package

## Approval state

**The overall schema is not approved for database creation or implementation.** The owner has separately approved the limited MVP audit FK adjustment documented in `outputs/mvp-audit-schema-decision-closure.md`. This does not approve the remaining 46-table DDL, grant values, migrations, or database creation. The PostgreSQL DDL is text only and has not been executed.

## 1. Owner-approved directions reflected

The revised proposal incorporates:

- **Platform Admin:** may manage the platform and tenants, but does not automatically receive customer project-data access.
- **Configurable resource permissions:** support resource-level grants with explicit scope and least-privilege enforcement. Concrete permission keys and grant values are not approved here.
- **Audit separation:** store platform-level audit events separately from tenant/project-level audit events.
- **Q-04 role baseline and boundaries:** Platform Admin, Company Admin, Project Admin, Project Member and Viewer; multiple company memberships are allowed; company membership does not imply all project access; project membership does not imply all resource access; ASP.NET Core APIs enforce authorization; agents/MCP tools cannot self-grant; protected actions require authorized human approval.
- **Q-03 identity direction:** Microsoft Entra ID initially, OIDC Authorization Code Flow with PKCE, secure HTTP-only web-session cookies, ASP.NET Core API token validation/authorization, provider-neutral OIDC integration and separate user/workload identities. Entra licensing/capabilities remain a deployment prerequisite; no licence is assumed.

These are decision directions. They do not approve the DDL, grant values, API contracts, migrations or implementation.

## 2. Schema changes from the existing 43-table proposal

The revised DDL contains **46 proposed tables**. The original 43 domain tables are retained. Three tables are added because the approved directions require distinct representations:

| Change | Purpose |
|---|---|
| `platform_role_assignments` | Assign platform-scope roles separately from tenant and project membership. A Platform Admin assignment alone grants no customer project-data access. |
| `role_permission_grants` | Store configurable permission keys with explicit platform, tenant, project or resource scope, grantor and revocation metadata. No permission catalog or grant values are pre-populated. |
| `platform_audit_events` | Store platform-level events separately from tenant/project events; no project/run/session columns are present. `target_tenant_id` is optional for tenant-management activity. |

Related changes to existing tables/constraints:

- `roles.scope` now permits `platform`, `tenant` and `project`; `(id,scope)` is a candidate composite reference key.
- `tenant_membership_roles` and `project_membership_roles` carry a fixed matching role scope and composite FK to `roles`, preventing cross-scope assignment through those tables.
- `audit_events` remains tenant/project scoped; its tenant FK, composite tenant/project FK, and project-required check when run/session IDs are populated remain. The owner-approved MVP adjustment removes only its FKs to deferred `agent_runs` and `sessions`; those identifiers have no database-level FK validation in this phase. The former ambiguous global-audit index name is now tenant-specific.
- New scope, FK and indexes support grant and platform-audit queries. These do not replace API authorization.

No existing domain table is deleted. No unrelated table or product capability is added.

## 3. MVP table scope

The updated MVP assessment maps all 46 proposed tables:

| Scope | Count | Tables |
|---|---:|---|
| Required | 12 | `tenants`, `users`, `roles`, `tenant_memberships`, `tenant_membership_roles`, `projects`, `project_memberships`, `project_membership_roles`, `platform_role_assignments`, `role_permission_grants`, `audit_events`, `platform_audit_events` |
| Optional/conditional | 4 | `project_settings`, `policy_versions`, `approval_requests`, `approval_decisions` |
| Deferred | 30 | Agents/versions/runtime; workflows/versions; playbooks/versions; skills/versions; credential metadata; MCP catalogs/tools/bindings/allowlists; agent assignments; repositories/sync; chat sessions/messages/attachments; runs/steps/events/artifacts; documents/versions/ingestion jobs. The assessment lists every table individually. |
| **Total** | **46** | **12 + 4 + 30** |

Approval tables are conditional only if the first milestone performs protected actions; no protected action may bypass authorized human approval. `policy_versions` is not the role-grant table. `project_settings` is needed only if editable project settings are included. All 30 deferred tables remain in the proposal to preserve later platform capabilities, not as a requirement to build them in this milestone.

The five role names are documented, but role seed rows are not included in the schema DDL. Their seed data and lifecycle require inclusion in the separately reviewed migration/implementation plan.

## 4. Key relationships and security constraints

- A user can have multiple `tenant_memberships`; uniqueness is per tenant/user, not globally.
- A project belongs to one tenant. `project_memberships` references both the project and the user's membership in the same tenant, so project membership cannot cross company boundaries.
- Tenant and project role assignments are separate and their role-scope FKs match the corresponding membership scope. Platform role assignment is separate from both.
- A role grant identifies a permission key and a scope shape. Tenant and project FKs validate provided tenant/project IDs. Resource IDs are polymorphic and cannot be FK-validated to every resource table.
- **Proposed least-privilege resolution:** an absent active grant means no authorization; effective access cannot exceed explicit membership scope. This resolution rule is proposed for approval and is not a grant value or a completed authorization contract.
- ASP.NET Core APIs must validate the user's identity, applicable role assignment, company/project membership, grant, resource ownership and action for every request. The database tables alone do not authorize access.
- Agents and MCP tools cannot grant themselves permissions. Grant assignment/revocation must be authorized by API policy; the actor FKs alone do not prove authority.
- Platform Admin receives no automatic customer project-data grant. Any exceptional data access must be explicit, scoped and separately authorized.
- Platform events use `platform_audit_events`; tenant/project events use `audit_events`. The owner approved a Q-12 policy baseline: controlled append-only writer, restricted normal DB updates/deletes, protected backups/monitoring, allowlist/redaction, configurable retention with provisional 365-day default subject to applicable obligations, controlled expiry/legal-hold exceptions, no MVP export, and separate deny-by-default access. DDL still does not itself enforce these controls.

## 5. Remaining schema decisions and risks

1. **Permission definition and values:** approve permission keys, role/action/resource combinations, project/tenant scope values and any exceptional Platform Admin access.
2. **Grant evaluation:** approve role combinations, overlapping grants, revocation timing, any inheritance/deny behavior, and how grant scope intersects with membership scope. No widening is permitted by the approved least-privilege direction.
3. **Polymorphic resource checks:** decide which API-layer ownership checks are required for each resource class and what database-level integrity can be added without introducing unrelated tables.
4. **Grant administration:** determine who may create/revoke grants and how grant changes are audited. Do not assume role assignment itself is sufficient authority.
5. **Actor membership integrity:** many creator/actor FKs prove only that a user exists. Decide whether composite user/membership FKs are required in addition to API checks.
6. **Q-12 policy implementation:** the owner-approved baseline covers mandatory event categories, controlled append-only writes, redaction, configurable retention (provisional 365-day default subject to legal/regulatory/contractual requirements), no MVP export, controlled expiry/legal holds, and human/system/service/workload actors. Exact event field mapping, operational configuration, legal applicability and enforcement evidence remain; no new table or DDL change is approved.
7. **Protected actions (Q-11):** identify which first-milestone operations require approval and settle approver eligibility, action binding and decision semantics before including them.
8. **Identity/profile:** verify Entra deployment licensing/capabilities without assuming a licence; decide profile/claim mapping, cookie/session persistence, identity linking across OIDC providers and user lifecycle.
9. **Schema/runtime baseline:** PostgreSQL is the confirmed relational database direction, but target version/provider, migration conventions, status transitions, transaction boundaries and concurrency/idempotency policy remain open.
10. **Scope selection (Q-07):** the 12-table core is the proposed minimum for this milestone; first-release feature inclusion and any conditional tables still need approval.

## 6. Documents updated

- `docs/database/vgpt-database-design.md` — revised assumptions, data dictionary, relationships, isolation and unresolved questions.
- `docs/database/vgpt-entity-relationship-diagram.md` — added platform role assignment, scoped grants and separate audit relationships.
- `docs/database/vgpt-database-screen-mapping.md` — updated Administration and Global Activity mappings without adding screens/routes.
- `docs/database/vgpt-postgresql-ddl-proposal.sql` — added three tables and scoped integrity constraints/indexes; not executed.
- `docs/database/vgpt-database-design-review.md` — updated inventory, review findings, risks and validation count.
- `outputs/mvp-database-implementation-assessment.md` — reconciled prior table mapping to the revised 46-table proposal and 12-table MVP core.
- `docs/architecture/vgpt-architecture-decision-register.md` — updated Q-04 to record the approved scoped-grant capability and remaining open values/semantics.
- `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — reconciled Q-04 direction and open grant details.
- `outputs/q-04-authorization-decision-closure.md` — recorded the later approved scoped-grant direction.
- `outputs/phase-0-architecture-approval-reconciliation.md` — reconciled Q-04 outcome and grant-matrix questions.
- `outputs/phase-0-exit-package-review.md` — added the later Q-04 status update; Phase 0 exit remains unapproved.
- `outputs/mvp-database-schema-approval-package.md` — this package.

No frontend screen/design file or application source code was modified.

## 7. Validation results and stop point

- Static inventory check found **46 `CREATE TABLE` declarations** in the revised DDL, matching the revised data dictionary and design-review count.
- The MVP assessment maps every proposed table exactly once: **12 required, 4 optional/conditional and 30 deferred**.
- The ER diagram and screen mapping include the three added tables and retain the existing navigation/screens; no new screen or route was introduced.
- Role-scope assignment constraints, grant scope-shape checks, tenant/project FKs, platform-vs-tenant/project audit separation and project-linked audit constraints were cross-checked against the DDL text.
- Polymorphic resource ownership, API authorization, enforcement of the approved audit policy, legal/contractual validation of retention/deletion and Q-04 grant values/evaluation remain explicit risks/open decisions. The audit policy baseline itself is approved; schema and database creation are not.
- **No SQL was executed.** No database, EF Core migration or backend project was created. No frontend source or completed screen was modified.
- Final schema approval, database creation and migration work are pending explicit project-owner approval. Stop here.

## Owner-approved MVP audit FK adjustment

The owner approved removing exactly these two constraints from the `audit_events` DDL: `(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id)` and `(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id)`. The `run_id` and `session_id` columns and their existing project-scope check remain. The `tenants` FK and `(tenant_id,project_id)` FK to `projects` remain, as do generic resource fields, `correlation_id`, and separate `platform_audit_events`. No `sessions` or `agent_runs` table was added to MVP. The table classification remains 46 total: 12 required, 4 optional/conditional, 30 deferred. This narrow approval does not change the overall schema approval state or Q-12 audit-policy status.

## Q-12 policy approval status

The owner approved the Q-12 MVP policy baseline and recorded it in `outputs/q-12-audit-policy-decision-closure.md`. The 365-day retention value is a configurable provisional default subject to applicable legal, regulatory and contractual requirements. Audit export, cryptographic hash chaining and protected-action audit remain outside MVP (protected-action events are gated on Q-11). This policy decision does not approve the overall schema, DDL implementation, migration, or database creation. Table scope remains 12 required, 4 optional/conditional and 30 deferred.
