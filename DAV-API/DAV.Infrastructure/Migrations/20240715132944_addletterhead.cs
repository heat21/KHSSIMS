using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addletterhead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InspectorRegistrations_VehicleInspection_VehicleInspectionId",
                table: "InspectorRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorRegistrations_VehicleInspectionId",
                table: "InspectorRegistrations");

            migrationBuilder.DropColumn(
                name: "VehicleInspectionId",
                table: "InspectorRegistrations");

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "VehicleRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InspectorRegistrationId",
                table: "VehicleInspection",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "InspectorName",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "PlateNumberIssuances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "Owners",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "PlateNumberIssuances");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "Owners");

            migrationBuilder.AlterColumn<int>(
                name: "InspectorRegistrationId",
                table: "VehicleInspection",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InspectorName",
                table: "VehicleInspection",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleInspectionId",
                table: "InspectorRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_VehicleInspectionId",
                table: "InspectorRegistrations",
                column: "VehicleInspectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorRegistrations_VehicleInspection_VehicleInspectionId",
                table: "InspectorRegistrations",
                column: "VehicleInspectionId",
                principalTable: "VehicleInspection",
                principalColumn: "VehicleInspectionId");
        }
    }
}
