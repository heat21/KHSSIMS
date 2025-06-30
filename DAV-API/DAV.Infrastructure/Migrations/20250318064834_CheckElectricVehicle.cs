using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CheckElectricVehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsElectricVehicle",
                table: "VehicleRegistration",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsItReturnByChangePlate",
                table: "VehicleRegistration",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "InspectionDate",
                table: "TrainingCenterFileAttachment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsElectricVehicle",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "IsItReturnByChangePlate",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "InspectionDate",
                table: "TrainingCenterFileAttachment");
        }
    }
}
