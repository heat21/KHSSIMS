using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsvehicletype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItHAsProblem",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "IsPassed",
                table: "VehicleInspection");

            migrationBuilder.AddColumn<string>(
                name: "BodyType",
                table: "VehicleType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitPOfMeasurement",
                table: "VehicleType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EngineNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyType",
                table: "VehicleType");

            migrationBuilder.DropColumn(
                name: "UnitPOfMeasurement",
                table: "VehicleType");

            migrationBuilder.AlterColumn<string>(
                name: "EngineNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsItHAsProblem",
                table: "VehicleInspection",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPassed",
                table: "VehicleInspection",
                type: "bit",
                nullable: true);
        }
    }
}
