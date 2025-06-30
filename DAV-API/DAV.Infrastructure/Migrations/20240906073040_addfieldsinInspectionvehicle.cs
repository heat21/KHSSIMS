using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsinInspectionvehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "InspectionNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "BodyManufacturerId",
                table: "VehicleInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BodyTypeId",
                table: "VehicleInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ChassisManufacturerId",
                table: "VehicleInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlateSizeId",
                table: "VehicleInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyManufacturerId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "BodyTypeId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "ChassisManufacturerId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "PlateSizeId",
                table: "VehicleInspection");

            migrationBuilder.AlterColumn<string>(
                name: "InspectionNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
