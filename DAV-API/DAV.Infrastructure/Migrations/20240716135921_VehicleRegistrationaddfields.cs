using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class VehicleRegistrationaddfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AxelLength",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AxleFrontQuantity",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AxleRearQuantity",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CylinderQuantity",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DrivingType",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EngineCapacity",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuelType",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Height",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HorsePower",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Length",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "LoadAmount",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "LoadSize",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManfacturerFactory",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MarshType",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Totalweight",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TyerFrontQuantity",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TyerFrontType",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TyerRearQuantity",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TyerRearType",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Unitweight",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Width",
                table: "VehicleInspection",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleRegistrationId",
                table: "PaymentOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AxelLength",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "AxleFrontQuantity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "AxleRearQuantity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "CylinderQuantity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "DrivingType",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "EngineCapacity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "FuelType",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "HorsePower",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Length",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "LoadAmount",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "LoadSize",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "ManfacturerFactory",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "MarshType",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Totalweight",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "TyerFrontQuantity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "TyerFrontType",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "TyerRearQuantity",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "TyerRearType",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Unitweight",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "VehicleRegistrationId",
                table: "PaymentOrder");
        }
    }
}
