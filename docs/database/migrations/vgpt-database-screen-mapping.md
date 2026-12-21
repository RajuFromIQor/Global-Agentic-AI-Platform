# vGPT Database-to-Screen Mapping

**Status:** Proposal based on UI/UX Specification §§2–3. This does not define or approve APIs. Routes are source-listed proposals; “confirm” or absent routes remain unresolved.

The task says “21 navigation areas” but lists **20**. All listed areas are mapped; no extra area is inferred. Specification §3 defines 18 screens. Global activity, Administration and separate General/AI/Runtime settings pages do not each have a full screen definition.

| Area | Source | Tables / displayed data | Source-supported actions / operations | Relationships and unresolved items |
|---|---|---|---|---|
| Dashboard | §3.1 | projects, agents, agent_runs, approval_requests, documents, mcp_servers, project_mcp_bindings, run_events | Tenant summary/read of cards and recent lists; Create Project link. No aggregate table justified. | Counts and health semantics/API DTO unspecified; source routes are proposed. |
| Projects | §§3.2–3.3 | projects, project_settings, project_memberships, agents, repositories, documents | Read/search/filter; create/edit/duplicate configuration/archive/delete subject to permission; onboarding choices. | Tenant scope. Duplicate/archive/delete effects, draft/resume, seed availability and provisioning boundary unresolved. |
| Global Activity | §2.1; no §3 definition | platform_audit_events, audit_events, agent_runs, run_events, projects, sessions | Platform-scope activity and explicitly authorized tenant/project activity may be viewed in their respective scopes. | Platform events are stored separately from tenant/project events. Platform Admin has no automatic project-data access. Q-04 approves role boundaries and scoped grants; exact grant values remain unresolved. Q-12 retention and activity filters/fields remain open. No separate aggregate table. |
| Administration | §2.1; no §3 definition | tenant_memberships, tenant_membership_roles, project_memberships, project_membership_roles, platform_role_assignments, role_permission_grants, users, roles, projects, tenants | Company/tenant/project membership and role/grant administration only where authorized. | The five role baseline and scope boundaries are approved. ASP.NET Core APIs must enforce grant-management authorization; agents/MCP tools cannot self-grant. Exact permission keys, grants, invite/removal flows and grant-audit policy remain unresolved. |
| Project Overview | §3.4 | projects, agents, agent_runtime_configs, agent_runs, sessions, documents, document_versions, ingestion_jobs, repositories, repository_sync_jobs | Read project summary; links to start session/add document/configure agent/view runs/edit settings. | Same project context; independent widget failures where possible. Summary contract undefined. |
| Sessions | §3.5–3.6 | sessions, session_messages, session_attachments, agent_runs, run_events | Read/search/filter; create/open/rename/close where supported; send/attach/stream; stop if supported. | Project-scoped. Update/close and SSE routes to confirm; idempotency/reconnect contract unresolved. |
| Runs | §3.7 | agent_runs, run_steps, run_events, run_artifacts, approvals, decisions, audit_events, sessions, agents | Read/filter/detail; retry/cancel where permitted; download artifact; approve/reject where authorized. | Backend status authoritative; retry/cancel eligibility, logs/artifact contracts and idempotency unresolved. Proposed routes not approved. |
| Agents | §3.8 | agents, agent_versions, agent_runtime_configs, agent skill/playbook/credential/MCP assignment tables, skills, playbooks, credentials | Create/read/update; enable/disable/start/stop/restart/health/delete as supported. | Permitted roles/executors and lifecycle APIs unresolved; runtime actions authorized/audited. |
| Workflows | §3.9 | workflows, workflow_versions, agents, policy_versions, approvals | Create/edit/validate/save draft/publish/disable/delete. | Mermaid vs structured format Q-09; versioning/approval-rule semantics unresolved. |
| Documents | §3.10 | documents, document_versions, ingestion_jobs, session_attachments where applicable | Upload/index/read/detail/status/retry if supported/delete. | Storage references only. File types/limits/scanning Q-08; indexing contract unresolved; no vector table assumed. |
| Repositories | §3.11 | repositories, repository_sync_jobs, credential_metadata | Add/read/edit/test/remove. | Test endpoint to confirm; provider and permissions unresolved; credential value never echoed. |
| Playbooks | §3.12 | playbooks, playbook_versions, agent_playbook_assignments, agents | Create/edit/duplicate/preview/validate/publish/delete. | Explicit version/publication. Content validation and immutable-history details unresolved. |
| Skills | §3.13 | skills, skill_versions, agent_skill_assignments, agents | Create/edit/preview/publish/delete. | Only approved skills assignable to production agents; approval and role semantics unresolved. |
| MCP Integrations | §3.14 | mcp_servers, mcp_server_tools, project_mcp_bindings, project_mcp_tool_authorizations, agent_mcp_tool_assignments, credential_metadata | Add/test/discover/bind/assign/disable/remove. | Discovery is not authorization. Initial servers/tools Q-10; transport/configuration unresolved. |
| Credentials | §3.15 | credential_metadata, agent_credential_assignments, repositories and MCP credential references | Add/rotate/revoke/test reference as available; read metadata. | Write-only secrets. Vault/provider/service identity unresolved Q-13. |
| Approvals | §3.17 | approval_requests, approval_decisions, agent_runs, policy_versions, audit_events | Read queue/detail; approve/reject with comment where required. | P0/P1 Q-07; protected actions and rights Q-11; expiry/supersession/concurrency unresolved. |
| Policies | §3.16 | policy_versions, project_settings, agents, MCP tool authorizations, approval_requests | Read/edit/save/reset/confirm as authorized. | Flexible policy document; exact rules unresolved. Server policy authoritative; changes require authorization/audit. |
| General Settings | §§2, 3.16 | projects, project_settings category general | Read/update/save/reset/confirm profile. | Name, description, stack, environment. Confirmation boundary/API proposed. |
| AI Settings | §§2, 3.16 | project_settings category ai, policy_versions | Read/update if exposed. | Provider/deployment, token budget, timeout/fallback named; actual decisions unresolved. |
| Runtime Settings | §§2, 3.8, 3.16 | project_settings category runtime, agent_runtime_configs, agents | Read/update when exposed; lifecycle actions under Agents. | Limits/timeouts/budgets/workspace conditional; runtime implementation/API unverified. |

## API mapping caution

Specification §3 calls routes proposed and requires OpenAPI verification. Step 3 reports no backend, OpenAPI, schema or tested endpoint exists. This mapping defines no route, DTO, HTTP semantics or authorization contract.

## Coverage check

- All 20 named areas above are mapped; the stated count of 21 conflicts with the supplied list.
- All 18 Section 3 definitions are covered: Dashboard; Projects; Create Project wizard; Project overview; Sessions; Session/chat workspace; Runs; Agents; Workflows; Knowledge documents; Repositories; Playbooks; Skills; MCP integrations; Credentials; Project settings/policies; Approvals; Audit logs (mapped with Global Activity/Governance context).
- Global Activity, Administration and separate General/AI/Runtime entries have no standalone full Section 3 definitions. Their mapping does not invent screen behavior.

