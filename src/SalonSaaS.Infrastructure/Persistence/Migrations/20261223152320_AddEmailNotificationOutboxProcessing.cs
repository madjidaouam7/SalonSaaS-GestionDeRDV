using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonSaaS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailNotificationOutboxProcessing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessingAt",
                table: "EmailNotifications",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailNotifications_SalonId_AppointmentId_Type_RecipientEmail",
                table: "EmailNotifications",
                columns: new[] { "SalonId", "AppointmentId", "Type", "RecipientEmail" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmailNotifications_SalonId_AppointmentId_Type_RecipientEmail",
                table: "EmailNotifications");

            migrationBuilder.DropColumn(
                name: "ProcessingAt",
                table: "EmailNotifications");
        }
    }
}
