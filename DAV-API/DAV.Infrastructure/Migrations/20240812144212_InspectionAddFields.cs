using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InspectionAddFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDAte",
                table: "VehicleInspection",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckedBy",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckedDate",
                table: "VehicleInspection",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 12, 7, 42, 11, 235, DateTimeKind.Local).AddTicks(2337),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 11, 16, 18, 35, 724, DateTimeKind.Local).AddTicks(8200));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "ApprovedDAte",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "CheckedBy",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "CheckedDate",
                table: "VehicleInspection");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 11, 16, 18, 35, 724, DateTimeKind.Local).AddTicks(8200),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 12, 7, 42, 11, 235, DateTimeKind.Local).AddTicks(2337));
        }
    }
}
