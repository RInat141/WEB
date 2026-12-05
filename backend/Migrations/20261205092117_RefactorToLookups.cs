using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RefactorToLookups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropIndex(
                name: "tickets_status_idx",
                table: "tickets");

            migrationBuilder.DropCheckConstraint(
                name: "tickets_status_check",
                table: "tickets");

            migrationBuilder.DropCheckConstraint(
                name: "sites_kind_check",
                table: "sites");

            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "kind",
                table: "sites");

            migrationBuilder.AddColumn<short>(
                name: "role_id",
                table: "users",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "status_id",
                table: "tickets",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "kind_id",
                table: "sites",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateTable(
                name: "site_kinds",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("site_kinds_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ticket_statuses",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ticket_statuses_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_roles_pkey", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_role_id",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "tickets_status_id_idx",
                table: "tickets",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_sites_kind_id",
                table: "sites",
                column: "kind_id");

            migrationBuilder.AddForeignKey(
                name: "FK_sites_site_kinds_kind_id",
                table: "sites",
                column: "kind_id",
                principalTable: "site_kinds",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_ticket_statuses_status_id",
                table: "tickets",
                column: "status_id",
                principalTable: "ticket_statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_users_user_roles_role_id",
                table: "users",
                column: "role_id",
                principalTable: "user_roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_sites_site_kinds_kind_id",
                table: "sites");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_ticket_statuses_status_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_users_user_roles_role_id",
                table: "users");

            migrationBuilder.DropTable(
                name: "site_kinds");

            migrationBuilder.DropTable(
                name: "ticket_statuses");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropIndex(
                name: "IX_users_role_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "tickets_status_id_idx",
                table: "tickets");

            migrationBuilder.DropIndex(
                name: "IX_sites_kind_id",
                table: "sites");

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "kind_id",
                table: "sites");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "New");

            migrationBuilder.AddColumn<string>(
                name: "kind",
                table: "sites",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Dispatcher', 'Engineer')");

            migrationBuilder.CreateIndex(
                name: "tickets_status_idx",
                table: "tickets",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "tickets_status_check",
                table: "tickets",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");

            migrationBuilder.AddCheckConstraint(
                name: "sites_kind_check",
                table: "sites",
                sql: "kind IN ('Server', 'PC', 'Laptop', 'Network')");
        }
    }
}
