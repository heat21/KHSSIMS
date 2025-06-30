using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldsinVehicleRegistrationandothers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "InspectionInstitution",
                newName: "IsApproved");

            migrationBuilder.AddColumn<decimal>(
                name: "IntialPrice",
                table: "VehicleRegistration",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsItTrailer",
                table: "VehicleRegistration",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SupplierPlace",
                table: "License",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "License",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ExpirationDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExpirationMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExpirationYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AreaofWorkId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GarageTypeId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ManPowerId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaterialId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PointFrom100",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AreaofWork",
                columns: table => new
                {
                    AreaofWorkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GarageTypeId = table.Column<int>(type: "int", nullable: false),
                    RolNumber = table.Column<int>(type: "int", nullable: false),
                    GarageAreaGeneralRoomStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PointFrom100 = table.Column<int>(type: "int", nullable: false),
                    GarageInspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreaofWork", x => x.AreaofWorkId);
                    table.ForeignKey(
                        name: "FK_AreaofWork_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                        column: x => x.GarageInspectionInstitutionRegistrationId,
                        principalTable: "InspectionInstitution",
                        principalColumn: "InspectionInstitutionRegistrationId");
                });

            migrationBuilder.CreateTable(
                name: "GarageType",
                columns: table => new
                {
                    GarageTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolNumber = table.Column<int>(type: "int", nullable: false),
                    TypeofGarage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarageType", x => x.GarageTypeId);
                });

            migrationBuilder.CreateTable(
                name: "ManPower",
                columns: table => new
                {
                    ManPowerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GarageTypeId = table.Column<int>(type: "int", nullable: false),
                    RolNumber = table.Column<int>(type: "int", nullable: false),
                    WorkPositionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainWorkRole = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    MinimumEducationLevelRequirement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Experience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PointFrom100 = table.Column<int>(type: "int", nullable: false),
                    GarageInspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManPower", x => x.ManPowerId);
                    table.ForeignKey(
                        name: "FK_ManPower_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                        column: x => x.GarageInspectionInstitutionRegistrationId,
                        principalTable: "InspectionInstitution",
                        principalColumn: "InspectionInstitutionRegistrationId");
                });

            migrationBuilder.CreateTable(
                name: "Material",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GarageTypeId = table.Column<int>(type: "int", nullable: false),
                    RolNumber = table.Column<int>(type: "int", nullable: false),
                    ListofMaterial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    PointFrom100 = table.Column<int>(type: "int", nullable: false),
                    GarageInspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Material", x => x.MaterialId);
                    table.ForeignKey(
                        name: "FK_Material_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                        column: x => x.GarageInspectionInstitutionRegistrationId,
                        principalTable: "InspectionInstitution",
                        principalColumn: "InspectionInstitutionRegistrationId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_Applicant_LicenseTypeId",
            //    table: "Applicant",
            //    column: "LicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AreaofWork_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_ManPower_GarageInspectionInstitutionRegistrationId",
                table: "ManPower",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_Material_GarageInspectionInstitutionRegistrationId",
                table: "Material",
                column: "GarageInspectionInstitutionRegistrationId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Applicant_LicenseTypes_LicenseTypeId",
            //    table: "Applicant",
            //    column: "LicenseTypeId",
            //    principalTable: "LicenseTypes",
            //    principalColumn: "LicenseTypeId",
            //    onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution",
                column: "GarageTypeId",
                principalTable: "GarageType",
                principalColumn: "GarageTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applicant_LicenseTypes_LicenseTypeId",
                table: "Applicant");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionInstitution_GarageType_GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropTable(
                name: "AreaofWork");

            migrationBuilder.DropTable(
                name: "GarageType");

            migrationBuilder.DropTable(
                name: "ManPower");

            migrationBuilder.DropTable(
                name: "Material");

            migrationBuilder.DropIndex(
                name: "IX_InspectionInstitution_GarageTypeId",
                table: "InspectionInstitution");

            //migrationBuilder.DropIndex(
            //    name: "IX_Applicant_LicenseTypeId",
            //    table: "Applicant");

            migrationBuilder.DropColumn(
                name: "IntialPrice",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "IsItTrailer",
                table: "VehicleRegistration");

            migrationBuilder.DropColumn(
                name: "ExpirationDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ExpirationMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ExpirationYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "AreaofWorkId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "ManPowerId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "MaterialId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "PointFrom100",
                table: "InspectionInstitution");

            migrationBuilder.RenameColumn(
                name: "IsApproved",
                table: "InspectionInstitution",
                newName: "IsActive");

            migrationBuilder.AlterColumn<string>(
                name: "SupplierPlace",
                table: "License",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "License",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
