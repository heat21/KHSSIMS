using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsannualinspection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleInjunctions_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                table: "VehicleInjunctions");

            migrationBuilder.DropIndex(
                name: "IX_VehicleInjunctions_VehicleOwnershipCertificateId",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "LoadUnit",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "AnnualInspection");

            migrationBuilder.AddColumn<string>(
                name: "TransferTo",
                table: "VehicleRegistration",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedDate",
                table: "VehicleRegistration",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransferedReason",
                table: "VehicleRegistration",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleOwnershipCertificateId",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "TransferFrom",
                table: "FileAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PreviousInspectionDate",
                table: "AnnualInspection",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransferTo",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "TransferedDate",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "TransferedReason",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "TransferFrom",
                table: "FileAttachments");

            migrationBuilder.DropColumn(
                name: "PreviousInspectionDate",
                table: "AnnualInspection");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleOwnershipCertificateId",
                table: "VehicleInjunctions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<float>(
                name: "LoadUnit",
                table: "AnnualInspection",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<int>(
                name: "OrderNumber",
                table: "AnnualInspection",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInjunctions_VehicleOwnershipCertificateId",
                table: "VehicleInjunctions",
                column: "VehicleOwnershipCertificateId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleInjunctions_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                table: "VehicleInjunctions",
                column: "VehicleOwnershipCertificateId",
                principalTable: "VehicleOwnershipCertificate",
                principalColumn: "VehicleOwnershipCertificateId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
