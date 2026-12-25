using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vgpt.Infrastructure.Persistence.Migrations
{
    /// <summary>Persists scoped Q-04 approval requests and immutable reviewer decisions.</summary>
    public partial class Q04PersistedApprovalWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "approval_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    requester_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_key = table.Column<string>(type: "text", nullable: false),
                    scope_type = table.Column<string>(type: "text", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    project_id = table.Column<Guid>(type: "uuid", nullable: true),
                    role_id = table.Column<Guid>(type: "uuid", nullable: true),
                    permission_key = table.Column<string>(type: "text", nullable: true),
                    definition_version = table.Column<int>(type: "integer", nullable: true),
                    effect = table.Column<string>(type: "text", nullable: true),
                    grant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending"),
                    request_reason = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    decision_reason = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    correlation_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    executed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_requests", x => x.id);
                    table.CheckConstraint("approval_requests_status_ck", "status IN ('pending','approved','rejected','expired','cancelled')");
                    table.CheckConstraint("approval_requests_scope_ck", "(scope_type='platform' AND tenant_id IS NULL AND project_id IS NULL) OR (scope_type='tenant' AND tenant_id IS NOT NULL AND project_id IS NULL) OR (scope_type='project' AND tenant_id IS NOT NULL AND project_id IS NOT NULL)");
                    table.CheckConstraint("approval_requests_expiry_ck", "expires_at > requested_at");
                    table.ForeignKey("FK_approval_requests_users_requester_user_id", x => x.requester_user_id, "users", "id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_requests_users_target_user_id", x => x.target_user_id, "users", "id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_requests_tenants_tenant_id", x => x.tenant_id, "tenants", "id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_requests_projects_tenant_id_project_id", x => new { x.tenant_id, x.project_id }, "projects", new[] { "tenant_id", "id" }, onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_requests_roles_role_id", x => x.role_id, "roles", "id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_requests_role_permission_grants_grant_id", x => x.grant_id, "role_permission_grants", "id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "approval_reviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    approval_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision = table.Column<string>(type: "text", nullable: false),
                    reason = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    correlation_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_reviews", x => x.id);
                    table.CheckConstraint("approval_reviews_decision_ck", "decision IN ('approved','rejected') AND (decision<>'rejected' OR length(trim(coalesce(reason,'')))>0)");
                    table.ForeignKey("FK_approval_reviews_approval_requests_approval_request_id", x => x.approval_request_id, "approval_requests", "id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_approval_reviews_users_reviewer_user_id", x => x.reviewer_user_id, "users", "id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex("approval_requests_scope_status_idx", "approval_requests", new[] { "status", "scope_type", "tenant_id", "project_id", "expires_at" });
            migrationBuilder.CreateIndex("approval_requests_pending_uq", "approval_requests", new[] { "requester_user_id", "action_key", "scope_type", "tenant_id", "project_id", "role_id", "target_user_id", "permission_key" }, unique: true, filter: "status='pending'")
                .Annotation("Npgsql:NullsDistinct", false);
            migrationBuilder.CreateIndex("IX_approval_requests_requester_user_id", "approval_requests", "requester_user_id");
            migrationBuilder.CreateIndex("IX_approval_requests_target_user_id", "approval_requests", "target_user_id");
            migrationBuilder.CreateIndex("IX_approval_requests_tenant_id", "approval_requests", "tenant_id");
            migrationBuilder.CreateIndex("IX_approval_requests_tenant_id_project_id", "approval_requests", new[] { "tenant_id", "project_id" });
            migrationBuilder.CreateIndex("IX_approval_requests_role_id", "approval_requests", "role_id");
            migrationBuilder.CreateIndex("IX_approval_requests_grant_id", "approval_requests", "grant_id");
            migrationBuilder.CreateIndex("approval_reviews_request_reviewer_uq", "approval_reviews", new[] { "approval_request_id", "reviewer_user_id" }, unique: true);
            migrationBuilder.CreateIndex("IX_approval_reviews_reviewer_user_id", "approval_reviews", "reviewer_user_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "approval_reviews");
            migrationBuilder.DropTable(name: "approval_requests");
        }
    }
}
