using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExamPlace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExamPlace",
                table: "PracticalExams");

            migrationBuilder.DropColumn(
                name: "ExamPlace",
                table: "ExamSchedules");

            migrationBuilder.DropColumn(
                name: "ExamPlace",
                table: "Exam");

            migrationBuilder.AddColumn<int>(
                name: "ExamPlaceId",
                table: "PracticalExams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 10, 16, 34, 30, 433, DateTimeKind.Local).AddTicks(7458),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 8, 15, 27, 6, 852, DateTimeKind.Local).AddTicks(5375));

            migrationBuilder.AddColumn<int>(
                name: "ExamPlaceId",
                table: "ExamSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExamPlaceId",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ExamPlaces",
                columns: table => new
                {
                    ExamPlaceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Place = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamPlaces", x => x.ExamPlaceId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamPlaces");

            migrationBuilder.DropColumn(
                name: "ExamPlaceId",
                table: "PracticalExams");

            migrationBuilder.DropColumn(
                name: "ExamPlaceId",
                table: "ExamSchedules");

            migrationBuilder.DropColumn(
                name: "ExamPlaceId",
                table: "Exam");

            migrationBuilder.AddColumn<string>(
                name: "ExamPlace",
                table: "PracticalExams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 8, 15, 27, 6, 852, DateTimeKind.Local).AddTicks(5375),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValue: new DateTime(2024, 8, 10, 16, 34, 30, 433, DateTimeKind.Local).AddTicks(7458));

            migrationBuilder.AddColumn<string>(
                name: "ExamPlace",
                table: "ExamSchedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExamPlace",
                table: "Exam",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
