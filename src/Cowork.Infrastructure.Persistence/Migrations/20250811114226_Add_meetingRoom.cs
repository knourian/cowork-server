using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoWork.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Add_meetingRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "CoWork");

            migrationBuilder.CreateTable(
                name: "MeetingRooms",
                schema: "CoWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DailyStartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DailyEndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    MaxBookingDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    BasePricePerHour = table.Column<decimal>(type: "decimal(12,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingRooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomAttrKeys",
                schema: "CoWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomAttrKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserMonthlyAllowances",
                schema: "CoWork",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    UsedMinutes = table.Column<int>(type: "int", nullable: false),
                    RemainingMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMonthlyAllowances", x => new { x.UserId, x.Year, x.Month });
                    table.ForeignKey(
                        name: "FK_UserMonthlyAllowances_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomBookings",
                schema: "CoWork",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PersianDate = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GeorgianDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BasePricePerHourAtBooking = table.Column<decimal>(type: "decimal(12,0)", nullable: false),
                    ReservedAllowanceMinutes = table.Column<int>(type: "int", nullable: false),
                    BillableMinutes = table.Column<int>(type: "int", nullable: false),
                    TotalAmountRial = table.Column<decimal>(type: "decimal(12,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomBookings_MeetingRooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "CoWork",
                        principalTable: "MeetingRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomBookings_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoomImages",
                schema: "CoWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomImages_MeetingRooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "CoWork",
                        principalTable: "MeetingRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomAttrValues",
                schema: "CoWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    AttrKeyId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomAttrValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomAttrValues_MeetingRooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "CoWork",
                        principalTable: "MeetingRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomAttrValues_RoomAttrKeys_AttrKeyId",
                        column: x => x.AttrKeyId,
                        principalSchema: "CoWork",
                        principalTable: "RoomAttrKeys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomAttrValues_AttrKeyId",
                schema: "CoWork",
                table: "RoomAttrValues",
                column: "AttrKeyId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomAttrValues_RoomId",
                schema: "CoWork",
                table: "RoomAttrValues",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomBookings_RoomId",
                schema: "CoWork",
                table: "RoomBookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomBookings_UserId",
                schema: "CoWork",
                table: "RoomBookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomImages_RoomId",
                schema: "CoWork",
                table: "RoomImages",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoomAttrValues",
                schema: "CoWork");

            migrationBuilder.DropTable(
                name: "RoomBookings",
                schema: "CoWork");

            migrationBuilder.DropTable(
                name: "RoomImages",
                schema: "CoWork");

            migrationBuilder.DropTable(
                name: "UserMonthlyAllowances",
                schema: "CoWork");

            migrationBuilder.DropTable(
                name: "RoomAttrKeys",
                schema: "CoWork");

            migrationBuilder.DropTable(
                name: "MeetingRooms",
                schema: "CoWork");
        }
    }
}
