# vGPT Database Design Proposal

**Status:** Revised review proposal only. This file does not represent an approved production schema. The SQL companion has not been run.

## 1. Objectives and scope

This relational proposal covers entities needed for the approved UI/UX specification and the project-owner-approved identity and authorization directions. It is intentionally a database design artifact, not ORM models, migrations, an API contract, or implementation. The Step 3 capability inventory says the project has no existing API/database contract; illustrative routes remain proposed. PostgreSQL is the confirmed relational database direction, but this schema and DDL remain unapproved. See unresolved items below.

Sources: UI/UX Specification §§1.3–1.4, 2–3, 7–8, 12; Execution Plan §§3, 6–7, 11; Step 2 Foundation; Step 3 API and Capability Inventory; Step 4 Decision Register.

## 2. Design assumptions and constraints

- UUID primary keys are application generated. No extension or sequence strategy is required.
- PostgreSQL `timestamptz`, `text`, arrays, JSONB and standard FK/check/unique constraints are used. DDL is a proposal.
- Tenant-scoped shared catalog entities include tenant ID; project-owned entities carry both `tenant_id` and `project_id`. Composite foreign keys bind child records to the same tenant/project as their parents.
- Identity is external: `users` stores provider-neutral issuer/subject references and non-secret profile metadata. Q-03 approves Microsoft Entra ID initially through OIDC Authorization Code Flow with PKCE, secure HTTP-only web-session cookies and ASP.NET Core API token validation/authorization; the database does not store passwords or tokens. Provider-neutral references preserve the stated future OIDC direction.
- Q-04 approves Platform Admin, Company Admin, Project Admin, Project Member and Viewer, with platform/tenant/project role scopes. Role assignment is separate from `role_permission_grants`; grant rows express explicit allow permissions at platform, tenant, project or resource scope. Absence of an active grant means no grant. Exact permission keys, grant assignments and effective authorization policy remain unresolved. Membership alone never widens scope.
- Platform-level audit records are separate from tenant/project-level audit records. Platform audit records do not contain project-scope columns; tenant/project audit records remain in `audit_events`.
- Secret values are never stored. Credential and integration fields contain secure references and non-secret metadata only. The reference format/provider is unresolved.
- JSONB is limited to flexible settings, policy/version definitions, safe event metadata, or discovered schemas. It is not a replacement for core relationship tables.
- Storage references are opaque references; no file bytes or provider-specific URI convention is prescribed. No vector/chunk/embedding table is proposed because pgvector and vector-search requirements are unresolved.
- Workflow/agent/playbook/skill content is versioned. The schema allows Mermaid or structured workflow content because both are mentioned in §3.9; which format is required remains open.
- No cascade-delete behavior is encoded. Hard delete, soft delete, retention, legal hold, export and archival behavior require decisions. Status/archival fields are not a substitute for approved retention policy.
- Status checks below are proposal-level examples to make lifecycle fields bounded; authoritative states must match backend contracts, which do not yet exist.
- Proposed tables are justified by explicit named screen fields, workflows, security controls, or the user's database-design domain list. Unspecified semantics are not implied by these tables.

## 3. Domain model and complete table/column data dictionary

PK/FK and constraints shown in `vgpt-postgresql-ddl-proposal.sql` are the exact proposal. `?` means nullable. Timestamps are `timestamptz`; IDs are `uuid`; flexible structures are `jsonb`; text arrays are `text[]`.

### Tenant, identity, membership, projects

