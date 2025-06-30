using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GarageSystemDesing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "AreaofWorkId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "GarageTypeId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "InspectionInstitutionShortName",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "LocalLanguageInspectionInstitutionShortName",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "ManPowerId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "MaterialId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "PhysicalAddress",
                table: "InspectionInstitution");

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

            migrationBuilder.AddColumn<string>(
                name: "AreaofWork",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GarageType",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "InspectionDate",
                table: "InspectionInstitution",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ManPower",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Material",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "GarageType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GarageFileAttachments",
                columns: table => new
                {
                    GarageFileAttachmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttachmentDocumentTypes = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarageFileAttachments", x => x.GarageFileAttachmentId);
                    table.ForeignKey(
                        name: "FK_GarageFileAttachments_InspectionInstitution_InspectionInstitutionRegistrationId",
                        column: x => x.InspectionInstitutionRegistrationId,
                        principalTable: "InspectionInstitution",
                        principalColumn: "InspectionInstitutionRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Material_GarageInspectionInstitutionRegistrationId",
                table: "Material",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_ManPower_GarageInspectionInstitutionRegistrationId",
                table: "ManPower",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_GarageType_GarageInspectionInstitutionRegistrationId",
                table: "GarageType",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_AreaofWork_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                column: "GarageInspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_GarageFileAttachments_InspectionInstitutionRegistrationId",
                table: "GarageFileAttachments",
                column: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AreaofWork_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork",
                column: "GarageInspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_GarageType_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "GarageType",
                column: "GarageInspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AreaofWork_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork");

            migrationBuilder.DropForeignKey(
                name: "FK_GarageType_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "GarageType");

            migrationBuilder.DropForeignKey(
                name: "FK_ManPower_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "ManPower");

            migrationBuilder.DropForeignKey(
                name: "FK_Material_InspectionInstitution_GarageInspectionInstitutionRegistrationId",
                table: "Material");

            migrationBuilder.DropTable(
                name: "GarageFileAttachments");

            migrationBuilder.DropIndex(
                name: "IX_Material_GarageInspectionInstitutionRegistrationId",
                table: "Material");

            migrationBuilder.DropIndex(
                name: "IX_ManPower_GarageInspectionInstitutionRegistrationId",
                table: "ManPower");

            migrationBuilder.DropIndex(
                name: "IX_GarageType_GarageInspectionInstitutionRegistrationId",
                table: "GarageType");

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
                name: "AreaofWork",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "GarageType",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "InspectionDate",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "ManPower",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "Material",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "GarageType");

            migrationBuilder.DropColumn(
                name: "GarageInspectionInstitutionRegistrationId",
                table: "AreaofWork");

            migrationBuilder.AddColumn<int>(
                name: "AreaofWorkId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarageTypeId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionInstitutionShortName",
                table: "InspectionInstitution",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageInspectionInstitutionShortName",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManPowerId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaterialId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhysicalAddress",
                table: "InspectionInstitution",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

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
    }
}
