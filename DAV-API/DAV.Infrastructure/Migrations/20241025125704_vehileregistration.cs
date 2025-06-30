using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class vehileregistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeredaId",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "License",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTransfered",
                table: "License",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedDate",
                table: "License",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedDay",
                table: "License",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedMonth",
                table: "License",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransferedReason",
                table: "License",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedYear",
                table: "License",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "WeredaId",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "License");

            migrationBuilder.DropColumn(
                name: "IsTransfered",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedDate",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedReason",
                table: "License");

            migrationBuilder.DropColumn(
                name: "TransferedYear",
                table: "License");
        }
    }
}