| Table | Purpose; columns (name: type, required unless `?`) |
|---|---|
| `tenants` | Tenant boundary. `id uuid`, `name text`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `users` | Provider-neutral person reference. `id uuid`, `identity_issuer text`, `identity_subject text`, `display_name text?`, `email text?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `roles` | Approved baseline role catalog. `id uuid`, `name text`, `scope text`, `description text?`. Scope is `platform`, `tenant`, or `project`; Q-04 role names/scopes are Platform Admin/platform, Company Admin/tenant, and Project Admin, Project Member, Viewer/project. Grants are modeled separately. |
| `tenant_memberships` | User membership in a tenant. `id uuid`, `tenant_id uuid`, `user_id uuid`, `status text`, `created_at timestamptz`. |
| `tenant_membership_roles` | Tenant role assignment, constrained to tenant-scoped roles. `tenant_id uuid`, `membership_id uuid`, `role_id uuid`, `role_scope text`, `assigned_at timestamptz`, `assigned_by_user_id uuid?`. |
| `projects` | Tenant-owned project/profile. `id uuid`, `tenant_id uuid`, `name text`, `description text?`, `project_type text?`, `technology_stack text[]`, `environment text?`, `status text`, `created_by_user_id uuid?`, `created_at timestamptz`, `updated_at timestamptz`, `archived_at timestamptz?`. |
| `project_memberships` | Tenant user assigned to one project. `id uuid`, `tenant_id uuid`, `project_id uuid`, `user_id uuid`, `status text`, `created_at timestamptz`. |
| `project_membership_roles` | Project role assignment, constrained to project-scoped roles. `tenant_id uuid`, `project_id uuid`, `membership_id uuid`, `role_id uuid`, `role_scope text`, `assigned_at timestamptz`, `assigned_by_user_id uuid?`. |
| `platform_role_assignments` | Global platform role assignment (including Platform Admin), separate from company/project memberships. `user_id uuid`, `role_id uuid`, `role_scope text`, `assigned_by_user_id uuid?`, `assigned_at timestamptz`. |
| `role_permission_grants` | Configurable positive grant record with explicit scope. `id uuid`, `role_id uuid`, `permission_key text`, `scope_type text`, `tenant_id uuid?`, `project_id uuid?`, `resource_type text?`, `resource_id text?`, `granted_by_user_id uuid?`, `granted_at timestamptz`, `revoked_by_user_id uuid?`, `revoked_at timestamptz?`. Scope-shape checks require identifiers appropriate to platform/tenant/project/resource scope; project/tenant FKs prevent a mismatched project tenant. Absence of an active row grants nothing. Exact permission keys and grant policy remain open. |
| `project_settings` | Versioned-category current settings record. `id uuid`, `tenant_id uuid`, `project_id uuid`, `category text`, `config jsonb`, `version integer`, `updated_by_user_id uuid?`, `updated_at timestamptz`. General, AI and runtime are categories, not separate unsubstantiated schemas. |
| `policy_versions` | Project policy snapshots. `id uuid`, `tenant_id uuid`, `project_id uuid`, `version integer`, `status text`, `policy_document jsonb`, `created_by_user_id uuid?`, `created_at timestamptz`, `published_at timestamptz?`. Rule format remains open. |

### Agents, workflows, reusable assets, credentials and MCP

| Table | Purpose; columns |
|---|---|
| `agents` | Project agent identity/role. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `role_name text`, `description text?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `agent_versions` | Versioned agent definition. `id uuid`, `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `version integer`, `description text?`, `executor text?`, `image_reference text?`, `supported_work_types text[]`, `configuration jsonb`, `status text`, `created_by_user_id uuid?`, `created_at timestamptz`, `published_at timestamptz?`. Executor and configuration contract unresolved. |
| `agent_runtime_configs` | Runtime configuration/health summary per agent. `id uuid`, `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `runtime_config jsonb`, `health_status text?`, `last_health_at timestamptz?`, `last_run_at timestamptz?`, `updated_at timestamptz`. |
| `workflows` | Project workflow identity. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `description text?`, `workflow_type text?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `workflow_versions` | Workflow source/version. `id uuid`, `tenant_id uuid`, `project_id uuid`, `workflow_id uuid`, `version integer`, `definition_format text`, `definition text`, `structured_definition jsonb?`, `status text`, `created_by_user_id uuid?`, `created_at timestamptz`, `published_at timestamptz?`. |
| `playbooks` | Project playbook identity. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `description text?`, `work_type text?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `playbook_versions` | Prompt/context versions. `id uuid`, `tenant_id uuid`, `project_id uuid`, `playbook_id uuid`, `version integer`, `prompt_template text`, `context_schema jsonb`, `status text`, `created_by_user_id uuid?`, `created_at timestamptz`, `published_at timestamptz?`. |
| `skills` | Project skill identity. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `description text?`, `category text?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. |
| `skill_versions` | Markdown and role compatibility versions. `id uuid`, `tenant_id uuid`, `project_id uuid`, `skill_id uuid`, `version integer`, `markdown_content text`, `applicable_roles text[]`, `status text`, `created_by_user_id uuid?`, `created_at timestamptz`, `published_at timestamptz?`. |
| `credential_metadata` | Non-secret credential metadata and secure-reference pointer. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `credential_type text`, `integration_name text?`, `secret_reference text`, `status text`, `created_at timestamptz`, `last_rotated_at timestamptz?`, `revoked_at timestamptz?`. Never store the referenced secret itself. |
| `mcp_servers` | Tenant catalog server configuration with secret references only. `id uuid`, `tenant_id uuid`, `name text`, `description text?`, `transport text`, `endpoint_or_command text`, `arguments jsonb`, `environment_references jsonb`, `status text`, `created_at timestamptz`, `updated_at timestamptz`. Secret references must be references, never values. |
| `mcp_server_tools` | Discovered tool metadata, not an authorization grant. `id uuid`, `tenant_id uuid`, `server_id uuid`, `external_tool_key text`, `name text`, `description text?`, `input_schema jsonb?`, `discovered_at timestamptz`, `active boolean`. |
| `project_mcp_bindings` | Server binding to a project. `id uuid`, `tenant_id uuid`, `project_id uuid`, `server_id uuid`, `status text`, `created_at timestamptz`. |
| `project_mcp_tool_authorizations` | Explicit project allowlist entries; presence of a row is the authorization record. `tenant_id uuid`, `project_id uuid`, `server_id uuid`, `binding_id uuid`, `tool_id uuid`, `updated_by_user_id uuid?`, `updated_at timestamptz`. Composite keys bind the row to a tool on the bound server; agent assignment references this allowlist row. Database design does not replace runtime authorization. |
| `agent_skill_assignments` | Agent-to-skill assignment and optional pinned version. `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `skill_id uuid`, `skill_version_id uuid?`, `assigned_at timestamptz`. |
| `agent_playbook_assignments` | Agent-to-playbook assignment and optional pinned version. `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `playbook_id uuid`, `playbook_version_id uuid?`, `assigned_at timestamptz`. |
| `agent_credential_assignments` | Agent-to-credential-reference assignment. `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `credential_id uuid`, `assigned_at timestamptz`. |
| `agent_mcp_tool_assignments` | Agent-to-bound-tool assignment record. `tenant_id uuid`, `project_id uuid`, `agent_id uuid`, `binding_id uuid`, `tool_id uuid`, `assigned_at timestamptz`. Assignment must not be interpreted as approval absent policy. |

