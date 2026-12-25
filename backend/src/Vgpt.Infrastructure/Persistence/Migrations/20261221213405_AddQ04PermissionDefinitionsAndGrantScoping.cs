using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vgpt.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQ04PermissionDefinitionsAndGrantScoping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM role_permission_grants) THEN
                        RAISE EXCEPTION 'Q-04 migration stopped: existing permission grants require a reviewed, verified-only backfill.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_role_permission_grants_roles_role_id",
                table: "role_permission_grants");

            migrationBuilder.AddColumn<int>(
                name: "definition_version",
                table: "role_permission_grants",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "effect",
                table: "role_permission_grants",
                type: "text",
                nullable: false,
                defaultValue: "allow");

            migrationBuilder.AddColumn<string>(
                name: "role_scope",
                table: "role_permission_grants",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "permission_definitions",
                columns: table => new
                {
                    permission_key = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    resource_type = table.Column<string>(type: "text", nullable: false),
                    action = table.Column<string>(type: "text", nullable: false),
                    compatible_scopes = table.Column<string[]>(type: "text[]", nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    requires_human_approval = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permission_definitions", x => new { x.permission_key, x.version });
                    table.CheckConstraint("permission_definitions_key_ck", "permission_key <> ''");
                    table.CheckConstraint("permission_definitions_scopes_ck", "cardinality(compatible_scopes) > 0");
                    table.CheckConstraint("permission_definitions_version_ck", "version > 0");
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[] { "access.bootstrap.company_admin", 1, "company_admin", new[] { "tenant" }, "Run a separately verified tenant-specific first administrator process.", true, "access.bootstrap" });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[] { "company.audit.read", 1, "read", new[] { "tenant" }, "Read the exact tenant audit stream.", true, "company.audit" });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[] { "company.members.manage", 1, "manage", new[] { "tenant" }, "Manage memberships in the exact company.", true, "company.members" });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[,]
                {
                    { "company.members.read", 1, "read", new[] { "tenant" }, "Read memberships in the exact company.", true, "company.members" },
                    { "company.profile.read", 1, "read", new[] { "tenant" }, "Read the exact company profile.", true, "company.profile" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[,]
                {
                    { "company.profile.update", 1, "update", new[] { "tenant" }, "Update the exact company profile.", true, "company.profile" },
                    { "company.projects.create", 1, "create", new[] { "tenant" }, "Create a project in the exact company.", true, "company.projects" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[,]
                {
                    { "platform.audit.read", 1, "read", new[] { "platform" }, "Read the platform audit stream.", true, "platform.audit" },
                    { "platform.settings.read", 1, "read", new[] { "platform" }, "Read platform settings.", true, "platform.settings" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[,]
                {
                    { "platform.settings.update", 1, "update", new[] { "platform" }, "Update platform settings.", true, "platform.settings" },
                    { "platform.tenants.create", 1, "create", new[] { "platform" }, "Create a tenant security boundary.", true, "platform.tenants" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[,]
                {
                    { "platform.tenants.read", 1, "read", new[] { "platform" }, "Read limited tenant directory metadata.", true, "platform.tenants" },
                    { "project.audit.read", 1, "read", new[] { "project" }, "Read the exact project audit stream.", true, "project.audit" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[] { "project.members.manage", 1, "manage", new[] { "project" }, "Manage memberships in the exact project.", true, "project.members" });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[,]
                {
                    { "project.members.read", 1, "read", new[] { "project" }, "Read memberships in the exact project.", true, "project.members" },
                    { "project.metadata.read", 1, "read", new[] { "project" }, "Read metadata for the exact project.", true, "project.metadata" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[,]
                {
                    { "project.metadata.update", 1, "update", new[] { "project" }, "Update metadata for the exact project.", true, "project.metadata" },
                    { "project.resources.create", 1, "create", new[] { "project" }, "Create an authorized project resource.", true, "project.resources" },
                    { "project.resources.delete", 1, "delete", new[] { "resource" }, "Delete an owned project resource.", true, "project.resources" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[] { "project.resources.read", 1, "read", new[] { "project", "resource" }, "Read project resources after ownership validation.", true, "project.resources" });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[,]
                {
                    { "project.resources.update", 1, "update", new[] { "project", "resource" }, "Update an owned project resource.", true, "project.resources" },
                    { "project.runs.cancel", 1, "cancel", new[] { "resource" }, "Cancel an exact project run.", true, "project.runs" },
                    { "project.runs.execute", 1, "execute", new[] { "project" }, "Execute a project run.", true, "project.runs" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "is_enabled", "resource_type" },
                values: new object[,]
                {
                    { "project.runs.read", 1, "read", new[] { "project", "resource" }, "Read authorized project run metadata.", true, "project.runs" },
                    { "rbac.catalog.read", 1, "read", new[] { "platform", "tenant", "project" }, "Read permission definitions available at the requested scope.", true, "rbac.catalog" }
                });

            migrationBuilder.InsertData(
                table: "permission_definitions",
                columns: new[] { "permission_key", "version", "action", "compatible_scopes", "description", "requires_human_approval", "resource_type" },
                values: new object[,]
                {
                    { "rbac.permission.grant", 1, "grant", new[] { "platform", "tenant", "project", "resource" }, "Grant or revoke a permission at one exact scope.", true, "rbac.permission" },
                    { "rbac.role.assign", 1, "assign", new[] { "platform", "tenant", "project" }, "Assign or revoke a role at one exact scope.", true, "rbac.role" },
                    { "rbac.role.lifecycle", 1, "lifecycle", new[] { "tenant", "project" }, "Manage custom role lifecycle; disabled while custom roles are deferred.", true, "rbac.role" }
                });

            migrationBuilder.Sql("""
                UPDATE permission_definitions
                SET is_enabled = false
                WHERE requires_human_approval = true
                   OR permission_key IN ('rbac.role.lifecycle', 'access.bootstrap.company_admin');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "role_scope",
                table: "role_permission_grants",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_grants_permission_key_definition_version",
                table: "role_permission_grants",
                columns: new[] { "permission_key", "definition_version" });

            migrationBuilder.CreateIndex(
                name: "role_permission_grants_active_uq",
                table: "role_permission_grants",
                columns: new[] { "role_id", "role_scope", "permission_key", "definition_version", "scope_type", "tenant_id", "project_id", "resource_type", "resource_id" },
                unique: true,
                filter: "revoked_at IS NULL")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.AddCheckConstraint(
                name: "role_permission_grants_effect_ck",
                table: "role_permission_grants",
                sql: "effect IN ('allow','deny')");

            migrationBuilder.CreateIndex(
                name: "permission_definitions_enabled_idx",
                table: "permission_definitions",
                columns: new[] { "is_enabled", "permission_key" });

            migrationBuilder.AddForeignKey(
                name: "FK_role_permission_grants_permission_definitions_permission_ke~",
                table: "role_permission_grants",
                columns: new[] { "permission_key", "definition_version" },
                principalTable: "permission_definitions",
                principalColumns: new[] { "permission_key", "version" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_role_permission_grants_roles_role_id_role_scope",
                table: "role_permission_grants",
                columns: new[] { "role_id", "role_scope" },
                principalTable: "roles",
                principalColumns: new[] { "id", "scope" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_role_permission_grants_permission_definitions_permission_ke~",
                table: "role_permission_grants");

            migrationBuilder.DropForeignKey(
                name: "FK_role_permission_grants_roles_role_id_role_scope",
                table: "role_permission_grants");

            migrationBuilder.DropTable(
                name: "permission_definitions");

            migrationBuilder.DropIndex(
                name: "IX_role_permission_grants_permission_key_definition_version",
                table: "role_permission_grants");

            migrationBuilder.DropIndex(
                name: "role_permission_grants_active_uq",
                table: "role_permission_grants");

            migrationBuilder.DropCheckConstraint(
                name: "role_permission_grants_effect_ck",
                table: "role_permission_grants");

            migrationBuilder.DropColumn(
                name: "definition_version",
                table: "role_permission_grants");

            migrationBuilder.DropColumn(
                name: "effect",
                table: "role_permission_grants");

            migrationBuilder.DropColumn(
                name: "role_scope",
                table: "role_permission_grants");

            migrationBuilder.AddForeignKey(
                name: "FK_role_permission_grants_roles_role_id",
                table: "role_permission_grants",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
