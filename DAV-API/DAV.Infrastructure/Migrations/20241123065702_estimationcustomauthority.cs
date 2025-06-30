using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class estimationcustomauthority : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomAuthorityLetterDate",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomAuthorityLetterNumber",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomAuthorityLetterDate",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "CustomAuthorityLetterNumber",
                table: "VehiclePriceEstimations");
        }
    }
}