### Sessions, execution, knowledge, approvals and audit

| Table | Purpose; columns |
|---|---|
| `sessions` | Project conversation. `id uuid`, `tenant_id uuid`, `project_id uuid`, `title text?`, `created_by_user_id uuid?`, `status text`, `created_at timestamptz`, `updated_at timestamptz`, `closed_at timestamptz?`. |
| `session_messages` | Ordered user/assistant/agent timeline entries. `id uuid`, `tenant_id uuid`, `project_id uuid`, `session_id uuid`, `sequence_no bigint`, `speaker_type text`, `speaker_user_id uuid?`, `content text`, `safe_metadata jsonb`, `idempotency_key text?`, `created_at timestamptz`. Secret-bearing raw tool payloads are not appropriate here. |
| `session_attachments` | Metadata/reference for attached files. `id uuid`, `tenant_id uuid`, `project_id uuid`, `session_id uuid`, `message_id uuid?`, `storage_reference text`, `file_name text`, `media_type text?`, `byte_size bigint?`, `uploaded_by_user_id uuid?`, `created_at timestamptz`. |
| `agent_runs` | Asynchronous work/run lifecycle and correlation. `id uuid`, `tenant_id uuid`, `project_id uuid`, `session_id uuid?`, `agent_id uuid?`, `requester_user_id uuid?`, `work_type text?`, `status text`, `idempotency_key text?`, `correlation_id text?`, `requested_action text?`, `safe_error jsonb?`, `created_at timestamptz`, `started_at timestamptz?`, `completed_at timestamptz?`. |
| `run_steps` | Ordered execution steps. `id uuid`, `tenant_id uuid`, `project_id uuid`, `run_id uuid`, `sequence_no integer`, `step_type text`, `name text?`, `status text`, `started_at timestamptz?`, `completed_at timestamptz?`, `safe_error jsonb?`, `safe_output jsonb?`. |
| `run_events` | Ordered event/timeline records. `id uuid`, `tenant_id uuid`, `project_id uuid`, `run_id uuid`, `sequence_no bigint`, `event_type text`, `occurred_at timestamptz`, `correlation_id text?`, `safe_payload jsonb`. SSE/replay contract remains unresolved. |
| `run_artifacts` | Metadata and opaque artifact location. `id uuid`, `tenant_id uuid`, `project_id uuid`, `run_id uuid`, `storage_reference text`, `name text`, `media_type text?`, `byte_size bigint?`, `created_at timestamptz`. |
| `documents` | Knowledge item metadata. `id uuid`, `tenant_id uuid`, `project_id uuid`, `name text`, `title text?`, `description text?`, `artifact_type text?`, `file_type text?`, `tags text[]`, `status text`, `uploaded_by_user_id uuid?`, `created_at timestamptz`, `updated_at timestamptz`. |
| `document_versions` | Immutable source/content version references and indexing state. `id uuid`, `tenant_id uuid`, `project_id uuid`, `document_id uuid`, `version integer`, `storage_reference text`, `converted_content_reference text?`, `checksum text?`, `byte_size bigint?`, `indexing_status text`, `created_by_user_id uuid?`, `created_at timestamptz`. No vector representation mandated. |
| `ingestion_jobs` | Processing lifecycle per document version. `id uuid`, `tenant_id uuid`, `project_id uuid`, `document_version_id uuid`, `status text`, `current_stage text?`, `failed_stage text?`, `safe_error jsonb?`, `idempotency_key text?`, `started_at timestamptz?`, `completed_at timestamptz?`, `created_at timestamptz`. |
| `repositories` | Project source repository configuration and sync summary. `id uuid`, `tenant_id uuid`, `project_id uuid`, `provider text`, `organization text?`, `repository_name text`, `default_branch text?`, `credential_id uuid?`, `connection_status text?`, `last_sync_at timestamptz?`, `created_at timestamptz`, `updated_at timestamptz`. |
| `repository_sync_jobs` | Repository synchronization attempts. `id uuid`, `tenant_id uuid`, `project_id uuid`, `repository_id uuid`, `status text`, `started_at timestamptz?`, `completed_at timestamptz?`, `safe_error jsonb?`, `correlation_id text?`, `created_at timestamptz`. |
| `approval_requests` | Durable protected-action request and evidence reference. `id uuid`, `tenant_id uuid`, `project_id uuid`, `run_id uuid?`, `requester_user_id uuid?`, `requested_action text`, `target_resource_type text`, `target_resource_id text?`, `risk_summary text?`, `evidence jsonb`, `policy_version_id uuid?`, `status text`, `created_at timestamptz`, `expires_at timestamptz?`. |
| `approval_decisions` | Immutable decision record. `id uuid`, `tenant_id uuid`, `project_id uuid`, `approval_id uuid`, `decided_by_user_id uuid`, `decision text`, `comment text?`, `decided_at timestamptz`. |
| `audit_events` | Searchable tenant/project activity with safe payload. `id uuid`, `tenant_id uuid`, `project_id uuid?`, `actor_user_id uuid?`, `actor_type text`, `action text`, `resource_type text`, `resource_id text?`, `decision text?`, `outcome text?`, `correlation_id text?`, `run_id uuid?`, `session_id uuid?`, `safe_payload jsonb`, `occurred_at timestamptz`. Run/session identifiers are retained for traceability but have no database-level FK validation in the approved MVP adjustment; project scope is still required when either is populated. Append-only and retention need enforcement beyond this DDL. |
| `platform_audit_events` | Separate platform-scope activity. `id uuid`, `actor_user_id uuid?`, `actor_type text`, `action text`, `resource_type text`, `resource_id text?`, `target_tenant_id uuid?`, `decision text?`, `outcome text?`, `correlation_id text?`, `safe_payload jsonb`, `occurred_at timestamptz`. Has no project/run/session columns; retention/redaction and immutable-write enforcement remain policy/operational concerns. |

