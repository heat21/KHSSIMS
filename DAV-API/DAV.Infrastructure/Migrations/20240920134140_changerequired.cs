using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changerequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AreaofWork_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropForeignKey(
                name: "FK_ManPower_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "ManPower");

            migrationBuilder.DropForeignKey(
                name: "FK_Material_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "Material");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipCertificate_VehicleRegistration_VehicleRegistrationId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipCertificate_VehicleRegistrationId",
                table: "VehicleOwnershipCertificate");

            migrationBuilder.DropIndex(
                name: "IX_Material_GarageInspectionInstitutionRegistrationId",
                table: "Material");

            migrationBuilder.DropIndex(
                name: "IX_ManPower_GarageInspectionInstitutionRegistrationId",
                table: "ManPower");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropIndex(
                name: "IX_AreaofWork_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork");

            migrationBuilder.DropColumn(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "Material");

            migrationBuilder.DropColumn(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "ManPower");

            migrationBuilder.DropColumn(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleRegistrationId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PointFrom100",
                table: "InspectionInstitution",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MaterialId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ManPowerId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "GarageTypeId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AreaofWorkId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_AreaofWorkId",
                table: "InspectionInstitution",
                column: "AreaofWorkId",
                unique: true,
                filter: "[AreaofWorkId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                unique: true,
                filter: "[GarageTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_ManPowerId",
                table: "InspectionInstitution",
                column: "ManPowerId",
                unique: true,
                filter: "[ManPowerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_MaterialId",
                table: "InspectionInstitution",
                column: "MaterialId",
                unique: true,
                filter: "[MaterialId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_AreaofWork_AreaofWorkId",
                table: "InspectionInstitution",
                column: "AreaofWorkId",
                principalTable: "AreaofWork",
                principalColumn: "AreaofWorkId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                principalTable: "GarageType",
                principalColumn: "GarageTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_ManPower_ManPowerId",
                table: "InspectionInstitution",
                column: "ManPowerId",
                principalTable: "ManPower",
                principalColumn: "ManPowerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_Material_MaterialId",
                table: "InspectionInstitution",
                column: "MaterialId",
                principalTable: "Material",
                principalColumn: "MaterialId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_AreaofWork_AreaofWorkId",
                table: "InspectionInstitution");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_ManPower_ManPowerId",
                table: "InspectionInstitution");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_Material_MaterialId",
                table: "InspectionInstitution");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_AreaofWorkId",
                table: "InspectionInstitution");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_ManPowerId",
                table: "InspectionInstitution");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_MaterialId",
                table: "InspectionInstitution");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleRegistrationId",
                table: "VehicleOwnershipCertificate",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "Material",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "ManPower",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PointFrom100",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaterialId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ManPowerId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GarageTypeId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaofWorkId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_VehicleRegistrationId",
                table: "VehicleOwnershipCertificate",
                column: "VehicleRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_Material_GarageInspectionInstitutionRegistrationId",
                table: "Material",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_ManPower_GarageInspectionInstitutionRegistrationId",
                table: "ManPower",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AreaofWork_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AreaofWork_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                column: "GarageInspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                principalTable: "GarageType",
                principalColumn: "GarageTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ManPower_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "ManPower",
                column: "GarageInspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Material_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "Material",
                column: "GarageInspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipCertificate_VehicleRegistration_VehicleRegistrationId",
                table: "VehicleOwnershipCertificate",
                column: "VehicleRegistrationId",
                principalTable: "VehicleRegistration",
                principalColumn: "VehicleRegistrationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
