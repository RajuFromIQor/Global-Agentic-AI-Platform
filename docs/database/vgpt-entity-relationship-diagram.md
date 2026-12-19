# vGPT Entity Relationship Diagrams (Proposal)

These diagrams summarize `vgpt-postgresql-ddl-proposal.sql`; they are proposal artifacts only. The SQL is not executed.

## Tenant and project ownership

```mermaid
erDiagram
  TENANTS ||--o{ TENANT_MEMBERSHIPS : contains
  USERS ||--o{ TENANT_MEMBERSHIPS : joins
  TENANT_MEMBERSHIPS ||--o{ TENANT_MEMBERSHIP_ROLES : has
  ROLES ||--o{ TENANT_MEMBERSHIP_ROLES : tenant_scope
  TENANTS ||--o{ PROJECTS : owns
  PROJECTS ||--o{ PROJECT_MEMBERSHIPS : includes
  TENANT_MEMBERSHIPS ||--o{ PROJECT_MEMBERSHIPS : membership
  PROJECT_MEMBERSHIPS ||--o{ PROJECT_MEMBERSHIP_ROLES : has
  ROLES ||--o{ PROJECT_MEMBERSHIP_ROLES : project_scope
  USERS ||--o{ PLATFORM_ROLE_ASSIGNMENTS : receives
  ROLES ||--o{ PLATFORM_ROLE_ASSIGNMENTS : platform_scope
  ROLES ||--o{ ROLE_PERMISSION_GRANTS : grants
  USERS o|--o{ ROLE_PERMISSION_GRANTS : granted_by
  TENANTS o|--o{ ROLE_PERMISSION_GRANTS : optional_tenant_scope
  PROJECTS o|--o{ ROLE_PERMISSION_GRANTS : optional_project_scope
  PROJECTS ||--o{ PROJECT_SETTINGS : configures
  PROJECTS ||--o{ POLICY_VERSIONS : governs
  TENANTS { uuid id PK }
  USERS { uuid id PK string identity_issuer string identity_subject }
  ROLES { uuid id PK string name string scope }
  TENANT_MEMBERSHIPS { uuid id PK uuid tenant_id FK uuid user_id FK }
  TENANT_MEMBERSHIP_ROLES { uuid membership_id PK uuid role_id PK string role_scope }
  PROJECTS { uuid id PK uuid tenant_id FK }
  PROJECT_MEMBERSHIPS { uuid id PK uuid tenant_id FK uuid project_id FK }
  PROJECT_MEMBERSHIP_ROLES { uuid membership_id PK uuid role_id PK string role_scope uuid tenant_id FK uuid project_id FK }
  PLATFORM_ROLE_ASSIGNMENTS { uuid user_id PK uuid role_id PK string role_scope }
  ROLE_PERMISSION_GRANTS { uuid id PK uuid role_id FK string permission_key string scope_type uuid tenant_id FK uuid project_id FK string resource_type string resource_id }
  PROJECT_SETTINGS { uuid id PK uuid tenant_id FK uuid project_id FK }
  POLICY_VERSIONS { uuid id PK uuid tenant_id FK uuid project_id FK }
```

## Project assets, MCP integrations and execution

