using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonSaaS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueServiceNamePerCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_SalonId_Name",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_SalonId_ServiceCategoryId",
                table: "Services");

            migrationBuilder.CreateIndex(
                name: "IX_Services_SalonId_ServiceCategoryId_Name",
                table: "Services",
                columns: new[] { "SalonId", "ServiceCategoryId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_SalonId_ServiceCategoryId_Name",
                table: "Services");

            migrationBuilder.CreateIndex(
                name: "IX_Services_SalonId_Name",
                table: "Services",
                columns: new[] { "SalonId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_SalonId_ServiceCategoryId",
                table: "Services",
                columns: new[] { "SalonId", "ServiceCategoryId" });
        }
    }
}
