using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addserviceNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "VehicleOwnershipCertificate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "VehicleInjunctions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "PlateNumberIssuances",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "PlateNumberIssuances");
        }
    }
}
