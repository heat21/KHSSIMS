using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Addfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChassisNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EngineNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InspectorName",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CountryMadeLocalName",
                table: "CountryMade",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyMadeLocalName",
                table: "CompanyMade",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChassisNumber",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "EngineNumber",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "InspectorName",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "CountryMadeLocalName",
                table: "CountryMade");

            migrationBuilder.DropColumn(
                name: "CompanyMadeLocalName",
                table: "CompanyMade");
        }
    }
}
