# vGPT Database Design Review

**Decision state:** Overall schema/database creation remains not approved; the owner separately approved the audit FK adjustment recorded in `outputs/mvp-audit-schema-decision-closure.md`. PostgreSQL DDL has not been executed.

## Proposed inventory

| Domain | Count |
|---|---:|
| Tenant, identity, membership, authorization and project configuration | 12 |
| Agents, workflow/reusable assets, integrations, credentials and repositories | 20 |
| Sessions and execution | 7 |
| Knowledge and ingestion | 3 |
| Governance, approvals and audit | 4 |
| **Total proposed tables** | **46** |

The original 43 entities plus three Q-04/Q-12-derived tables are described in vgpt-database-design.md; primary keys, foreign keys, checks and indexes are proposed in vgpt-postgresql-ddl-proposal.sql. The revised DDL remains unapproved and unexecuted.

## Relationship and screen coverage

- Tenant/project relationships are explicit; composite FKs enforce scope consistency for most project-owned data. Project membership binds to a user's membership in the same tenant.
- Versioned definitions, session history, execution steps/events/artifacts, document ingestion, approvals and audit lineage are represented.
- All 20 navigation labels supplied in the task are mapped. The task says 21, but lists 20; no unlisted screen was invented.
- All 18 Section 3 screen definitions are represented. Global Activity, Administration and standalone General/AI/Runtime settings do not have independent complete Section 3 definitions; mappings are limited to supported context.
- Source-listed API routes remain proposed. Step 3 confirms there is no existing API contract.

## Design choices and remaining approval requirements

1. PostgreSQL is the confirmed relational database direction; schema, version/provider and implementation approval remain open.
2. UUIDs are application-generated; no extension dependency.
3. Provider-neutral issuer/subject references for the owner-approved initial Microsoft Entra ID / OIDC integration; no passwords or access tokens are stored. Entra deployment capabilities/licensing must be verified.
4. The five Q-04 baseline roles have platform, tenant and project scopes; separate platform role assignment and configurable role permission grants are proposed. Exact grant values and policy resolution remain open.
5. Platform-level audit events are separate from tenant/project audit events. Tenant/project scoped identifiers and composite FKs remain; backend authorization is mandatory. RLS is only evaluated, not enabled.
6. No raw secrets, file bytes, provider-specific storage path, pgvector, embedding schema or cloud/secret provider is selected.
7. Versioned content and JSONB policy/settings snapshots are used where contracts remain unresolved.
8. FK defaults restrict deletion. No cascade, retention period or hard-delete behavior is approved.
9. Status/check lists are provisional and must match future contracts.
10. The design covers named business domains, not an approved MVP commitment.

## Security and isolation review

Positive coverage: tenant/project IDs on owned records; scoped FKs on most project data; multi-company user membership; project membership references membership in the same tenant; role scope constraints; explicit scoped role grants; Platform Admin assignment is separate from tenant/project memberships; platform audit is separated from tenant/project audit; credential references only; MCP discovery separated from project authorization; audit/event payloads designated safe/redacted; approval/run lineage.

Known limits and risks:

- Scope constraints do not authorize users; application authorization must protect every operation.
- Several creator/requester/actor/grantor references prove user existence only, not tenant membership or authority. Application authorization must verify membership and grant-management authority.
- MCP server/tool/binding authorization rows include composite keys so the tool is constrained to the bound server, and agent tool assignments reference an explicit allowlist row. This is a proposed integrity improvement; runtime authorization still must check it.
- Owner-approved Q-12 policy requires append-only audit writes, redaction and separate platform-vs-tenant streams, but the DDL does not enforce them. Retention uses a configurable, provisional 365-day default subject to legal/regulatory/contractual obligations. Approval single-decision semantics remain open under Q-11.
- `audit_events` retains tenant and optional tenant-bound project FKs, plus the check requiring project scope when run/session identifiers are populated. Its `run_id` and `session_id` columns have no database-level FK validation in this phase. Platform events use a separate table without project/run/session columns. Actor membership, event completeness and write immutability still need enforcement/policy.
- `role_permission_grants` uses polymorphic resource identifiers; DDL cannot prove that a resource exists or belongs to the stated tenant/project. APIs must validate ownership and enforce no-widening scope semantics.
- Explicit grants do not themselves prove the subject has a matching role assignment/membership. API authorization must require both and must not let agents/MCP tools change grants.
- Platform Admin's role assignment is modeled separately and has no implicit project-data grant; exceptional access must be explicit under a separately approved policy.
- Session content and tool outputs may carry sensitive data; safe field names do not enforce redaction.

