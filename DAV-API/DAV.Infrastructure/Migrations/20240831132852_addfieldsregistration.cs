using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsregistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleInspection_PlateNumberIssuances_PlateNumberIssuanceId",
                table: "VehicleInspection");

            migrationBuilder.DropIndex(
                name: "IX_VehicleInspection_PlateNumberIssuanceId",
                table: "VehicleInspection");

            migrationBuilder.DropColumn(
                name: "PlateNumberIssuanceId",
                table: "VehicleInspection");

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

            migrationBuilder.AddColumn<string>(
                name: "TransferFrom",
                table: "VehicleRegistration",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleInspectionId",
                table: "PlateNumberIssuances",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransferFrom",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "VehicleInspectionId",
                table: "PlateNumberIssuances");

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
                name: "PlateNumberIssuanceId",
                table: "VehicleInspection",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_PlateNumberIssuanceId",
                table: "VehicleInspection",
                column: "PlateNumberIssuanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleInspection_PlateNumberIssuances_PlateNumberIssuanceId",
                table: "VehicleInspection",
                column: "PlateNumberIssuanceId",
                principalTable: "PlateNumberIssuances",
                principalColumn: "PlateNumberIssuanceId");
        }
    }
}