## 4. Relationships and cardinality

- Tenant 1:N tenant memberships and projects; user 1:N tenant memberships. A user may belong to multiple tenants/companies. Tenant memberships may receive tenant-scoped role assignments.
- Platform users may receive platform-scoped roles through `platform_role_assignments`; this relationship does not create a tenant/project membership or customer project data access.
- Project 1:N project memberships, settings categories, policy versions, agents, workflows, playbooks, skills, sessions, runs, repositories, documents and MCP bindings. Project memberships receive project-scoped role assignments.
- Roles 1:N `role_permission_grants`. Each record names a permission key and explicit platform, tenant, project or resource target scope. A grant is evaluated only with an applicable role assignment and the user's explicit membership; it cannot widen that membership's scope.
- Agent 1:N versions and 0:1 runtime config. Workflow, playbook, skill, and document each have 1:N versions. Document version 1:N ingestion jobs.
- Session 1:N messages, attachments and runs. Run 1:N steps, events, artifacts and approval requests. Approval request 1:N decisions is structurally possible, but one final decision policy / supersession behavior is unresolved.
- MCP server 1:N discovered tools and project bindings; project binding N:M tools through explicit tool authorization rows. Agents can be assigned tools and credential references.
- Project repositories can reference project credential metadata. No external identity row or globally shared server is assumed.

