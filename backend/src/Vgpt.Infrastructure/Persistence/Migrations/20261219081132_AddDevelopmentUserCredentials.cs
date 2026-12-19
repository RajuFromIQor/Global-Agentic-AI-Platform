using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vgpt.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDevelopmentUserCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "development_user_credentials",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    username = table.Column<string>(type: "text", nullable: false),
                    username_normalized = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    email_normalized = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_development_user_credentials", x => x.user_id);
                    table.CheckConstraint("development_user_credentials_hash_ck", "length(password_hash) > 0");
                    table.CheckConstraint("development_user_credentials_normalized_ck", "length(username_normalized) > 0 AND length(email_normalized) > 0");
                    table.CheckConstraint("development_user_credentials_username_ck", "length(trim(username)) > 0");
                    table.ForeignKey(
                        name: "FK_development_user_credentials_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "development_user_credentials_email_uq",
                table: "development_user_credentials",
                column: "email_normalized",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "development_user_credentials_username_uq",
                table: "development_user_credentials",
                column: "username_normalized",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "development_user_credentials");
        }
    }
}



