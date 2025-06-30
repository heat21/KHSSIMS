using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changeeuminownertransfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OwnerTypes",
                table: "VehiclePriceEstimations",
                newName: "OwnerTypess");

            migrationBuilder.RenameColumn(
                name: "OwnerType",
                table: "VehicleOwnershipTransfer",
                newName: "OwnerTypes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OwnerTypess",
                table: "VehiclePriceEstimations",
                newName: "OwnerTypes");

            migrationBuilder.RenameColumn(
                name: "OwnerTypes",
                table: "VehicleOwnershipTransfer",
                newName: "OwnerType");
        }
    }
}
