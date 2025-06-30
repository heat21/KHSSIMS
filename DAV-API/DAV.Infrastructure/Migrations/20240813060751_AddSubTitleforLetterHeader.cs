using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSubTitleforLetterHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 12, 23, 7, 49, 689, DateTimeKind.Local).AddTicks(6211),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 12, 7, 42, 11, 235, DateTimeKind.Local).AddTicks(2337));

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageSubTitle",
                table: "LetterHeader",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubTitle",
                table: "LetterHeader",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocalLanguageSubTitle",
                table: "LetterHeader");

            migrationBuilder.DropColumn(
                name: "SubTitle",
                table: "LetterHeader");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 12, 7, 42, 11, 235, DateTimeKind.Local).AddTicks(2337),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 12, 23, 7, 49, 689, DateTimeKind.Local).AddTicks(6211));
        }
    }
}
