using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HM_webapi_7.Migrations
{
    public partial class AddUserProfileAndRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "Users",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "User");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BirthDate", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { new Guid("5b8f3c1e-7a42-4d6b-9e10-2c4a8f6d1b37"), null, null, "qy7SXTWZm86/tn8uQ3lYRg==:DuPsZp9D43HB4kkfYUIJZXGcGEOt19pc1ktc7mE3MsA=", "Admin", "admin" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("5b8f3c1e-7a42-4d6b-9e10-2c4a8f6d1b37"));

            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");
        }
    }
}
