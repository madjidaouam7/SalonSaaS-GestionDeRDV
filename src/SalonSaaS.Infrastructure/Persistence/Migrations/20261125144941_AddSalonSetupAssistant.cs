using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonSaaS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSalonSetupAssistant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentSetupStep",
                table: "Salons",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSetupDeferred",
                table: "Salons",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SetupAssistantStatus",
                table: "Salons",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "SetupCompletedAt",
                table: "Salons",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentSetupStep",
                table: "Salons");

            migrationBuilder.DropColumn(
                name: "IsSetupDeferred",
                table: "Salons");

            migrationBuilder.DropColumn(
                name: "SetupAssistantStatus",
                table: "Salons");

            migrationBuilder.DropColumn(
                name: "SetupCompletedAt",
                table: "Salons");
        }
    }
}
