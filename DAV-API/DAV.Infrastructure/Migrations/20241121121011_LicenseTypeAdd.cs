using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LicenseTypeAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsItForCustomAuthority",
                table: "VehiclePriceEstimations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LicenseTypeId",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LicenseTypeId",
                table: "ApplicantExamSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItForCustomAuthority",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LicenseTypeId",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "LicenseTypeId",
                table: "ApplicantExamSchedules");
        }
    }
}
