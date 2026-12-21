-- vGPT database proposal only. NOT executed. No extension or cloud-provider assumption.
-- UUID values are application generated. PostgreSQL is the confirmed relational
-- database direction; this schema and its implementation remain unapproved.

CREATE TABLE tenants (
  id uuid PRIMARY KEY, name text NOT NULL, status text NOT NULL DEFAULT 'active',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT tenants_status_ck CHECK (status IN ('active','suspended','archived'))
);
CREATE TABLE users (
  id uuid PRIMARY KEY, identity_issuer text NOT NULL, identity_subject text NOT NULL,
  display_name text, email text, status text NOT NULL DEFAULT 'active',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT users_identity_uq UNIQUE(identity_issuer, identity_subject),
  CONSTRAINT users_status_ck CHECK (status IN ('active','disabled'))
);
CREATE TABLE roles (
  id uuid PRIMARY KEY, name text NOT NULL UNIQUE, scope text NOT NULL, description text,
  UNIQUE(id,scope),
  CONSTRAINT roles_scope_ck CHECK (scope IN ('platform','tenant','project'))
);
CREATE TABLE tenant_memberships (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL REFERENCES tenants(id), user_id uuid NOT NULL REFERENCES users(id),
  status text NOT NULL DEFAULT 'active', created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,id), UNIQUE(tenant_id,user_id), CHECK(status IN ('active','invited','suspended','removed'))
);
CREATE TABLE tenant_membership_roles (
  tenant_id uuid NOT NULL, membership_id uuid NOT NULL, role_id uuid NOT NULL,
  role_scope text NOT NULL DEFAULT 'tenant',
  assigned_at timestamptz NOT NULL DEFAULT now(), assigned_by_user_id uuid REFERENCES users(id),
  PRIMARY KEY(membership_id,role_id),
  FOREIGN KEY(tenant_id,membership_id) REFERENCES tenant_memberships(tenant_id,id),
  FOREIGN KEY(role_id,role_scope) REFERENCES roles(id,scope),
  CHECK(role_scope='tenant')
);
CREATE TABLE projects (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL REFERENCES tenants(id), name text NOT NULL, description text,
  project_type text, technology_stack text[] NOT NULL DEFAULT '{}', environment text,
  status text NOT NULL DEFAULT 'draft', created_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  archived_at timestamptz, UNIQUE(tenant_id,id), UNIQUE(tenant_id,name),
  CHECK(status IN ('draft','active','archived','disabled'))
);
CREATE TABLE project_memberships (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, user_id uuid NOT NULL,
  status text NOT NULL DEFAULT 'active', created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,user_id),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,user_id) REFERENCES tenant_memberships(tenant_id,user_id),
  CHECK(status IN ('active','invited','suspended','removed'))
);
CREATE TABLE project_membership_roles (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, membership_id uuid NOT NULL,
  role_id uuid NOT NULL, role_scope text NOT NULL DEFAULT 'project',
  assigned_at timestamptz NOT NULL DEFAULT now(),
  assigned_by_user_id uuid REFERENCES users(id), PRIMARY KEY(membership_id,role_id),
  FOREIGN KEY(tenant_id,project_id,membership_id) REFERENCES project_memberships(tenant_id,project_id,id),
  FOREIGN KEY(role_id,role_scope) REFERENCES roles(id,scope),
  CHECK(role_scope='project')
);
CREATE TABLE platform_role_assignments (
  user_id uuid NOT NULL REFERENCES users(id), role_id uuid NOT NULL,
  role_scope text NOT NULL DEFAULT 'platform',
  assigned_by_user_id uuid REFERENCES users(id), assigned_at timestamptz NOT NULL DEFAULT now(),
  PRIMARY KEY(user_id,role_id),
  FOREIGN KEY(role_id,role_scope) REFERENCES roles(id,scope),
  CHECK(role_scope='platform')
);
CREATE TABLE role_permission_grants (
  id uuid PRIMARY KEY, role_id uuid NOT NULL REFERENCES roles(id),
  permission_key text NOT NULL, scope_type text NOT NULL,
  tenant_id uuid REFERENCES tenants(id), project_id uuid,
  resource_type text, resource_id text,
  granted_by_user_id uuid REFERENCES users(id), granted_at timestamptz NOT NULL DEFAULT now(),
  revoked_by_user_id uuid REFERENCES users(id), revoked_at timestamptz,
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(permission_key <> ''),
  CHECK(scope_type IN ('platform','tenant','project','resource')),
  CHECK(
    (scope_type='platform' AND tenant_id IS NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL)
    OR (scope_type='tenant' AND tenant_id IS NOT NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL)
    OR (scope_type='project' AND tenant_id IS NOT NULL AND project_id IS NOT NULL AND resource_type IS NULL AND resource_id IS NULL)
    OR (scope_type='resource' AND tenant_id IS NOT NULL AND resource_type IS NOT NULL AND resource_id IS NOT NULL)
  ),
  CHECK((revoked_at IS NULL) = (revoked_by_user_id IS NULL))
);
CREATE TABLE project_settings (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL,
  category text NOT NULL, config jsonb NOT NULL DEFAULT '{}', version integer NOT NULL DEFAULT 1,
  updated_by_user_id uuid REFERENCES users(id), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,category),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(category IN ('general','ai','runtime')),
  CHECK(jsonb_typeof(config)='object'), CHECK(version > 0)
);
CREATE TABLE policy_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL,
  version integer NOT NULL, status text NOT NULL, policy_document jsonb NOT NULL,
  created_by_user_id uuid REFERENCES users(id), created_at timestamptz NOT NULL DEFAULT now(),
  published_at timestamptz, UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,version),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('draft','published','retired')), CHECK(version > 0), CHECK(jsonb_typeof(policy_document)='object')
);
CREATE TABLE agents (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  role_name text NOT NULL, description text, status text NOT NULL DEFAULT 'disabled',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,name),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('enabled','disabled','archived'))
);
CREATE TABLE agent_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL,
  version integer NOT NULL, description text, executor text, image_reference text,
  supported_work_types text[] NOT NULL DEFAULT '{}', configuration jsonb NOT NULL DEFAULT '{}',
  status text NOT NULL DEFAULT 'draft', created_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), published_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,agent_id,version),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  CHECK(version > 0), CHECK(status IN ('draft','published','retired')), CHECK(jsonb_typeof(configuration)='object')
);
CREATE TABLE agent_runtime_configs (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL,
  runtime_config jsonb NOT NULL DEFAULT '{}', health_status text, last_health_at timestamptz,
  last_run_at timestamptz, updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,agent_id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  CHECK(jsonb_typeof(runtime_config)='object')
);
CREATE TABLE workflows (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  description text, workflow_type text, status text NOT NULL DEFAULT 'draft',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,name),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('draft','published','disabled','archived'))
);
CREATE TABLE workflow_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, workflow_id uuid NOT NULL,
  version integer NOT NULL, definition_format text NOT NULL, definition text NOT NULL,
  structured_definition jsonb, status text NOT NULL DEFAULT 'draft', created_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), published_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,workflow_id,version),
  FOREIGN KEY(tenant_id,project_id,workflow_id) REFERENCES workflows(tenant_id,project_id,id),
  CHECK(version > 0), CHECK(definition_format IN ('mermaid','structured')), CHECK(status IN ('draft','published','retired'))
);
CREATE TABLE playbooks (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  description text, work_type text, status text NOT NULL DEFAULT 'draft',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,name),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('draft','published','disabled','archived'))
);
CREATE TABLE playbook_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, playbook_id uuid NOT NULL,
  version integer NOT NULL, prompt_template text NOT NULL, context_schema jsonb NOT NULL DEFAULT '{}',
  status text NOT NULL DEFAULT 'draft', created_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), published_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,playbook_id,version),
  FOREIGN KEY(tenant_id,project_id,playbook_id) REFERENCES playbooks(tenant_id,project_id,id),
  CHECK(version > 0), CHECK(status IN ('draft','published','retired')), CHECK(jsonb_typeof(context_schema)='object')
);
CREATE TABLE skills (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  description text, category text, status text NOT NULL DEFAULT 'draft',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,name),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('draft','published','disabled','archived'))
);
CREATE TABLE skill_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, skill_id uuid NOT NULL,
  version integer NOT NULL, markdown_content text NOT NULL, applicable_roles text[] NOT NULL DEFAULT '{}',
  status text NOT NULL DEFAULT 'draft', created_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), published_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,skill_id,version),
  FOREIGN KEY(tenant_id,project_id,skill_id) REFERENCES skills(tenant_id,project_id,id),
  CHECK(version > 0), CHECK(status IN ('draft','published','retired'))
);
CREATE TABLE credential_metadata (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  credential_type text NOT NULL, integration_name text, secret_reference text NOT NULL,
  status text NOT NULL DEFAULT 'active', created_at timestamptz NOT NULL DEFAULT now(),
  last_rotated_at timestamptz, revoked_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,name),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('active','revoked','unavailable'))
);
CREATE TABLE mcp_servers (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL REFERENCES tenants(id), name text NOT NULL,
  description text, transport text NOT NULL, endpoint_or_command text NOT NULL,
  arguments jsonb NOT NULL DEFAULT '[]', environment_references jsonb NOT NULL DEFAULT '{}',
  status text NOT NULL DEFAULT 'disabled', created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,id), UNIQUE(tenant_id,name), CHECK(transport IN ('http','stdio','other')),
  CHECK(status IN ('enabled','disabled','unavailable')),
  CHECK(jsonb_typeof(arguments)='array'), CHECK(jsonb_typeof(environment_references)='object')
);
CREATE TABLE mcp_server_tools (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, server_id uuid NOT NULL, external_tool_key text NOT NULL,
  name text NOT NULL, description text, input_schema jsonb, discovered_at timestamptz NOT NULL DEFAULT now(),
  active boolean NOT NULL DEFAULT true, UNIQUE(tenant_id,id), UNIQUE(tenant_id,server_id,id),
  UNIQUE(tenant_id,server_id,external_tool_key),
  FOREIGN KEY(tenant_id,server_id) REFERENCES mcp_servers(tenant_id,id)
);
CREATE TABLE project_mcp_bindings (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, server_id uuid NOT NULL,
  status text NOT NULL DEFAULT 'disabled', created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,server_id),
  UNIQUE(tenant_id,project_id,server_id,id),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,server_id) REFERENCES mcp_servers(tenant_id,id), CHECK(status IN ('enabled','disabled'))
);
CREATE TABLE project_mcp_tool_authorizations (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, server_id uuid NOT NULL,
  binding_id uuid NOT NULL, tool_id uuid NOT NULL,
  updated_by_user_id uuid REFERENCES users(id), updated_at timestamptz NOT NULL DEFAULT now(),
  PRIMARY KEY(tenant_id,project_id,binding_id,tool_id),
  FOREIGN KEY(tenant_id,project_id,server_id,binding_id) REFERENCES project_mcp_bindings(tenant_id,project_id,server_id,id),
  FOREIGN KEY(tenant_id,server_id,tool_id) REFERENCES mcp_server_tools(tenant_id,server_id,id)
);
CREATE TABLE agent_skill_assignments (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL, skill_id uuid NOT NULL,
  skill_version_id uuid, assigned_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(agent_id,skill_id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,skill_id) REFERENCES skills(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,skill_version_id) REFERENCES skill_versions(tenant_id,project_id,id)
);
CREATE TABLE agent_playbook_assignments (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL, playbook_id uuid NOT NULL,
  playbook_version_id uuid, assigned_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(agent_id,playbook_id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,playbook_id) REFERENCES playbooks(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,playbook_version_id) REFERENCES playbook_versions(tenant_id,project_id,id)
);
CREATE TABLE agent_credential_assignments (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL, credential_id uuid NOT NULL,
  assigned_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(agent_id,credential_id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,credential_id) REFERENCES credential_metadata(tenant_id,project_id,id)
);
CREATE TABLE agent_mcp_tool_assignments (
  tenant_id uuid NOT NULL, project_id uuid NOT NULL, agent_id uuid NOT NULL,
  binding_id uuid NOT NULL, tool_id uuid NOT NULL, assigned_at timestamptz NOT NULL DEFAULT now(),
  PRIMARY KEY(agent_id,binding_id,tool_id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,binding_id) REFERENCES project_mcp_bindings(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,tool_id) REFERENCES mcp_server_tools(tenant_id,id),
  FOREIGN KEY(tenant_id,project_id,binding_id,tool_id)
    REFERENCES project_mcp_tool_authorizations(tenant_id,project_id,binding_id,tool_id)
);
CREATE TABLE repositories (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, provider text NOT NULL,
  organization text, repository_name text NOT NULL, default_branch text, credential_id uuid,
  connection_status text, last_sync_at timestamptz, created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,project_id,credential_id) REFERENCES credential_metadata(tenant_id,project_id,id)
);
CREATE TABLE repository_sync_jobs (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, repository_id uuid NOT NULL,
  status text NOT NULL, started_at timestamptz, completed_at timestamptz, safe_error jsonb,
  correlation_id text, created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,repository_id) REFERENCES repositories(tenant_id,project_id,id),
  CHECK(status IN ('queued','running','completed','failed','cancelled'))
);
CREATE TABLE sessions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, title text,
  created_by_user_id uuid REFERENCES users(id), status text NOT NULL DEFAULT 'open',
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(), closed_at timestamptz,
  UNIQUE(tenant_id,project_id,id), FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('open','closed','archived'))
);
CREATE TABLE session_messages (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, session_id uuid NOT NULL,
  sequence_no bigint NOT NULL, speaker_type text NOT NULL, speaker_user_id uuid REFERENCES users(id),
  content text NOT NULL, safe_metadata jsonb NOT NULL DEFAULT '{}', idempotency_key text,
  created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,project_id,id),
  UNIQUE(tenant_id,project_id,session_id,sequence_no), UNIQUE(tenant_id,project_id,session_id,idempotency_key),
  UNIQUE(tenant_id,project_id,session_id,id),
  FOREIGN KEY(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id),
  CHECK(speaker_type IN ('user','assistant','system','agent')), CHECK(jsonb_typeof(safe_metadata)='object')
);
CREATE TABLE session_attachments (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, session_id uuid NOT NULL,
  message_id uuid, storage_reference text NOT NULL, file_name text NOT NULL, media_type text,
  byte_size bigint, uploaded_by_user_id uuid REFERENCES users(id), created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,session_id,message_id) REFERENCES session_messages(tenant_id,project_id,session_id,id),
  CHECK(byte_size IS NULL OR byte_size >= 0)
);
CREATE TABLE agent_runs (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, session_id uuid,
  agent_id uuid, requester_user_id uuid REFERENCES users(id), work_type text, status text NOT NULL,
  idempotency_key text, correlation_id text, requested_action text, safe_error jsonb,
  created_at timestamptz NOT NULL DEFAULT now(), started_at timestamptz, completed_at timestamptz,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,idempotency_key),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,project_id,session_id) REFERENCES sessions(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,agent_id) REFERENCES agents(tenant_id,project_id,id),
  CHECK(status IN ('queued','running','awaiting_approval','completed','failed','cancelled'))
);
CREATE TABLE run_steps (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, run_id uuid NOT NULL,
  sequence_no integer NOT NULL, step_type text NOT NULL, name text, status text NOT NULL,
  started_at timestamptz, completed_at timestamptz, safe_error jsonb, safe_output jsonb,
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,run_id,sequence_no),
  FOREIGN KEY(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id),
  CHECK(sequence_no > 0), CHECK(status IN ('queued','running','awaiting_approval','completed','failed','skipped','cancelled'))
);
CREATE TABLE run_events (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, run_id uuid NOT NULL,
  sequence_no bigint NOT NULL, event_type text NOT NULL, occurred_at timestamptz NOT NULL DEFAULT now(),
  correlation_id text, safe_payload jsonb NOT NULL DEFAULT '{}',
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,run_id,sequence_no),
  FOREIGN KEY(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id),
  CHECK(jsonb_typeof(safe_payload)='object')
);
CREATE TABLE run_artifacts (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, run_id uuid NOT NULL,
  storage_reference text NOT NULL, name text NOT NULL, media_type text, byte_size bigint,
  created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id),
  CHECK(byte_size IS NULL OR byte_size >= 0)
);
CREATE TABLE documents (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, name text NOT NULL,
  title text, description text, artifact_type text, file_type text, tags text[] NOT NULL DEFAULT '{}',
  status text NOT NULL DEFAULT 'uploaded', uploaded_by_user_id uuid REFERENCES users(id),
  created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(status IN ('uploaded','stored','processing','indexed','failed','archived'))
);
CREATE TABLE document_versions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, document_id uuid NOT NULL,
  version integer NOT NULL, storage_reference text NOT NULL, converted_content_reference text,
  checksum text, byte_size bigint, indexing_status text NOT NULL DEFAULT 'pending',
  created_by_user_id uuid REFERENCES users(id), created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,document_id,version),
  FOREIGN KEY(tenant_id,project_id,document_id) REFERENCES documents(tenant_id,project_id,id),
  CHECK(version > 0), CHECK(byte_size IS NULL OR byte_size >= 0),
  CHECK(indexing_status IN ('pending','uploaded','stored','converted','chunked','embedded','indexed','failed'))
);
CREATE TABLE ingestion_jobs (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, document_version_id uuid NOT NULL,
  status text NOT NULL, current_stage text, failed_stage text, safe_error jsonb,
  idempotency_key text, started_at timestamptz, completed_at timestamptz, created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE(tenant_id,project_id,id), UNIQUE(tenant_id,project_id,idempotency_key),
  FOREIGN KEY(tenant_id,project_id,document_version_id) REFERENCES document_versions(tenant_id,project_id,id),
  CHECK(status IN ('queued','running','completed','failed','cancelled'))
);
CREATE TABLE approval_requests (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, run_id uuid,
  requester_user_id uuid REFERENCES users(id), requested_action text NOT NULL,
  target_resource_type text NOT NULL, target_resource_id text, risk_summary text, evidence jsonb NOT NULL DEFAULT '{}',
  policy_version_id uuid, status text NOT NULL DEFAULT 'pending', created_at timestamptz NOT NULL DEFAULT now(), expires_at timestamptz,
  UNIQUE(tenant_id,project_id,id), FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  FOREIGN KEY(tenant_id,project_id,run_id) REFERENCES agent_runs(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,policy_version_id) REFERENCES policy_versions(tenant_id,project_id,id),
  CHECK(jsonb_typeof(evidence)='object'), CHECK(status IN ('pending','approved','rejected','expired','superseded'))
);
CREATE TABLE approval_decisions (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL, project_id uuid NOT NULL, approval_id uuid NOT NULL,
  decided_by_user_id uuid NOT NULL REFERENCES users(id), decision text NOT NULL, comment text,
  decided_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,project_id,id),
  FOREIGN KEY(tenant_id,project_id,approval_id) REFERENCES approval_requests(tenant_id,project_id,id),
  CHECK(decision IN ('approved','rejected'))
);
CREATE TABLE audit_events (
  id uuid PRIMARY KEY, tenant_id uuid NOT NULL REFERENCES tenants(id), project_id uuid,
  actor_user_id uuid REFERENCES users(id), actor_type text NOT NULL, action text NOT NULL,
  resource_type text NOT NULL, resource_id text, decision text, outcome text,
  correlation_id text, run_id uuid, session_id uuid, safe_payload jsonb NOT NULL DEFAULT '{}',
  occurred_at timestamptz NOT NULL DEFAULT now(),
  FOREIGN KEY(tenant_id,project_id) REFERENCES projects(tenant_id,id),
  CHECK(jsonb_typeof(safe_payload)='object'),
  CHECK(project_id IS NOT NULL OR (run_id IS NULL AND session_id IS NULL))
);
CREATE TABLE platform_audit_events (
  id uuid PRIMARY KEY, actor_user_id uuid REFERENCES users(id), actor_type text NOT NULL,
  action text NOT NULL, resource_type text NOT NULL, resource_id text,
  target_tenant_id uuid REFERENCES tenants(id), decision text, outcome text,
  correlation_id text, safe_payload jsonb NOT NULL DEFAULT '{}',
  occurred_at timestamptz NOT NULL DEFAULT now(),
  CHECK(jsonb_typeof(safe_payload)='object')
);

