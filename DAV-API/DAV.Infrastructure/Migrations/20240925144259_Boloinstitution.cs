using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Boloinstitution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_InspectionInstitution_InspectionInstitutionRegistrationId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_InspectionInstitutionRegistrationId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.RenameColumn(
                name: "InspectorTechnicianRegistrationId",
                table: "AnnualInspection",
                newName: "InspectionTechnicianId");

            migrationBuilder.RenameColumn(
                name: "InspectionInstitutionRegistrationId",
                table: "AnnualInspection",
                newName: "InspectionInstitutionId");

            migrationBuilder.CreateTable(
                name: "InspectionInstitutions",
                columns: table => new
                {
                    InspectionInstitutionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhysicalAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionInstitutions", x => x.InspectionInstitutionId);
                });

            migrationBuilder.CreateTable(
                name: "InspectionTechnicians",
                columns: table => new
                {
                    InspectionTechnicianId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullNameLocal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectionInstitutionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionTechnicians", x => x.InspectionTechnicianId);
                    table.ForeignKey(
                        name: "FK_InspectionTechnicians_InspectionInstitutions_InspectionInstitutionId",
                        column: x => x.InspectionInstitutionId,
                        principalTable: "InspectionInstitutions",
                        principalColumn: "InspectionInstitutionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InspectionTechnicians_InspectionInstitutionId",
                table: "InspectionTechnicians",
                column: "InspectionInstitutionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InspectionTechnicians");

            migrationBuilder.DropTable(
                name: "InspectionInstitutions");

            migrationBuilder.RenameColumn(
                name: "InspectionTechnicianId",
                table: "AnnualInspection",
                newName: "InspectorTechnicianRegistrationId");

            migrationBuilder.RenameColumn(
                name: "InspectionInstitutionId",
                table: "AnnualInspection",
                newName: "InspectionInstitutionRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_InspectionInstitutionRegistrationId",
                table: "InspectorTechnicianRegistrations",
                column: "InspectionInstitutionRegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_InspectionInstitution_InspectionInstitutionRegistrationId",
                table: "InspectorTechnicianRegistrations",
                column: "InspectionInstitutionRegistrationId",
                principalTable: "InspectionInstitution",
                principalColumn: "InspectionInstitutionRegistrationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
