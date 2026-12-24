using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonSaaS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeePhotoStorageKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoStorageKey",
                table: "Employees",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoStorageKey",
                table: "Employees");
        }
    }
}
