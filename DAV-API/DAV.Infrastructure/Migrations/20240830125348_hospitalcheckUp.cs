using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class hospitalcheckUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HealthCheckUp",
                table: "Applicant",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TriningTimeFrom",
                table: "Applicant",
                type: "datetime2",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TriningTimeUpTo",
                table: "Applicant",
                type: "datetime2",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimeUpToDay",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimeUpToMonth",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimeUpToYear",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimefromDay",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimefromMonth",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriningTimefromYear",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HealthCheckUp",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimeFrom",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimeUpTo",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimeUpToDay",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimeUpToMonth",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimeUpToYear",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimefromDay",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimefromMonth",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "TriningTimefromYear",
                table: "Applicant");
        }
    }
}
