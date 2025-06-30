using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class garagesystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Country_CountryId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Kebele_KebeleId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Region_RegionId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Wereda_WeredaId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Zone_ZoneId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_CountryId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_KebeleId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_RegionId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_WeredaId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_InspectorTechnicianRegistrations_ZoneId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropColumn(
                name: "KebeleId",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "InspectorTechnicianRegistrations",
                newName: "TechnicianFile");

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "InspectorTechnicianRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KebeleName",
                table: "InspectorTechnicianRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicenseType",
                table: "InspectorTechnicianRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GarageFile",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KebeleName",
                table: "InspectionInstitution",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "InspectionInstitution",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeredaId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "InspectionInstitution",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InspectionInstitutionRegistrationId",
                table: "FileAttachments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectorTechnicianRegistrationId",
                table: "FileAttachments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropColumn(
                name: "KebeleName",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropColumn(
                name: "LicenseType",
                table: "InspectorTechnicianRegistrations");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "GarageFile",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "KebeleName",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "WeredaId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "InspectionInstitution");

            migrationBuilder.DropColumn(
                name: "InspectionInstitutionRegistrationId",
                table: "FileAttachments");

            migrationBuilder.DropColumn(
                name: "InspectorTechnicianRegistrationId",
                table: "FileAttachments");

            migrationBuilder.RenameColumn(
                name: "TechnicianFile",
                table: "InspectorTechnicianRegistrations",
                newName: "UserName");

            migrationBuilder.AddColumn<int>(
                name: "KebeleId",
                table: "InspectorTechnicianRegistrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_CountryId",
                table: "InspectorTechnicianRegistrations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_KebeleId",
                table: "InspectorTechnicianRegistrations",
                column: "KebeleId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_RegionId",
                table: "InspectorTechnicianRegistrations",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_WeredaId",
                table: "InspectorTechnicianRegistrations",
                column: "WeredaId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_ZoneId",
                table: "InspectorTechnicianRegistrations",
                column: "ZoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Country_CountryId",
                table: "InspectorTechnicianRegistrations",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "CountryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Kebele_KebeleId",
                table: "InspectorTechnicianRegistrations",
                column: "KebeleId",
                principalTable: "Kebele",
                principalColumn: "KebeleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Region_RegionId",
                table: "InspectorTechnicianRegistrations",
                column: "RegionId",
                principalTable: "Region",
                principalColumn: "RegionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Wereda_WeredaId",
                table: "InspectorTechnicianRegistrations",
                column: "WeredaId",
                principalTable: "Wereda",
                principalColumn: "WeredaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectorTechnicianRegistrations_Zone_ZoneId",
                table: "InspectorTechnicianRegistrations",
                column: "ZoneId",
                principalTable: "Zone",
                principalColumn: "ZoneId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
