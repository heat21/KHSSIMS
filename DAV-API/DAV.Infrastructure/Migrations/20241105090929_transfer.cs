using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class transfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TransferedReason",
                table: "License",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTransfered",
                table: "License",
                type: "bit",
                maxLength: 50,
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "License",
                type: "bit",
                maxLength: 50,
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGivenDate",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastGivenDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastGivenMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastGivenYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastRenewalDate",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastRenewalDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastRenewalMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastRenewalYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldLicenseNumber",
                table: "License",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PaymentAmount",
                table: "License",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentDate",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PracticalExamDate",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PracticalExamYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PracticalResult",
                table: "License",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationType",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TheoreticalResult",
                table: "License",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoreticalExamDate",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThoreticalExamDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThoreticalExamMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThoreticalExamYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingCenter",
                table: "License",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferedsDay",
                table: "License",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferedsMonth",
                table: "License",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferedsYear",
                table: "License",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastGivenDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastGivenDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastGivenMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastGivenYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastRenewalDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastRenewalDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastRenewalMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "LastRenewalYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "OldLicenseNumber",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PaymentAmount",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PaymentDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PaymentDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PaymentMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PaymentYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PracticalExamDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PracticalExamDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PracticalExamMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PracticalExamYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "PracticalResult",
                table: "License");

            migrationBuilder.DropColumn(
                name: "RegistrationType",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TheoreticalResult",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ThoreticalExamDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ThoreticalExamDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ThoreticalExamMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ThoreticalExamYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TrainingCenter",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedsDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedsMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedsYear",
                table: "License");

            migrationBuilder.AlterColumn<string>(
                name: "TransferedReason",
                table: "License",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTransfered",
                table: "License",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "License",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldMaxLength: 50);
        }
    }
}