See the companion ER diagrams for key-level cardinalities.

## 5. Constraints, indexes and transaction/concurrency considerations

Unique keys prevent duplicate identity subject pairs, tenant membership, project membership, project names within a tenant, per-project settings category, platform role assignment and duplicate version numbers. Checks bound role assignment scope, grant scope shape, proposed status/format values and positive sequence/version/size fields. Composite FKs enforce same-tenant and same-project parentage for most project-owned records; assignment tables reference roles with a matching scope. Query indexes lead with tenant/project and support common recent lists, grant evaluation, run and approval queues, timelines, audit filters and ingestion/sync history. For `audit_events`, the owner-approved MVP adjustment removes only the two FKs to deferred `agent_runs` and `sessions`; the identifiers remain but are not validated against those tables by PostgreSQL.

Mutations that create related rows (project + initial settings; message + run; approval + event; ingestion job + version state) require transactions in an eventual service contract. The database proposal cannot choose API transaction boundaries. Sequence allocation, run idempotency-key scope, optimistic concurrency/version updates, duplicate approval decisions, event ordering, retries, retention partitioning and serialization/isolation level are not decided. Uniqueness constraints provide only the exact duplicate protection declared; they do not constitute a complete idempotency contract.

## 6. Tenant and project isolation

Project tables carry tenant and project IDs, reference `projects(tenant_id,id)` and use composite FKs to parents with the same scope. Project memberships reference the user's membership in the same tenant. User identities are global external references; company and project access are mediated through explicit memberships. `platform_role_assignments` is separate from both membership tables. `role_permission_grants` stores explicit grant scope and has tenant/project FK checks where those IDs are supplied. These are integrity checks, not complete authorization: ASP.NET Core APIs must check the active user's applicable role assignment, explicit memberships, grant, resource ownership and action on every request. A Platform Admin assignment does not grant customer project-data access by itself. PostgreSQL RLS is only a candidate safeguard; no policies, session context mechanism or bypass rules are approved. The SQL includes no RLS enablement.

Review required: some actor/creator/assignee user FKs are intentionally simple `users(id)` references and therefore prove identity existence but do not themselves prove membership or authority in the owning tenant/project. Backend authorization must enforce that. `resource_type`/`resource_id` grant targets are polymorphic and cannot use a direct FK to every resource table; API logic must verify resource existence and tenant/project ownership. Grant conflict, inheritance and scope-intersection behavior must be approved; the proposed least-privilege behavior is that absence of an active grant means deny, and an effective grant cannot widen the membership's scope. Similar care is needed for agent-to-MCP authorization consistency; see review risks.

## 7. Lifecycle, deletion, audit and retention

