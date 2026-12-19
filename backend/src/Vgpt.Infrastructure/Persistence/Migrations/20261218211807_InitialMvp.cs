using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vgpt.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialMvp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    scope = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                    table.UniqueConstraint("AK_roles_id_scope", x => new { x.id, x.scope });
                    table.CheckConstraint("roles_scope_ck", "scope IN ('platform','tenant','project')");
                });

            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenants", x => x.id);
                    table.CheckConstraint("tenants_status_ck", "status IN ('active','suspended','archived')");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_issuer = table.Column<string>(type: "text", nullable: false),
                    identity_subject = table.Column<string>(type: "text", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("users_status_ck", "status IN ('active','disabled')");
                });

            migrationBuilder.CreateTable(
                name: "platform_audit_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_type = table.Column<string>(type: "text", nullable: false),
                    action = table.Column<string>(type: "text", nullable: false),
                    resource_type = table.Column<string>(type: "text", nullable: false),
                    resource_id = table.Column<string>(type: "text", nullable: true),
                    target_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    decision = table.Column<string>(type: "text", nullable: true),
                    outcome = table.Column<string>(type: "text", nullable: true),
                    correlation_id = table.Column<string>(type: "text", nullable: true),
                    safe_payload = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_platform_audit_events", x => x.id);
                    table.CheckConstraint("platform_audit_events_payload_ck", "jsonb_typeof(safe_payload)='object'");
                    table.ForeignKey(
                        name: "FK_platform_audit_events_tenants_target_tenant_id",
                        column: x => x.target_tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_platform_audit_events_users_actor_user_id",
                        column: x => x.actor_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "platform_role_assignments",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_scope = table.Column<string>(type: "text", nullable: false, defaultValue: "platform"),
                    assigned_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_platform_role_assignments", x => new { x.user_id, x.role_id });
                    table.CheckConstraint("platform_role_assignments_scope_ck", "role_scope='platform'");
                    table.ForeignKey(
                        name: "FK_platform_role_assignments_roles_role_id_role_scope",
                        columns: x => new { x.role_id, x.role_scope },
                        principalTable: "roles",
                        principalColumns: new[] { "id", "scope" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_platform_role_assignments_users_assigned_by_user_id",
                        column: x => x.assigned_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_platform_role_assignments_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    project_type = table.Column<string>(type: "text", nullable: true),
                    technology_stack = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'::text[]"),
                    environment = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "draft"),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projects", x => x.id);
                    table.UniqueConstraint("AK_projects_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("projects_status_ck", "status IN ('draft','active','archived','disabled')");
                    table.ForeignKey(
                        name: "FK_projects_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_projects_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_memberships",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenant_memberships", x => x.id);
                    table.UniqueConstraint("AK_tenant_memberships_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("AK_tenant_memberships_tenant_id_user_id", x => new { x.tenant_id, x.user_id });
                    table.CheckConstraint("tenant_memberships_status_ck", "status IN ('active','invited','suspended','removed')");
                    table.ForeignKey(
                        name: "FK_tenant_memberships_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tenant_memberships_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "audit_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_type = table.Column<string>(type: "text", nullable: false),
                    action = table.Column<string>(type: "text", nullable: false),
                    resource_type = table.Column<string>(type: "text", nullable: false),
                    resource_id = table.Column<string>(type: "text", nullable: true),
                    decision = table.Column<string>(type: "text", nullable: true),
                    outcome = table.Column<string>(type: "text", nullable: true),
                    correlation_id = table.Column<string>(type: "text", nullable: true),
                    run_id = table.Column<Guid>(type: "uuid", nullable: true),
                    session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    safe_payload = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_events", x => x.id);
                    table.CheckConstraint("audit_events_payload_ck", "jsonb_typeof(safe_payload)='object'");
                    table.CheckConstraint("audit_events_trace_ck", "project_id IS NOT NULL OR (run_id IS NULL AND session_id IS NULL)");
                    table.ForeignKey(
                        name: "FK_audit_events_projects_tenant_id_project_id",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_audit_events_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_audit_events_users_actor_user_id",
                        column: x => x.actor_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_permission_grants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_key = table.Column<string>(type: "text", nullable: false),
                    scope_type = table.Column<string>(type: "text", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    project_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_type = table.Column<string>(type: "text", nullable: true),
                    resource_id = table.Column<string>(type: "text", nullable: true),
                    granted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    granted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    revoked_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_permission_grants", x => x.id);
                    table.CheckConstraint("role_permission_grants_key_ck", "permission_key <> ''");
                    table.CheckConstraint("role_permission_grants_revocation_ck", "(revoked_at IS NULL) = (revoked_by_user_id IS NULL)");
                    table.CheckConstraint("role_permission_grants_scope_ck", "scope_type IN ('platform','tenant','project','resource')");
                    table.CheckConstraint("role_permission_grants_shape_ck", "(scope_type='platform' AND tenant_id IS NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='tenant' AND tenant_id IS NOT NULL AND project_id IS NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='project' AND tenant_id IS NOT NULL AND project_id IS NOT NULL AND resource_type IS NULL AND resource_id IS NULL) OR (scope_type='resource' AND tenant_id IS NOT NULL AND resource_type IS NOT NULL AND resource_id IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_role_permission_grants_projects_tenant_id_project_id",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_role_permission_grants_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_role_permission_grants_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_role_permission_grants_users_granted_by_user_id",
                        column: x => x.granted_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_role_permission_grants_users_revoked_by_user_id",
                        column: x => x.revoked_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "project_memberships",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_memberships", x => x.id);
                    table.UniqueConstraint("AK_project_memberships_tenant_id_project_id_id", x => new { x.tenant_id, x.project_id, x.id });
                    table.CheckConstraint("project_memberships_status_ck", "status IN ('active','invited','suspended','removed')");
                    table.ForeignKey(
                        name: "FK_project_memberships_projects_tenant_id_project_id",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_project_memberships_tenant_memberships_tenant_id_user_id",
                        columns: x => new { x.tenant_id, x.user_id },
                        principalTable: "tenant_memberships",
                        principalColumns: new[] { "tenant_id", "user_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_membership_roles",
                columns: table => new
                {
                    membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_scope = table.Column<string>(type: "text", nullable: false, defaultValue: "tenant"),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    assigned_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenant_membership_roles", x => new { x.membership_id, x.role_id });
                    table.CheckConstraint("tenant_membership_roles_scope_ck", "role_scope='tenant'");
                    table.ForeignKey(
                        name: "FK_tenant_membership_roles_roles_role_id_role_scope",
                        columns: x => new { x.role_id, x.role_scope },
                        principalTable: "roles",
                        principalColumns: new[] { "id", "scope" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tenant_membership_roles_tenant_memberships_tenant_id_member~",
                        columns: x => new { x.tenant_id, x.membership_id },
                        principalTable: "tenant_memberships",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tenant_membership_roles_users_assigned_by_user_id",
                        column: x => x.assigned_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "project_membership_roles",
                columns: table => new
                {
                    membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_scope = table.Column<string>(type: "text", nullable: false, defaultValue: "project"),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    assigned_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_membership_roles", x => new { x.membership_id, x.role_id });
                    table.CheckConstraint("project_membership_roles_scope_ck", "role_scope='project'");
                    table.ForeignKey(
                        name: "FK_project_membership_roles_project_memberships_tenant_id_proj~",
                        columns: x => new { x.tenant_id, x.project_id, x.membership_id },
                        principalTable: "project_memberships",
                        principalColumns: new[] { "tenant_id", "project_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_project_membership_roles_roles_role_id_role_scope",
                        columns: x => new { x.role_id, x.role_scope },
                        principalTable: "roles",
                        principalColumns: new[] { "id", "scope" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_project_membership_roles_users_assigned_by_user_id",
                        column: x => x.assigned_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "description", "name", "scope" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "Global platform administration", "Platform Admin", "platform" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "Company and tenant administration", "Company Admin", "tenant" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "Project administration", "Project Admin", "project" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "Authorized project operations", "Project Member", "project" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), "Read-only project access", "Viewer", "project" }
                });

            migrationBuilder.CreateIndex(
                name: "audit_correlation_idx",
                table: "audit_events",
                columns: new[] { "tenant_id", "correlation_id" },
                filter: "correlation_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "audit_project_time_idx",
                table: "audit_events",
                columns: new[] { "tenant_id", "project_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "audit_tenant_time_idx",
                table: "audit_events",
                columns: new[] { "tenant_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "IX_audit_events_actor_user_id",
                table: "audit_events",
                column: "actor_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_platform_audit_events_actor_user_id",
                table: "platform_audit_events",
                column: "actor_user_id");

            migrationBuilder.CreateIndex(
                name: "platform_audit_target_tenant_time_idx",
                table: "platform_audit_events",
                columns: new[] { "target_tenant_id", "occurred_at" },
                filter: "target_tenant_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "platform_audit_time_idx",
                table: "platform_audit_events",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "IX_platform_role_assignments_assigned_by_user_id",
                table: "platform_role_assignments",
                column: "assigned_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_platform_role_assignments_role_id_role_scope",
                table: "platform_role_assignments",
                columns: new[] { "role_id", "role_scope" });

            migrationBuilder.CreateIndex(
                name: "platform_role_assignments_user_idx",
                table: "platform_role_assignments",
                columns: new[] { "user_id", "role_id" });

            migrationBuilder.CreateIndex(
                name: "IX_project_membership_roles_assigned_by_user_id",
                table: "project_membership_roles",
                column: "assigned_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_membership_roles_role_id_role_scope",
                table: "project_membership_roles",
                columns: new[] { "role_id", "role_scope" });

            migrationBuilder.CreateIndex(
                name: "IX_project_membership_roles_tenant_id_project_id_membership_id",
                table: "project_membership_roles",
                columns: new[] { "tenant_id", "project_id", "membership_id" });

            migrationBuilder.CreateIndex(
                name: "IX_project_memberships_tenant_id_project_id_user_id",
                table: "project_memberships",
                columns: new[] { "tenant_id", "project_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "project_memberships_user_idx",
                table: "project_memberships",
                columns: new[] { "tenant_id", "user_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "IX_projects_created_by_user_id",
                table: "projects",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_projects_tenant_id_name",
                table: "projects",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "projects_tenant_status_idx",
                table: "projects",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_grants_granted_by_user_id",
                table: "role_permission_grants",
                column: "granted_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_grants_revoked_by_user_id",
                table: "role_permission_grants",
                column: "revoked_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_grants_tenant_id_project_id",
                table: "role_permission_grants",
                columns: new[] { "tenant_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "role_permission_grants_scope_idx",
                table: "role_permission_grants",
                columns: new[] { "role_id", "scope_type", "tenant_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "IX_roles_name",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenant_membership_roles_assigned_by_user_id",
                table: "tenant_membership_roles",
                column: "assigned_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tenant_membership_roles_role_id_role_scope",
                table: "tenant_membership_roles",
                columns: new[] { "role_id", "role_scope" });

            migrationBuilder.CreateIndex(
                name: "IX_tenant_membership_roles_tenant_id_membership_id",
                table: "tenant_membership_roles",
                columns: new[] { "tenant_id", "membership_id" });

            migrationBuilder.CreateIndex(
                name: "IX_tenant_memberships_tenant_id_user_id",
                table: "tenant_memberships",
                columns: new[] { "tenant_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "tenant_memberships_user_idx",
                table: "tenant_memberships",
                columns: new[] { "user_id", "tenant_id" });

            migrationBuilder.CreateIndex(
                name: "users_identity_uq",
                table: "users",
                columns: new[] { "identity_issuer", "identity_subject" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_events");

            migrationBuilder.DropTable(
                name: "platform_audit_events");

            migrationBuilder.DropTable(
                name: "platform_role_assignments");

            migrationBuilder.DropTable(
                name: "project_membership_roles");

            migrationBuilder.DropTable(
                name: "role_permission_grants");

            migrationBuilder.DropTable(
                name: "tenant_membership_roles");

            migrationBuilder.DropTable(
                name: "project_memberships");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "tenant_memberships");

            migrationBuilder.DropTable(
                name: "tenants");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
