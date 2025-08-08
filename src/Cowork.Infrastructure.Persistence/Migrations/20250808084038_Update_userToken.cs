using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoWork.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Update_userToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmedAt",
                schema: "Identity",
                table: "UserOtpCode",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsConfirmed",
                schema: "Identity",
                table: "UserOtpCode",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfirmedAt",
                schema: "Identity",
                table: "UserOtpCode");

            migrationBuilder.DropColumn(
                name: "IsConfirmed",
                schema: "Identity",
                table: "UserOtpCode");
        }
    }
}
