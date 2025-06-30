using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsownershipcertificate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ManufactureYear",
                table: "VehicleRegistration",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KebeleId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeredaId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BirthPlace",
                table: "Applicant",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_CountryId",
                table: "VehicleOwnershipCertificate",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_KebeleId",
                table: "VehicleOwnershipCertificate",
                column: "KebeleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_RegionId",
                table: "VehicleOwnershipCertificate",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_WeredaId",
                table: "VehicleOwnershipCertificate",
                column: "WeredaId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_ZoneId",
                table: "VehicleOwnershipCertificate",
                column: "ZoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_Country_CountryId",
                table: "VehicleOwnershipCertificate",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_Kebele_KebeleId",
                table: "VehicleOwnershipCertificate",
                column: "KebeleId",
                principalTable: "Kebele",
                principalColumn: "KebeleId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_Region_RegionId",
                table: "VehicleOwnershipCertificate",
                column: "RegionId",
                principalTable: "Region",
                principalColumn: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_Wereda_WeredaId",
                table: "VehicleOwnershipCertificate",
                column: "WeredaId",
                principalTable: "Wereda",
                principalColumn: "WeredaId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_Zone_ZoneId",
                table: "VehicleOwnershipCertificate",
                column: "ZoneId",
                principalTable: "Zone",
                principalColumn: "ZoneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_Country_CountryId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_Kebele_KebeleId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_Region_RegionId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_Wereda_WeredaId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_Zone_ZoneId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_CountryId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_KebeleId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_RegionId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_WeredaId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_ZoneId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "KebeleId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "WeredaId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ManufactureYear",
                table: "VehicleRegistration",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BirthPlace",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
