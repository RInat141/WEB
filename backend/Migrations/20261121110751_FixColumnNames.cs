using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class FixColumnNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tickets_sites_SiteId",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_AssigneeUserId",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_CreatedByUserId",
                table: "tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tickets",
                table: "tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sites",
                table: "sites");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "users",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "users",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "tickets",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "tickets",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "tickets",
                newName: "number");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "tickets",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tickets",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "tickets",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "tickets",
                newName: "site_id");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "tickets",
                newName: "created_by_user_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "tickets",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AssigneeUserId",
                table: "tickets",
                newName: "assignee_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_tickets_SiteId",
                table: "tickets",
                newName: "tickets_site_id_idx");

            migrationBuilder.RenameIndex(
                name: "IX_tickets_CreatedByUserId",
                table: "tickets",
                newName: "IX_tickets_created_by_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_tickets_AssigneeUserId",
                table: "tickets",
                newName: "IX_tickets_assignee_user_id");

            migrationBuilder.RenameColumn(
                name: "Serial",
                table: "sites",
                newName: "serial");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "sites",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Kind",
                table: "sites",
                newName: "kind");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "sites",
                newName: "id");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "tickets",
                type: "character varying(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "New",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "tickets",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "serial",
                table: "sites",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "sites",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "kind",
                table: "sites",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "users_pkey",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "tickets_pkey",
                table: "tickets",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "sites_pkey",
                table: "sites",
                column: "id");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Dispatcher', 'Engineer')");

            migrationBuilder.CreateIndex(
                name: "tickets_number_key",
                table: "tickets",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "tickets_status_idx",
                table: "tickets",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "tickets_status_check",
                table: "tickets",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");

            migrationBuilder.CreateIndex(
                name: "sites_serial_key",
                table: "sites",
                column: "serial",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_sites_site_id",
                table: "tickets",
                column: "site_id",
                principalTable: "sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_assignee_user_id",
                table: "tickets",
                column: "assignee_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_created_by_user_id",
                table: "tickets",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tickets_sites_site_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_assignee_user_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_created_by_user_id",
                table: "tickets");

            migrationBuilder.DropPrimaryKey(
                name: "users_pkey",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "tickets_pkey",
                table: "tickets");

            migrationBuilder.DropIndex(
                name: "tickets_number_key",
                table: "tickets");

            migrationBuilder.DropIndex(
                name: "tickets_status_idx",
                table: "tickets");

            migrationBuilder.DropCheckConstraint(
                name: "tickets_status_check",
                table: "tickets");

            migrationBuilder.DropPrimaryKey(
                name: "sites_pkey",
                table: "sites");

            migrationBuilder.DropIndex(
                name: "sites_serial_key",
                table: "sites");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "users");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "users");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "users",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "users",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "tickets",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "tickets",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "number",
                table: "tickets",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "tickets",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "tickets",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "tickets",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "site_id",
                table: "tickets",
                newName: "SiteId");

            migrationBuilder.RenameColumn(
                name: "created_by_user_id",
                table: "tickets",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "tickets",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "assignee_user_id",
                table: "tickets",
                newName: "AssigneeUserId");

            migrationBuilder.RenameIndex(
                name: "tickets_site_id_idx",
                table: "tickets",
                newName: "IX_tickets_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_tickets_created_by_user_id",
                table: "tickets",
                newName: "IX_tickets_CreatedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_tickets_assignee_user_id",
                table: "tickets",
                newName: "IX_tickets_AssigneeUserId");

            migrationBuilder.RenameColumn(
                name: "serial",
                table: "sites",
                newName: "Serial");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "sites",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "kind",
                table: "sites",
                newName: "Kind");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "sites",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldDefaultValue: "New");

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<string>(
                name: "Serial",
                table: "sites",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "sites",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Kind",
                table: "sites",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tickets",
                table: "tickets",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sites",
                table: "sites",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_sites_SiteId",
                table: "tickets",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_AssigneeUserId",
                table: "tickets",
                column: "AssigneeUserId",
                principalTable: "users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_CreatedByUserId",
                table: "tickets",
                column: "CreatedByUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