## Design risks

- State machines and transitions are not finalized; checks may change after API/runtime contracts.
- Idempotency key scope and retention, concurrent event numbering, approval decisions and settings concurrency remain unresolved.
- Workflow/policy/settings JSONB has no approved schema.
- Upload scanning, storage consistency, retention, versioning and deletion are undecided.
- 46 tables are the revised complete domain proposal, not a minimum release commitment; MVP inclusion remains subject to Step 4 Q-07. The MVP assessment recommends 12 core tables, conditional on logical schema approval.
- Navigation-count mismatch: 21 stated, 20 items supplied.

## Unresolved decisions and source limitations

- Q-03: Entra licensing/capability verification, profile/claim mapping, session persistence and future multiple-identity linking.
- Q-04: approved roles and boundaries are represented; grant values, conflict/precedence, revocation and grant-administration policy remain open.
- Q-07: MVP and screen inclusion.
- Q-08: upload types/limits.
- Q-09: workflow authoring.
- Q-10: MCP scope.
- Q-11: approval rules.
- Q-12 policy baseline is approved; legal/contractual validation, detailed field mapping, enforcement design and operational ownership remain. Export/hash chaining are deferred; protected-action audit is gated on Q-11.
- Q-13: environments and provider choices.
- Q-14: performance, concurrency and streaming.
- Q-15: owners/signatories.
- Step 3 reports no backend, OpenAPI, database schema, migration or tested endpoint in this greenfield project. Routes are not contracts.
- Step 1 report is in the parent task workspace, not vGPT/docs.
- Named DOCX sources were found in Downloads; extracted text is in workspace work/spec.txt and work/plan.txt. The specification labels route examples proposed and requires OpenAPI verification.
- No screenshot archive is included in the current task files; screenshots cannot establish database keys/contracts.
- Step 4 says the Phase 0 exit gate and sign-offs are not recorded complete.

## Items requiring approval before implementation

Confirm target PostgreSQL version; verify Entra deployment capability/licensing; resolve profile/session and identity-linking details; approve grant values and scope resolution; decide MVP; validate applicable file/storage/secret and Q-12 legal/retention requirements; approve workflow/policy schemas, MCP assignment invariant, Q-11 approval semantics, audit enforcement details and statuses; confirm event ordering/idempotency/concurrency/replay; close remaining integrity gaps; approve final DDL and migration plan in a separately authorized step.

## Validation record

- Table declarations: 46 (12 + 20 + 7 + 3 + 4).
- Primary keys are defined for all tables; applicable foreign keys, role-scope links, explicit grant scope checks, separate platform audit table and the MCP allowlist linkage are expressed in the DDL.
- Navigation: all 20 provided labels mapped; stated count of 21 remains ambiguous.
- Screen definitions: all 18 §3 definitions covered; standalone-unspecified navigation areas identified.
- Isolation: composite tenant/project FKs broadly used with documented limitations; tenant/project audit cross-scope references are constrained; polymorphic resource grant ownership still requires API verification.
- Secrets: no raw secret values designed; reference/redaction policy remains open.
- Run/session, approval and tenant/project audit records remain represented and linked; platform audit has a separate table.
- DDL execution/database connection: none.
- Application source code, SQL execution, database creation and migrations: none. The modified artifacts are documentation and an unexecuted DDL proposal only.



## Owner-approved MVP audit FK adjustment

The owner approved removal of only the `audit_events` composite FKs to `agent_runs` and `sessions`, which are deferred outside the MVP. The nullable `run_id` and `session_id` columns and the project-scope check remain. Tenant and composite tenant/project FKs, generic resource fields, correlation ID, and separate `platform_audit_events` remain. Run/session identifiers have no database-level FK validation in this phase. This keeps the 46-table proposal and 12/4/30 MVP classification unchanged; the overall schema remains unapproved for database creation. See the closure report for validation evidence.

## Q-12 audit policy status

The owner-approved policy baseline is recorded in `outputs/q-12-audit-policy-decision-closure.md`. It does not approve this overall schema or database creation and does not alter the table classification. The DDL remains a proposal and does not enforce append-only behavior, field redaction, retention, deletion or access control. The 365-day default is provisional pending applicable legal, regulatory and contractual review.
