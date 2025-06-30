using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldinLicence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentOrderId",
                table: "LicenseRenewals",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentOrderId",
                table: "License",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentOrderId",
                table: "LicenseRenewals");

            migrationBuilder.DropColumn(
                name: "PaymentOrderId",
                table: "License");
        }
    }
}
