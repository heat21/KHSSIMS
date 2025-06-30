using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class adddeactivatevehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActivatedDate",
                table: "VehicleRegistration",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeactivatedDate",
                table: "VehicleRegistration",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActivated",
                table: "VehicleRegistration",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeactivated",
                table: "VehicleRegistration",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReseanForDeactivate",
                table: "VehicleRegistration",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivatedDate",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "DeactivatedDate",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "IsActivated",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "IsDeactivated",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "ReseanForDeactivate",
                table: "VehicleRegistration");
        }
    }
}
