using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Applicant_licenseType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LicenseTypeId",
                table: "Applicant",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LicenseTypeId",
                table: "Applicant");
        }
    }
}