```mermaid
erDiagram
  PROJECTS ||--o{ AGENTS : owns
  AGENTS ||--o{ AGENT_VERSIONS : versions
  AGENTS ||--o| AGENT_RUNTIME_CONFIGS : runtime
  PROJECTS ||--o{ WORKFLOWS : owns
  WORKFLOWS ||--o{ WORKFLOW_VERSIONS : versions
  PROJECTS ||--o{ PLAYBOOKS : owns
  PLAYBOOKS ||--o{ PLAYBOOK_VERSIONS : versions
  PROJECTS ||--o{ SKILLS : owns
  SKILLS ||--o{ SKILL_VERSIONS : versions
  AGENTS ||--o{ AGENT_SKILL_ASSIGNMENTS : uses
  SKILLS ||--o{ AGENT_SKILL_ASSIGNMENTS : assigned
  AGENTS ||--o{ AGENT_PLAYBOOK_ASSIGNMENTS : uses
  PLAYBOOKS ||--o{ AGENT_PLAYBOOK_ASSIGNMENTS : assigned
  TENANTS ||--o{ MCP_SERVERS : catalog
  MCP_SERVERS ||--o{ MCP_SERVER_TOOLS : discovers
  PROJECTS ||--o{ PROJECT_MCP_BINDINGS : binds
  MCP_SERVERS ||--o{ PROJECT_MCP_BINDINGS : bound_server
  PROJECT_MCP_BINDINGS ||--o{ PROJECT_MCP_TOOL_AUTHORIZATIONS : allowlists
  MCP_SERVER_TOOLS ||--o{ PROJECT_MCP_TOOL_AUTHORIZATIONS : tool
  PROJECTS ||--o{ CREDENTIAL_METADATA : stores_reference
  AGENTS ||--o{ AGENT_CREDENTIAL_ASSIGNMENTS : assigned
  CREDENTIAL_METADATA ||--o{ AGENT_CREDENTIAL_ASSIGNMENTS : reference
  PROJECTS ||--o{ REPOSITORIES : configures
  CREDENTIAL_METADATA ||--o{ REPOSITORIES : credential_reference
  REPOSITORIES ||--o{ REPOSITORY_SYNC_JOBS : sync_history
  PROJECTS ||--o{ SESSIONS : contains
  SESSIONS ||--o{ SESSION_MESSAGES : timeline
  SESSIONS ||--o{ SESSION_ATTACHMENTS : attaches
  SESSIONS ||--o{ AGENT_RUNS : work
  AGENTS ||--o{ AGENT_RUNS : executes
  AGENT_RUNS ||--o{ RUN_STEPS : steps
  AGENT_RUNS ||--o{ RUN_EVENTS : events
  AGENT_RUNS ||--o{ RUN_ARTIFACTS : outputs
  PROJECTS { uuid id PK uuid tenant_id FK }
  AGENTS { uuid id PK uuid tenant_id FK uuid project_id FK }
  AGENT_VERSIONS { uuid id PK uuid agent_id FK }
  AGENT_RUNTIME_CONFIGS { uuid id PK uuid agent_id FK }
  WORKFLOWS { uuid id PK uuid project_id FK }
  WORKFLOW_VERSIONS { uuid id PK uuid workflow_id FK }
  PLAYBOOKS { uuid id PK uuid project_id FK }
  PLAYBOOK_VERSIONS { uuid id PK uuid playbook_id FK }
  SKILLS { uuid id PK uuid project_id FK }
  SKILL_VERSIONS { uuid id PK uuid skill_id FK }
  AGENT_SKILL_ASSIGNMENTS { uuid agent_id PK uuid skill_id PK }
  AGENT_PLAYBOOK_ASSIGNMENTS { uuid agent_id PK uuid playbook_id PK }
  TENANTS { uuid id PK }
  MCP_SERVERS { uuid id PK uuid tenant_id FK }
  MCP_SERVER_TOOLS { uuid id PK uuid server_id FK }
  PROJECT_MCP_BINDINGS { uuid id PK uuid project_id FK uuid server_id FK }
  PROJECT_MCP_TOOL_AUTHORIZATIONS { uuid binding_id PK uuid tool_id PK }
  CREDENTIAL_METADATA { uuid id PK uuid project_id FK }
  REPOSITORIES { uuid id PK uuid project_id FK uuid credential_id FK }
  REPOSITORY_SYNC_JOBS { uuid id PK uuid repository_id FK }
  SESSIONS { uuid id PK uuid project_id FK }
  SESSION_MESSAGES { uuid id PK uuid session_id FK }
  SESSION_ATTACHMENTS { uuid id PK uuid session_id FK }
  AGENT_RUNS { uuid id PK uuid session_id FK uuid agent_id FK }
  RUN_STEPS { uuid id PK uuid run_id FK }
  RUN_EVENTS { uuid id PK uuid run_id FK }
  RUN_ARTIFACTS { uuid id PK uuid run_id FK }
```

## Knowledge, approvals and audit

```mermaid
erDiagram
  PROJECTS ||--o{ DOCUMENTS : owns
  DOCUMENTS ||--o{ DOCUMENT_VERSIONS : versions
  DOCUMENT_VERSIONS ||--o{ INGESTION_JOBS : processes
  PROJECTS ||--o{ APPROVAL_REQUESTS : scopes
  AGENT_RUNS ||--o{ APPROVAL_REQUESTS : may_require
  POLICY_VERSIONS ||--o{ APPROVAL_REQUESTS : snapshot
  APPROVAL_REQUESTS ||--o{ APPROVAL_DECISIONS : decisions
  TENANTS ||--o{ AUDIT_EVENTS : tenant_activity
  PROJECTS o|--o{ AUDIT_EVENTS : optional_project_activity
  USERS o|--o{ AUDIT_EVENTS : actor
  USERS o|--o{ PLATFORM_AUDIT_EVENTS : actor
  TENANTS o|--o{ PLATFORM_AUDIT_EVENTS : optional_target_tenant
  PROJECTS { uuid id PK uuid tenant_id FK }
  DOCUMENTS { uuid id PK uuid tenant_id FK uuid project_id FK }
  DOCUMENT_VERSIONS { uuid id PK uuid document_id FK }
  INGESTION_JOBS { uuid id PK uuid document_version_id FK }
  APPROVAL_REQUESTS { uuid id PK uuid run_id FK uuid policy_version_id FK }
  APPROVAL_DECISIONS { uuid id PK uuid approval_id FK uuid decided_by_user_id FK }
  AUDIT_EVENTS { uuid id PK uuid tenant_id FK uuid project_id FK uuid run_id string session_id string }
  PLATFORM_AUDIT_EVENTS { uuid id PK uuid actor_user_id FK uuid target_tenant_id FK string action string resource_type }
  AGENT_RUNS { uuid id PK uuid project_id FK }
  POLICY_VERSIONS { uuid id PK uuid project_id FK }
  SESSIONS { uuid id PK uuid project_id FK }
```

## Relationship notes

Project-owned rows include tenant and project scope, with composite foreign keys where defined in the DDL. Tenant-level MCP catalog rows carry tenant scope. The five approved roles use platform, tenant or project assignment scope; role-scope FKs prevent an assignment table from accepting a role in the wrong scope. `ROLE_PERMISSION_GRANTS` expresses configurable action grants at explicit platform/tenant/project/resource scope; its polymorphic resource identifiers still require API-side ownership validation. Platform Admin assignment is separate from company/project membership and does not automatically authorize customer project data. Platform audit is represented by `PLATFORM_AUDIT_EVENTS`; tenant/project activity is represented separately by `AUDIT_EVENTS`. The diagrams summarize proposed key relationships, not runtime authorization guarantees. In the owner-approved MVP adjustment, `AUDIT_EVENTS.run_id` and `session_id` remain traceability identifiers without database FK edges to deferred `AGENT_RUNS` and `SESSIONS`; tenant and optional tenant-bound project FKs remain.



