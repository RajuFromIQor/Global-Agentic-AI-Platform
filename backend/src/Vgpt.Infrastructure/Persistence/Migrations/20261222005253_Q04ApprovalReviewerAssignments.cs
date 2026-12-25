using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vgpt.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Q04ApprovalReviewerAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "approval_reviewer_assignments",
                columns: table => new
                {
                    approval_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_reviewer_assignments", x => new { x.approval_request_id, x.reviewer_user_id });
                    table.ForeignKey(
                        name: "FK_approval_reviewer_assignments_approval_requests_approval_re~",
                        column: x => x.approval_request_id,
                        principalTable: "approval_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_approval_reviewer_assignments_users_reviewer_user_id",
                        column: x => x.reviewer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "approval_reviewer_assignments_inbox_idx",
                table: "approval_reviewer_assignments",
                columns: new[] { "reviewer_user_id", "approval_request_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_reviewer_assignments");
        }
    }
}
