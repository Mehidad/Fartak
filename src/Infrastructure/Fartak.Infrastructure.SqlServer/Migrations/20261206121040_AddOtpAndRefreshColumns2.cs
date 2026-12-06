using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fartak.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpAndRefreshColumns2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OtpCode_Code",
                table: "users",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OtpCode_ExpiredAt",
                table: "users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefreshToken_ExpiredAt",
                table: "users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RefreshToken_IsRevoked",
                table: "users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefreshToken_Token",
                table: "users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "role_id",
                table: "users",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UX_users_phone",
                table: "users",
                column: "phone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_users_phone",
                table: "users");

            migrationBuilder.DropColumn(
                name: "OtpCode_Code",
                table: "users");

            migrationBuilder.DropColumn(
                name: "OtpCode_ExpiredAt",
                table: "users");

            migrationBuilder.DropColumn(
                name: "RefreshToken_ExpiredAt",
                table: "users");

            migrationBuilder.DropColumn(
                name: "RefreshToken_IsRevoked",
                table: "users");

            migrationBuilder.DropColumn(
                name: "RefreshToken_Token",
                table: "users");

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");
        }
    }
}
