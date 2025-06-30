using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldInspection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "VehicleInspection",
                newName: "IsChecked");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "VehicleInspection",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "VehicleInspection");

            migrationBuilder.RenameColumn(
                name: "IsChecked",
                table: "VehicleInspection",
                newName: "IsActive");
        }
    }
}
