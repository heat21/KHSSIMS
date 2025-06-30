using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PlateandLibreLostLetter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCertificateLost",
                table: "VehicleOwnershipCertificate",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LetterAcceptedDate",
                table: "VehicleOwnershipCertificate",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LetterNumber",
                table: "VehicleOwnershipCertificate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterReciever",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPlateLost",
                table: "PlateNumberIssuances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LetterAcceptedDate",
                table: "PlateNumberIssuances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LetterNumber",
                table: "PlateNumberIssuances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterReciever",
                table: "PlateNumberIssuances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsElectricVehicle",
                table: "FileAttachments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsItReturnByChangePlate",
                table: "FileAttachments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCertificateLost",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "LetterAcceptedDate",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "LetterNumber",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "LetterReciever",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "IsPlateLost",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "LetterAcceptedDate",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "LetterNumber",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "LetterReciever",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "IsElectricVehicle",
                table: "FileAttachments");

            migrationBuilder.DropColumn(
                name: "IsItReturnByChangePlate",
                table: "FileAttachments");
        }
    }
}
