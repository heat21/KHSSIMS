using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsinInspection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "InspectionNumber",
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

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "VehicleInspection",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItHAsProblem",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "IsPassed",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "VehicleInspection");

            migrationBuilder.AlterColumn<string>(
                name: "InspectionNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
