using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoWork.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Update_user : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                schema: "Identity",
                table: "Users",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalCardUrl",
                schema: "Identity",
                table: "Users",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                schema: "Identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NationalCardUrl",
                schema: "Identity",
                table: "Users");
        }
    }
}
