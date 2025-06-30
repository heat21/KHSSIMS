using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdditionalLicense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 11, 16, 18, 35, 724, DateTimeKind.Local).AddTicks(8200),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 11, 1, 5, 20, 617, DateTimeKind.Local).AddTicks(8969));

            migrationBuilder.CreateTable(
                name: "AdditionalLicenses",
                columns: table => new
                {
                    AdditionalLicenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseTypeId = table.Column<int>(type: "int", nullable: false),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalLicenses", x => x.AdditionalLicenseId);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantAdditionalLicenses",
                columns: table => new
                {
                    ApplicantAdditionalLicenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseTypeId = table.Column<int>(type: "int", nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantAdditionalLicenses", x => x.ApplicantAdditionalLicenseId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdditionalLicenses");

            migrationBuilder.DropTable(
                name: "ApplicantAdditionalLicenses");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 11, 1, 5, 20, 617, DateTimeKind.Local).AddTicks(8969),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 11, 16, 18, 35, 724, DateTimeKind.Local).AddTicks(8200));
        }
    }
}
