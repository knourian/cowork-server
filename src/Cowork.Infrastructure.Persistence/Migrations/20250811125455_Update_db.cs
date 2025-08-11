using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoWork.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Update_db : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "Id",
                schema: "CoWork",
                table: "UserMonthlyAllowances",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                schema: "CoWork",
                table: "UserMonthlyAllowances");
        }
    }
}
