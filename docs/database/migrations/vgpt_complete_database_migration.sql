-- vGPT development database | New installations only | Run this file with psql.
-- From the folder containing this file, select a server where vgpt_dev is absent.
-- psql -X -h 127.0.0.1 -p 5432 -U postgres -d postgres -f vgpt_complete_database_migration.sql
-- Do not use --single-transaction. Database creation must run outside a transaction.
-- If vgpt_dev already exists, psql stops here before switching databases.
\set ON_ERROR_STOP on
CREATE DATABASE vgpt_dev WITH TEMPLATE template0;
\connect vgpt_dev
SET search_path TO public;

-- Complete EF Core migration history starts here.
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE roles (
        id uuid NOT NULL,
        name text NOT NULL,
        scope text NOT NULL,
        description text,
        CONSTRAINT "PK_roles" PRIMARY KEY (id),
        CONSTRAINT "AK_roles_id_scope" UNIQUE (id, scope),
        CONSTRAINT roles_scope_ck CHECK (scope IN ('platform','tenant','project'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE tenants (
        id uuid NOT NULL,
        name text NOT NULL,
        status text NOT NULL DEFAULT 'active',
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        updated_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_tenants" PRIMARY KEY (id),
        CONSTRAINT tenants_status_ck CHECK (status IN ('active','suspended','archived'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE users (
        id uuid NOT NULL,
        identity_issuer text NOT NULL,
        identity_subject text NOT NULL,
        display_name text,
        email text,
        status text NOT NULL DEFAULT 'active',
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        updated_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_users" PRIMARY KEY (id),
        CONSTRAINT users_status_ck CHECK (status IN ('active','disabled'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE platform_audit_events (
        id uuid NOT NULL,
        actor_user_id uuid,
        actor_type text NOT NULL,
        action text NOT NULL,
        resource_type text NOT NULL,
        resource_id text,
        target_tenant_id uuid,
        decision text,
        outcome text,
        correlation_id text,
        safe_payload jsonb NOT NULL DEFAULT ('{}'::jsonb),
        occurred_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_platform_audit_events" PRIMARY KEY (id),
        CONSTRAINT platform_audit_events_payload_ck CHECK (jsonb_typeof(safe_payload)='object'),
        CONSTRAINT "FK_platform_audit_events_tenants_target_tenant_id" FOREIGN KEY (target_tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_platform_audit_events_users_actor_user_id" FOREIGN KEY (actor_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE platform_role_assignments (
        user_id uuid NOT NULL,
        role_id uuid NOT NULL,
        role_scope text NOT NULL DEFAULT 'platform',
        assigned_by_user_id uuid,
        assigned_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_platform_role_assignments" PRIMARY KEY (user_id, role_id),
        CONSTRAINT platform_role_assignments_scope_ck CHECK (role_scope='platform'),
        CONSTRAINT "FK_platform_role_assignments_roles_role_id_role_scope" FOREIGN KEY (role_id, role_scope) REFERENCES roles (id, scope) ON DELETE RESTRICT,
        CONSTRAINT "FK_platform_role_assignments_users_assigned_by_user_id" FOREIGN KEY (assigned_by_user_id) REFERENCES users (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_platform_role_assignments_users_user_id" FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE projects (
        id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        name text NOT NULL,
        description text,
        project_type text,
        technology_stack text[] NOT NULL DEFAULT ('{}'::text[]),
        environment text,
        status text NOT NULL DEFAULT 'draft',
        created_by_user_id uuid,
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        updated_at timestamp with time zone NOT NULL DEFAULT (now()),
        archived_at timestamp with time zone,
        CONSTRAINT "PK_projects" PRIMARY KEY (id),
        CONSTRAINT "AK_projects_tenant_id_id" UNIQUE (tenant_id, id),
        CONSTRAINT projects_status_ck CHECK (status IN ('draft','active','archived','disabled')),
        CONSTRAINT "FK_projects_tenants_tenant_id" FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_projects_users_created_by_user_id" FOREIGN KEY (created_by_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE tenant_memberships (
        id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        user_id uuid NOT NULL,
        status text NOT NULL DEFAULT 'active',
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_tenant_memberships" PRIMARY KEY (id),
        CONSTRAINT "AK_tenant_memberships_tenant_id_id" UNIQUE (tenant_id, id),
        CONSTRAINT "AK_tenant_memberships_tenant_id_user_id" UNIQUE (tenant_id, user_id),
        CONSTRAINT tenant_memberships_status_ck CHECK (status IN ('active','invited','suspended','removed')),
        CONSTRAINT "FK_tenant_memberships_tenants_tenant_id" FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_tenant_memberships_users_user_id" FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE audit_events (
        id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        project_id uuid,
        actor_user_id uuid,
        actor_type text NOT NULL,
        action text NOT NULL,
        resource_type text NOT NULL,
        resource_id text,
        decision text,
        outcome text,
        correlation_id text,
        run_id uuid,
        session_id uuid,
        safe_payload jsonb NOT NULL DEFAULT ('{}'::jsonb),
        occurred_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_audit_events" PRIMARY KEY (id),
        CONSTRAINT audit_events_payload_ck CHECK (jsonb_typeof(safe_payload)='object'),
        CONSTRAINT audit_events_trace_ck CHECK (project_id IS NOT NULL OR (run_id IS NULL AND session_id IS NULL)),
        CONSTRAINT "FK_audit_events_projects_tenant_id_project_id" FOREIGN KEY (tenant_id, project_id) REFERENCES projects (tenant_id, id) ON DELETE RESTRICT,
        CONSTRAINT "FK_audit_events_tenants_tenant_id" FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_audit_events_users_actor_user_id" FOREIGN KEY (actor_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE role_permission_grants (
        id uuid NOT NULL,
        role_id uuid NOT NULL,
        permission_key text NOT NULL,
        scope_type text NOT NULL,
        tenant_id uuid,
        project_id uuid,
        resource_type text,
        resource_id text,
        granted_by_user_id uuid,
        granted_at timestamp with time zone NOT NULL DEFAULT (now()),
        revoked_by_user_id uuid,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_role_permission_grants" PRIMARY KEY (id),
        CONSTRAINT role_permission_grants_key_ck CHECK (permission_key <> ''),
        CONSTRAINT role_permission_grants_revocation_ck CHECK ((revoked_at IS NULL) = (revoked_by_user_id IS NULL)),
        CONSTRAINT role_permission_grants_scope_ck CHECK (scope_type IN ('platform','tenant','project','resource')),
        CONSTRAINT role_permission_grants_shape_ck CHECK ((scope_type='platform' AND tenant_id IS NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='tenant' AND tenant_id IS NOT NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='project' AND tenant_id IS NOT NULL AND project_id IS NOT NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='resource' AND tenant_id IS NOT NULL AND resource_type IS NOT NULL AND resource_id IS NOT NULL)),
        CONSTRAINT "FK_role_permission_grants_projects_tenant_id_project_id" FOREIGN KEY (tenant_id, project_id) REFERENCES projects (tenant_id, id) ON DELETE RESTRICT,
        CONSTRAINT "FK_role_permission_grants_roles_role_id" FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_role_permission_grants_tenants_tenant_id" FOREIGN KEY (tenant_id) REFERENCES tenants (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_role_permission_grants_users_granted_by_user_id" FOREIGN KEY (granted_by_user_id) REFERENCES users (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_role_permission_grants_users_revoked_by_user_id" FOREIGN KEY (revoked_by_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE project_memberships (
        id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        project_id uuid NOT NULL,
        user_id uuid NOT NULL,
        status text NOT NULL DEFAULT 'active',
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_project_memberships" PRIMARY KEY (id),
        CONSTRAINT "AK_project_memberships_tenant_id_project_id_id" UNIQUE (tenant_id, project_id, id),
        CONSTRAINT project_memberships_status_ck CHECK (status IN ('active','invited','suspended','removed')),
        CONSTRAINT "FK_project_memberships_projects_tenant_id_project_id" FOREIGN KEY (tenant_id, project_id) REFERENCES projects (tenant_id, id) ON DELETE RESTRICT,
        CONSTRAINT "FK_project_memberships_tenant_memberships_tenant_id_user_id" FOREIGN KEY (tenant_id, user_id) REFERENCES tenant_memberships (tenant_id, user_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE tenant_membership_roles (
        membership_id uuid NOT NULL,
        role_id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        role_scope text NOT NULL DEFAULT 'tenant',
        assigned_at timestamp with time zone NOT NULL DEFAULT (now()),
        assigned_by_user_id uuid,
        CONSTRAINT "PK_tenant_membership_roles" PRIMARY KEY (membership_id, role_id),
        CONSTRAINT tenant_membership_roles_scope_ck CHECK (role_scope='tenant'),
        CONSTRAINT "FK_tenant_membership_roles_roles_role_id_role_scope" FOREIGN KEY (role_id, role_scope) REFERENCES roles (id, scope) ON DELETE RESTRICT,
        CONSTRAINT "FK_tenant_membership_roles_tenant_memberships_tenant_id_member~" FOREIGN KEY (tenant_id, membership_id) REFERENCES tenant_memberships (tenant_id, id) ON DELETE RESTRICT,
        CONSTRAINT "FK_tenant_membership_roles_users_assigned_by_user_id" FOREIGN KEY (assigned_by_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE TABLE project_membership_roles (
        membership_id uuid NOT NULL,
        role_id uuid NOT NULL,
        tenant_id uuid NOT NULL,
        project_id uuid NOT NULL,
        role_scope text NOT NULL DEFAULT 'project',
        assigned_at timestamp with time zone NOT NULL DEFAULT (now()),
        assigned_by_user_id uuid,
        CONSTRAINT "PK_project_membership_roles" PRIMARY KEY (membership_id, role_id),
        CONSTRAINT project_membership_roles_scope_ck CHECK (role_scope='project'),
        CONSTRAINT "FK_project_membership_roles_project_memberships_tenant_id_proj~" FOREIGN KEY (tenant_id, project_id, membership_id) REFERENCES project_memberships (tenant_id, project_id, id) ON DELETE RESTRICT,
        CONSTRAINT "FK_project_membership_roles_roles_role_id_role_scope" FOREIGN KEY (role_id, role_scope) REFERENCES roles (id, scope) ON DELETE RESTRICT,
        CONSTRAINT "FK_project_membership_roles_users_assigned_by_user_id" FOREIGN KEY (assigned_by_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    INSERT INTO roles (id, description, name, scope)
    VALUES ('10000000-0000-0000-0000-000000000001', 'Global platform administration', 'Platform Admin', 'platform');
    INSERT INTO roles (id, description, name, scope)
    VALUES ('10000000-0000-0000-0000-000000000002', 'Company and tenant administration', 'Company Admin', 'tenant');
    INSERT INTO roles (id, description, name, scope)
    VALUES ('10000000-0000-0000-0000-000000000003', 'Project administration', 'Project Admin', 'project');
    INSERT INTO roles (id, description, name, scope)
    VALUES ('10000000-0000-0000-0000-000000000004', 'Authorized project operations', 'Project Member', 'project');
    INSERT INTO roles (id, description, name, scope)
    VALUES ('10000000-0000-0000-0000-000000000005', 'Read-only project access', 'Viewer', 'project');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX audit_correlation_idx ON audit_events (tenant_id, correlation_id) WHERE correlation_id IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX audit_project_time_idx ON audit_events (tenant_id, project_id, occurred_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX audit_tenant_time_idx ON audit_events (tenant_id, occurred_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_audit_events_actor_user_id" ON audit_events (actor_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_platform_audit_events_actor_user_id" ON platform_audit_events (actor_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX platform_audit_target_tenant_time_idx ON platform_audit_events (target_tenant_id, occurred_at) WHERE target_tenant_id IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX platform_audit_time_idx ON platform_audit_events (occurred_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_platform_role_assignments_assigned_by_user_id" ON platform_role_assignments (assigned_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_platform_role_assignments_role_id_role_scope" ON platform_role_assignments (role_id, role_scope);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX platform_role_assignments_user_idx ON platform_role_assignments (user_id, role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_project_membership_roles_assigned_by_user_id" ON project_membership_roles (assigned_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_project_membership_roles_role_id_role_scope" ON project_membership_roles (role_id, role_scope);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_project_membership_roles_tenant_id_project_id_membership_id" ON project_membership_roles (tenant_id, project_id, membership_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE UNIQUE INDEX "IX_project_memberships_tenant_id_project_id_user_id" ON project_memberships (tenant_id, project_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX project_memberships_user_idx ON project_memberships (tenant_id, user_id, project_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_projects_created_by_user_id" ON projects (created_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE UNIQUE INDEX "IX_projects_tenant_id_name" ON projects (tenant_id, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX projects_tenant_status_idx ON projects (tenant_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_role_permission_grants_granted_by_user_id" ON role_permission_grants (granted_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_role_permission_grants_revoked_by_user_id" ON role_permission_grants (revoked_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_role_permission_grants_tenant_id_project_id" ON role_permission_grants (tenant_id, project_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX role_permission_grants_scope_idx ON role_permission_grants (role_id, scope_type, tenant_id, project_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE UNIQUE INDEX "IX_roles_name" ON roles (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_tenant_membership_roles_assigned_by_user_id" ON tenant_membership_roles (assigned_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_tenant_membership_roles_role_id_role_scope" ON tenant_membership_roles (role_id, role_scope);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX "IX_tenant_membership_roles_tenant_id_membership_id" ON tenant_membership_roles (tenant_id, membership_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE UNIQUE INDEX "IX_tenant_memberships_tenant_id_user_id" ON tenant_memberships (tenant_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE INDEX tenant_memberships_user_idx ON tenant_memberships (user_id, tenant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    CREATE UNIQUE INDEX users_identity_uq ON users (identity_issuer, identity_subject);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218211807_InitialMvp') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261218211807_InitialMvp', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219081132_AddDevelopmentUserCredentials') THEN
    CREATE TABLE development_user_credentials (
        user_id uuid NOT NULL,
        username text NOT NULL,
        username_normalized text NOT NULL,
        password_hash text NOT NULL,
        email_normalized text NOT NULL,
        created_at timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_development_user_credentials" PRIMARY KEY (user_id),
        CONSTRAINT development_user_credentials_hash_ck CHECK (length(password_hash) > 0),
        CONSTRAINT development_user_credentials_normalized_ck CHECK (length(username_normalized) > 0 AND length(email_normalized) > 0),
        CONSTRAINT development_user_credentials_username_ck CHECK (length(trim(username)) > 0),
        CONSTRAINT "FK_development_user_credentials_users_user_id" FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219081132_AddDevelopmentUserCredentials') THEN
    CREATE UNIQUE INDEX development_user_credentials_email_uq ON development_user_credentials (email_normalized);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219081132_AddDevelopmentUserCredentials') THEN
    CREATE UNIQUE INDEX development_user_credentials_username_uq ON development_user_credentials (username_normalized);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219081132_AddDevelopmentUserCredentials') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261219081132_AddDevelopmentUserCredentials', '10.0.15');
    END IF;
END $EF$;
COMMIT;

