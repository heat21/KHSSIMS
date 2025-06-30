using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class applicantschedul : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItHAsProblem",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "IsPassed",
                table: "VehicleInspection");

            migrationBuilder.AddColumn<string>(
                name: "BodyType",
                table: "VehicleType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitPOfMeasurement",
                table: "VehicleType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EngineNumber",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "ApplicantExamSchedules",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationDay",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationMonth",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationYear",
                table: "Applicant",
                type: "int",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyType",
                table: "VehicleType");

            //migrationBuilder.DropColumn(
            //    name: "UnitPOfMeasurement",
            //    table: "VehicleType");

            //migrationBuilder.DropColumn(
            //    name: "FullName",
            //    table: "ApplicantExamSchedules");

            //migrationBuilder.DropColumn(
            //    name: "RegistrationDay",
            //    table: "Applicant");

            //migrationBuilder.DropColumn(
            //    name: "RegistrationMonth",
            //    table: "Applicant");

            //migrationBuilder.DropColumn(
            //    name: "RegistrationYear",
            //    table: "Applicant");

            //migrationBuilder.AlterColumn<string>(
            //    name: "EngineNumber",
            //    table: "VehicleInspection",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsItHAsProblem",
            //    table: "VehicleInspection",
            //    type: "bit",
            //    nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsPassed",
            //    table: "VehicleInspection",
            //    type: "bit",
            //    nullable: true);
        }
    }
}
