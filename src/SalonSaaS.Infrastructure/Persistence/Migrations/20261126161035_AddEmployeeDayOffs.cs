using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonSaaS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeDayOffs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeDaysOff",
                columns: table => new
                {
                    SalonId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DayOfWeek = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeDaysOff", x => new { x.SalonId, x.EmployeeId, x.DayOfWeek });
                    table.ForeignKey(
                        name: "FK_EmployeeDaysOff_Employees_SalonId_EmployeeId",
                        columns: x => new { x.SalonId, x.EmployeeId },
                        principalTable: "Employees",
                        principalColumns: new[] { "SalonId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDaysOff_SalonId_EmployeeId",
                table: "EmployeeDaysOff",
                columns: new[] { "SalonId", "EmployeeId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeDaysOff");
        }
    }
}
