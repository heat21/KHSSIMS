using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PaymentOrderApplicableDateIntrAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApplicableDateFrom",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApplicableDateTo",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "LicenseRenewals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "LicenseRenewals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "LicenseRenewals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "LicenseRenewals",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicableDateFrom",
                table: "PaymentOrder");

            migrationBuilder.DropColumn(
                name: "ApplicableDateTo",
                table: "PaymentOrder");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "LicenseRenewals");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "LicenseRenewals");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "LicenseRenewals");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "LicenseRenewals");
        }
    }
}
