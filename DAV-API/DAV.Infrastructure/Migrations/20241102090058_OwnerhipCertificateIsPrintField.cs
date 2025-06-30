using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OwnerhipCertificateIsPrintField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPrintApproved",
                table: "VehicleOwnershipCertificate",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "licenseInjunctions",
                columns: table => new
                {
                    LicenseInjunctionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InjunctionStatus = table.Column<int>(type: "int", nullable: true),
                    InjunctionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLetterReceptionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInjunctionApproved = table.Column<bool>(type: "bit", nullable: true),
                    InjunctionApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLiftedReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLiftedReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedReceivedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionDuration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftingRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInjunctionLiftedApprovedBy = table.Column<bool>(type: "bit", nullable: true),
                    Appendix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: true),
                    VehicleInjunctionReasonId = table.Column<int>(type: "int", nullable: true),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    ThirdPartyRegistrationId = table.Column<int>(type: "int", nullable: true),
                    LicenseType = table.Column<int>(type: "int", nullable: true),
                    LicenseLevelId = table.Column<int>(type: "int", nullable: true),
                    ServiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LetterHeaderId = table.Column<int>(type: "int", nullable: true),
                    ThirdPartyCategoryId = table.Column<int>(type: "int", nullable: false),
                    InjunctionDay = table.Column<int>(type: "int", nullable: true),
                    InjunctionMonth = table.Column<int>(type: "int", nullable: true),
                    InjunctionYear = table.Column<int>(type: "int", nullable: true),
                    InjunctionLiftedDay = table.Column<int>(type: "int", nullable: true),
                    InjunctionLiftedMonth = table.Column<int>(type: "int", nullable: true),
                    InjunctionLiftedYear = table.Column<int>(type: "int", nullable: true),
                    InjunctionLetterReceptioneDay = table.Column<int>(type: "int", nullable: true),
                    InjunctionLetterReceptionMonth = table.Column<int>(type: "int", nullable: true),
                    InjunctionLetterReceptionYear = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_licenseInjunctions", x => x.LicenseInjunctionId);
                    table.ForeignKey(
                        name: "FK_licenseInjunctions_ThridPartyRegistrations_ThirdPartyRegistrationId",
                        column: x => x.ThirdPartyRegistrationId,
                        principalTable: "ThridPartyRegistrations",
                        principalColumn: "ThirdPartyRegistrationId");
                    table.ForeignKey(
                        name: "FK_licenseInjunctions_VehicleInjunctionReasons_VehicleInjunctionReasonId",
                        column: x => x.VehicleInjunctionReasonId,
                        principalTable: "VehicleInjunctionReasons",
                        principalColumn: "VehicleInjunctionReasonId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_licenseInjunctions_ThirdPartyRegistrationId",
                table: "licenseInjunctions",
                column: "ThirdPartyRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_licenseInjunctions_VehicleInjunctionReasonId",
                table: "licenseInjunctions",
                column: "VehicleInjunctionReasonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "licenseInjunctions");

            migrationBuilder.DropColumn(
                name: "IsPrintApproved",
                table: "VehicleOwnershipCertificate");
        }
    }
}