-- Access-path indexes. Tenant/project-leading indexes support scoped queries.
CREATE INDEX projects_tenant_status_idx ON projects(tenant_id,status);
CREATE INDEX tenant_memberships_user_idx ON tenant_memberships(user_id,tenant_id);
CREATE INDEX project_memberships_user_idx ON project_memberships(tenant_id,user_id,project_id);
CREATE INDEX platform_role_assignments_user_idx ON platform_role_assignments(user_id,role_id);
CREATE INDEX role_permission_grants_scope_idx ON role_permission_grants(role_id,scope_type,tenant_id,project_id);
CREATE INDEX sessions_recent_idx ON sessions(tenant_id,project_id,updated_at DESC);
CREATE INDEX messages_timeline_idx ON session_messages(tenant_id,project_id,session_id,sequence_no);
CREATE INDEX runs_queue_idx ON agent_runs(tenant_id,project_id,status,created_at DESC);
CREATE INDEX runs_global_activity_idx ON agent_runs(tenant_id,created_at DESC);
CREATE INDEX run_events_timeline_idx ON run_events(tenant_id,project_id,run_id,sequence_no);
CREATE INDEX approvals_queue_idx ON approval_requests(tenant_id,project_id,status,created_at DESC);
CREATE INDEX docs_status_idx ON documents(tenant_id,project_id,status,updated_at DESC);
CREATE INDEX audit_project_time_idx ON audit_events(tenant_id,project_id,occurred_at DESC);
CREATE INDEX audit_tenant_time_idx ON audit_events(tenant_id,occurred_at DESC);
CREATE INDEX audit_correlation_idx ON audit_events(tenant_id,correlation_id) WHERE correlation_id IS NOT NULL;
CREATE INDEX platform_audit_time_idx ON platform_audit_events(occurred_at DESC);
CREATE INDEX platform_audit_target_tenant_time_idx ON platform_audit_events(target_tenant_id,occurred_at DESC)
  WHERE target_tenant_id IS NOT NULL;
CREATE INDEX ingestion_status_idx ON ingestion_jobs(tenant_id,project_id,status,created_at DESC);
CREATE INDEX repository_sync_recent_idx ON repository_sync_jobs(tenant_id,project_id,repository_id,created_at DESC);

-- Intentionally no RLS policy, storage extension, vector extension, trigger, or
-- cascading-delete policy is asserted. Those require explicit implementation review.


