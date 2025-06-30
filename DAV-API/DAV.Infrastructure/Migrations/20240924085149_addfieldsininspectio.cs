using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsininspectio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KebeleName",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropColumn(
                name: "CustomDutyWorkerNumber",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "GarageInstitutionName",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "InspectionMachineNumber",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "TechnicianName",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "TownRegionWorkerNumber",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "VerifiedLoadSize",
                table: "AnnualInspection");

            migrationBuilder.AddColumn<string>(
                name: "VerifiedService",
                table: "VehicleType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerifiedServiceId",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectionInstitutionRegistrationId",
                table: "AnnualInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InspectorTechnicianRegistrationId",
                table: "AnnualInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerifiedService",
                table: "VehicleType");

            migrationBuilder.DropColumn(
                name: "VerifiedServiceId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "InspectionInstitutionRegistrationId",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "InspectorTechnicianRegistrationId",
                table: "AnnualInspection");

            migrationBuilder.AddColumn<string>(
                name: "KebeleName",
                table: "InspectorTechnicianRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomDutyWorkerNumber",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GarageInstitutionName",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InspectionMachineNumber",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicianName",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TownRegionWorkerNumber",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedLoadSize",
                table: "AnnualInspection",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
