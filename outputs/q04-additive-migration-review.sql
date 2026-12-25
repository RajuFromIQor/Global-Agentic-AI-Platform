START TRANSACTION;
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM role_permission_grants) THEN
        RAISE EXCEPTION 'Q-04 migration stopped: existing permission grants require a reviewed, verified-only backfill.';
    END IF;
END $$;

ALTER TABLE role_permission_grants DROP CONSTRAINT "FK_role_permission_grants_roles_role_id";

ALTER TABLE role_permission_grants ADD definition_version integer NOT NULL DEFAULT 1;

ALTER TABLE role_permission_grants ADD effect text NOT NULL DEFAULT 'allow';

ALTER TABLE role_permission_grants ADD role_scope text;

CREATE TABLE permission_definitions (
    permission_key text NOT NULL,
    version integer NOT NULL,
    resource_type text NOT NULL,
    action text NOT NULL,
    compatible_scopes text[] NOT NULL,
    is_enabled boolean NOT NULL DEFAULT TRUE,
    requires_human_approval boolean NOT NULL DEFAULT FALSE,
    description text NOT NULL,
    CONSTRAINT "PK_permission_definitions" PRIMARY KEY (permission_key, version),
    CONSTRAINT permission_definitions_key_ck CHECK (permission_key <> ''),
    CONSTRAINT permission_definitions_scopes_ck CHECK (cardinality(compatible_scopes) > 0),
    CONSTRAINT permission_definitions_version_ck CHECK (version > 0)
);

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('access.bootstrap.company_admin', 1, 'company_admin', ARRAY['tenant']::text[], 'Run a separately verified tenant-specific first administrator process.', TRUE, 'access.bootstrap');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('company.audit.read', 1, 'read', ARRAY['tenant']::text[], 'Read the exact tenant audit stream.', TRUE, 'company.audit');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('company.members.manage', 1, 'manage', ARRAY['tenant']::text[], 'Manage memberships in the exact company.', TRUE, 'company.members');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('company.members.read', 1, 'read', ARRAY['tenant']::text[], 'Read memberships in the exact company.', TRUE, 'company.members');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('company.profile.read', 1, 'read', ARRAY['tenant']::text[], 'Read the exact company profile.', TRUE, 'company.profile');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('company.profile.update', 1, 'update', ARRAY['tenant']::text[], 'Update the exact company profile.', TRUE, 'company.profile');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('company.projects.create', 1, 'create', ARRAY['tenant']::text[], 'Create a project in the exact company.', TRUE, 'company.projects');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('platform.audit.read', 1, 'read', ARRAY['platform']::text[], 'Read the platform audit stream.', TRUE, 'platform.audit');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('platform.settings.read', 1, 'read', ARRAY['platform']::text[], 'Read platform settings.', TRUE, 'platform.settings');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('platform.settings.update', 1, 'update', ARRAY['platform']::text[], 'Update platform settings.', TRUE, 'platform.settings');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('platform.tenants.create', 1, 'create', ARRAY['platform']::text[], 'Create a tenant security boundary.', TRUE, 'platform.tenants');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('platform.tenants.read', 1, 'read', ARRAY['platform']::text[], 'Read limited tenant directory metadata.', TRUE, 'platform.tenants');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('project.audit.read', 1, 'read', ARRAY['project']::text[], 'Read the exact project audit stream.', TRUE, 'project.audit');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.members.manage', 1, 'manage', ARRAY['project']::text[], 'Manage memberships in the exact project.', TRUE, 'project.members');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('project.members.read', 1, 'read', ARRAY['project']::text[], 'Read memberships in the exact project.', TRUE, 'project.members');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('project.metadata.read', 1, 'read', ARRAY['project']::text[], 'Read metadata for the exact project.', TRUE, 'project.metadata');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.metadata.update', 1, 'update', ARRAY['project']::text[], 'Update metadata for the exact project.', TRUE, 'project.metadata');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.resources.create', 1, 'create', ARRAY['project']::text[], 'Create an authorized project resource.', TRUE, 'project.resources');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.resources.delete', 1, 'delete', ARRAY['resource']::text[], 'Delete an owned project resource.', TRUE, 'project.resources');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('project.resources.read', 1, 'read', ARRAY['project','resource']::text[], 'Read project resources after ownership validation.', TRUE, 'project.resources');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.resources.update', 1, 'update', ARRAY['project','resource']::text[], 'Update an owned project resource.', TRUE, 'project.resources');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.runs.cancel', 1, 'cancel', ARRAY['resource']::text[], 'Cancel an exact project run.', TRUE, 'project.runs');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('project.runs.execute', 1, 'execute', ARRAY['project']::text[], 'Execute a project run.', TRUE, 'project.runs');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('project.runs.read', 1, 'read', ARRAY['project','resource']::text[], 'Read authorized project run metadata.', TRUE, 'project.runs');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, is_enabled, resource_type)
VALUES ('rbac.catalog.read', 1, 'read', ARRAY['platform','tenant','project']::text[], 'Read permission definitions available at the requested scope.', TRUE, 'rbac.catalog');

INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('rbac.permission.grant', 1, 'grant', ARRAY['platform','tenant','project','resource']::text[], 'Grant or revoke a permission at one exact scope.', TRUE, 'rbac.permission');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('rbac.role.assign', 1, 'assign', ARRAY['platform','tenant','project']::text[], 'Assign or revoke a role at one exact scope.', TRUE, 'rbac.role');
INSERT INTO permission_definitions (permission_key, version, action, compatible_scopes, description, requires_human_approval, resource_type)
VALUES ('rbac.role.lifecycle', 1, 'lifecycle', ARRAY['tenant','project']::text[], 'Manage custom role lifecycle; disabled while custom roles are deferred.', TRUE, 'rbac.role');

UPDATE permission_definitions
SET is_enabled = false
WHERE requires_human_approval = true
   OR permission_key IN ('rbac.role.lifecycle', 'access.bootstrap.company_admin');

ALTER TABLE role_permission_grants ALTER COLUMN role_scope SET NOT NULL;

CREATE INDEX "IX_role_permission_grants_permission_key_definition_version" ON role_permission_grants (permission_key, definition_version);

CREATE UNIQUE INDEX role_permission_grants_active_uq ON role_permission_grants (role_id, role_scope, permission_key, definition_version, scope_type, tenant_id, project_id, resource_type, resource_id) NULLS NOT DISTINCT WHERE revoked_at IS NULL;

ALTER TABLE role_permission_grants ADD CONSTRAINT role_permission_grants_effect_ck CHECK (effect IN ('allow','deny'));

CREATE INDEX permission_definitions_enabled_idx ON permission_definitions (is_enabled, permission_key);

ALTER TABLE role_permission_grants ADD CONSTRAINT "FK_role_permission_grants_permission_definitions_permission_ke~" FOREIGN KEY (permission_key, definition_version) REFERENCES permission_definitions (permission_key, version) ON DELETE RESTRICT;

ALTER TABLE role_permission_grants ADD CONSTRAINT "FK_role_permission_grants_roles_role_id_role_scope" FOREIGN KEY (role_id, role_scope) REFERENCES roles (id, scope) ON DELETE RESTRICT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261221213405_AddQ04PermissionDefinitionsAndGrantScoping', '10.0.15');

COMMIT;