Statuses represent proposed persisted lifecycle summaries for tenants, memberships, projects, role grants, agents/assets, sessions, runs, ingestion, repositories, MCP bindings, approvals and policies. Exact backend enums are not established. No delete cascade is specified; FK defaults restrict deletion when referenced. Archive/revoke/disable states support visible lifecycle history but do not settle deletion semantics. Platform events are stored separately in `platform_audit_events`; tenant/project events are stored in `audit_events`. The MVP DDL retains tenant and tenant/project integrity FKs for tenant/project events; nullable run/session IDs have no FK validation until their target tables are in scope. The owner has approved the Q-12 policy baseline: mandatory event categories, controlled append-only writes, restricted normal DB updates/deletes, protected backups/monitoring (no MVP hash chaining), secret exclusion and redaction, configurable retention by category/stream with provisional 365-day default subject to applicable obligations, no MVP export, controlled expiry/legal holds, and actor categories. Q-12 does not make these controls effective in DDL; exact operational enforcement and legal applicability remain. The spec requires audit records append-only according to approved retention and redaction of secrets (Specification §3.18). DDL cannot guarantee append-only behavior, redaction, retention, export policy or legal holds without approved policies and service/database enforcement.

## 8. Credential and sensitive-data handling

Only references and safe metadata are intended to be stored. No password, API key, access token, MCP credential, secret value, container control credential or raw credential-bearing diagnostic belongs in these tables. The DDL cannot validate the contents of arbitrary text/JSONB reference/configuration fields as safe; the owner-approved Q-12 allowlisting/redaction policy requires application validation and review before persistence. `safe_payload`, `safe_error`, `evidence`, and configuration fields require strict allowlisting/redaction; JSONB itself does not make data safe. Secret vault/provider/service identity remain unresolved (Specification §§3.14–3.15, 7; Step 4 Q-13 / proposed technology register).

## 9. Open questions and unresolved decisions

- Q-03: verify Entra tenant licensing/capabilities before deployment; define profile/claim mapping, session persistence, and whether multiple OIDC identities can link to one user.
- Q-04: approved roles and boundaries are recorded; exact configurable permission keys/grants, overlap/precedence and grant-management authorization remain open.
- Step 4 Q-07: MVP inclusion/priority of global activity, Administration, P1 screens, Approvals and Audit.
- Step 4 Q-08: accepted file types, limits, scan/validation and failure states.
- Step 4 Q-09: Mermaid-only versus structured workflow requirement.
- Step 4 Q-10: initial MCP servers/tools and global-vs-tenant catalog ownership.
- Step 4 Q-11: protected actions, approver eligibility, approval expiry, mandatory comment, concurrency and supersession semantics.
- Step 4 Q-12: policy baseline approved. Applicable legal/regulatory/contractual retention constraints, category-specific configuration, deletion/archive implementation evidence and operational ownership remain. Export and cryptographic hash chaining are deferred from MVP; protected-action auditing is gated on Q-11.
- Step 4 Q-13: approved environments/services/regions and secret/storage provider.
- Step 4 Q-14: concurrency, latency, availability, streaming/reconnect targets and event replay contract.
- Step 4 Q-15: named decision owners/signatories.
- Specification §12 / Step 3: project draft/resume behavior; project duplication/archive/delete semantics; session rename/close; retry/cancel contract; storage-provider behavior; ingestion/indexing definitions; repository test/sync; agent executor/runtime configuration; MCP transport and safe diagnostics; policy document shape; approval action payload/evidence; audit visibility/export; user profile and invitation/removal behavior.
- How are grant overlaps, role combinations, revocation timing and membership/grant scope intersection resolved? The proposal has no role inheritance and must not widen access beyond explicit membership.
- Should a project-linked resource grant require `project_id` for every resource type, or may tenant-owned resources be represented with tenant scope and no project ID? Resource ownership resolution remains an API responsibility.

## 10. Source traceability

Screen and operation traceability, including proposed-versus-undefined API notes, is in `vgpt-database-screen-mapping.md`. All route names there are quoted only as source mappings and are not endorsed as contracts. Full design source list: UI/UX Specification §§1.3–1.4, 2–3, 6–8, 12; Execution Plan §§3–7, 9, 11, 15; `vGPT/README.md`; `vGPT/docs/discovery/phase-0-step-2-project-foundation.md`; `vGPT/docs/discovery/phase-0-step-3-api-capability-inventory.md`; `vGPT/docs/discovery/phase-0-step-4-decision-register-and-baseline.md`; parent workspace `docs/discovery/phase-0-step-1-requirements-review.md`.


