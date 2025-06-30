using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class injucntiondate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DeclarationRemovalNumber",
                table: "VehicleRegistration",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BillOfLadingNumber",
                table: "VehicleRegistration",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionDay",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLetterReceptionMonth",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLetterReceptionYear",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLetterReceptioneDay",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedDay",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedMonth",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionLiftedYear",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionMonth",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InjunctionYear",
                table: "VehicleInjunctions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyCategoryId",
                table: "VehicleInjunctions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsChanginingPlate",
                table: "PlateNumberIssuances",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InspectionDate",
                table: "AnnualInspection",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "AnnualInspectioDay",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnnualInspectioMonth",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnnualInspectioYear",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PerviousInspectioDay",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PerviousInspectioMonth",
                table: "AnnualInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PerviousInspectioYear",
                table: "AnnualInspection",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InjunctionDay",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLetterReceptionMonth",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLetterReceptionYear",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLetterReceptioneDay",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedDay",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedMonth",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionLiftedYear",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionMonth",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "InjunctionYear",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "ThirdPartyCategoryId",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "IsChanginingPlate",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "AnnualInspectioDay",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "AnnualInspectioMonth",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "AnnualInspectioYear",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "PerviousInspectioDay",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "PerviousInspectioMonth",
                table: "AnnualInspection");

            migrationBuilder.DropColumn(
                name: "PerviousInspectioYear",
                table: "AnnualInspection");

            migrationBuilder.AlterColumn<string>(
                name: "DeclarationRemovalNumber",
                table: "VehicleRegistration",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BillOfLadingNumber",
                table: "VehicleRegistration",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InspectionDate",
                table: "AnnualInspection",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
