using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LicenseInjunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_licenseInjunctions_ThridPartyRegistrations_ThirdPartyRegistrationId",
                table: "licenseInjunctions");

            migrationBuilder.DropForeignKey(
                name: "FK_licenseInjunctions_VehicleInjunctionReasons_VehicleInjunctionReasonId",
                table: "licenseInjunctions");

            migrationBuilder.DropIndex(
                name: "IX_licenseInjunctions_ThirdPartyRegistrationId",
                table: "licenseInjunctions");

            migrationBuilder.DropIndex(
                name: "IX_licenseInjunctions_VehicleInjunctionReasonId",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "IsInjunctionLiftedApprovedBy",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "licenseInjunctions");

            migrationBuilder.RenameColumn(
                name: "VehicleOwnershipCertificateId",
                table: "licenseInjunctions",
                newName: "LiftingTypes");

            migrationBuilder.RenameColumn(
                name: "LicenseType",
                table: "licenseInjunctions",
                newName: "LicenseTypeId");

            migrationBuilder.RenameColumn(
                name: "InjunctionLetterReceptioneDay",
                table: "licenseInjunctions",
                newName: "practicalExamScore");

            migrationBuilder.AlterColumn<int>(
                name: "ThirdPartyCategoryId",
                table: "licenseInjunctions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "IsInjunctionApproved",
                table: "licenseInjunctions",
                type: "bit",
                maxLength: 50,
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLetterReceptionDay",
                table: "licenseInjunctions",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedReceivedDay",
                table: "licenseInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedReceivedMonth",
                table: "licenseInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedReceivedYear",
                table: "licenseInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInjunctionLiftedApproved",
                table: "licenseInjunctions",
                type: "bit",
                maxLength: 50,
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamDay",
                table: "licenseInjunctions",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamMonth",
                table: "licenseInjunctions",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamYear",
                table: "licenseInjunctions",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "practicalExamDate",
                table: "licenseInjunctions",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInjuncted",
                table: "License",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InjunctionLetterReceptionDay",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedReceivedDay",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedReceivedMonth",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedReceivedYear",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "IsInjunctionLiftedApproved",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "PracticalExamDay",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "PracticalExamMonth",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "PracticalExamYear",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "practicalExamDate",
                table: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "IsInjuncted",
                table: "License");

            migrationBuilder.RenameColumn(
                name: "practicalExamScore",
                table: "licenseInjunctions",
                newName: "InjunctionLetterReceptioneDay");

            migrationBuilder.RenameColumn(
                name: "LiftingTypes",
                table: "licenseInjunctions",
                newName: "VehicleOwnershipCertificateId");

            migrationBuilder.RenameColumn(
                name: "LicenseTypeId",
                table: "licenseInjunctions",
                newName: "LicenseType");

            migrationBuilder.AlterColumn<int>(
                name: "ThirdPartyCategoryId",
                table: "licenseInjunctions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsInjunctionApproved",
                table: "licenseInjunctions",
                type: "bit",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<bool>(
                name: "IsInjunctionLiftedApprovedBy",
                table: "licenseInjunctions",
                type: "bit",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "licenseInjunctions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_licenseInjunctions_ThirdPartyRegistrationId",
                table: "licenseInjunctions",
                column: "ThirdPartyRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_licenseInjunctions_VehicleInjunctionReasonId",
                table: "licenseInjunctions",
                column: "VehicleInjunctionReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_licenseInjunctions_ThridPartyRegistrations_ThirdPartyRegistrationId",
                table: "licenseInjunctions",
                column: "ThirdPartyRegistrationId",
                principalTable: "ThridPartyRegistrations",
                principalColumn: "ThirdPartyRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_licenseInjunctions_VehicleInjunctionReasons_VehicleInjunctionReasonId",
                table: "licenseInjunctions",
                column: "VehicleInjunctionReasonId",
                principalTable: "VehicleInjunctionReasons",
                principalColumn: "VehicleInjunctionReasonId");
        }
    }
}
