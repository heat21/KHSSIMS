using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addinviceanddeclarationEC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeclarationDay",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeclarationMonth",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeclarationYear",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceDay",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceMonth",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceYear",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeclarationDay",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "DeclarationMonth",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "DeclarationYear",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "InvoiceDay",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "InvoiceMonth",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "InvoiceYear",
                table: "VehicleRegistration");
        }
    }
}
