using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldstoEstimation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_VehiclePriceEstimations_VehiclePriceEstimationId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_VehiclePriceEstimationId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.AddColumn<int>(
                name: "PlateNumberIssuanceId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleInspectionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleRegistrationId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Fax",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FristName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GovernmentBodyOwnerLocalName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GovernmentBodyOwnerName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupLocalName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseNumber",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "VehicleOwnershipTransfer",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "KebeleId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KebeleName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageFristName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageLastName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageMiddleName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationLocalName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationName",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhoto",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerType",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "POBox",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PlateNumberIssuanceId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Profession",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryPhoneNumber",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TinNo",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleRegistrationId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "VehicleOwnershipTransfer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeredaId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "VehicleOwnershipTransfer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_CountryId",
                table: "VehicleOwnershipTransfer",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_KebeleId",
                table: "VehicleOwnershipTransfer",
                column: "KebeleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_RegionId",
                table: "VehicleOwnershipTransfer",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_WeredaId",
                table: "VehicleOwnershipTransfer",
                column: "WeredaId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_ZoneId",
                table: "VehicleOwnershipTransfer",
                column: "ZoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_Country_CountryId",
                table: "VehicleOwnershipTransfer",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "CountryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_Kebele_KebeleId",
                table: "VehicleOwnershipTransfer",
                column: "KebeleId",
                principalTable: "Kebele",
                principalColumn: "KebeleId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_Region_RegionId",
                table: "VehicleOwnershipTransfer",
                column: "RegionId",
                principalTable: "Region",
                principalColumn: "RegionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_Wereda_WeredaId",
                table: "VehicleOwnershipTransfer",
                column: "WeredaId",
                principalTable: "Wereda",
                principalColumn: "WeredaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_Zone_ZoneId",
                table: "VehicleOwnershipTransfer",
                column: "ZoneId",
                principalTable: "Zone",
                principalColumn: "ZoneId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_Country_CountryId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_Kebele_KebeleId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_Region_RegionId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_Wereda_WeredaId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleOwnershipTransfer_Zone_ZoneId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_CountryId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_KebeleId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_RegionId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_WeredaId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropIndex(
                name: "IX_VehicleOwnershipTransfer_ZoneId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "PlateNumberIssuanceId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "VehicleInspectionId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "VehicleRegistrationId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BrandName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "EmailAddress",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "Fax",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "FristName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "GovernmentBodyOwnerLocalName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "GovernmentBodyOwnerName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "GroupLocalName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "HouseNumber",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "KebeleId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "KebeleName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "LocalLanguageFristName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "LocalLanguageLastName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "LocalLanguageMiddleName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "OrganizationLocalName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "OrganizationName",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "OwnerPhoto",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "OwnerType",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "POBox",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "PlateNumberIssuanceId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "Profession",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "SecondaryPhoneNumber",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "TinNo",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "VehicleRegistrationId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "WeredaId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "VehicleOwnershipTransfer");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_VehiclePriceEstimationId",
                table: "VehicleOwnershipTransfer",
                column: "VehiclePriceEstimationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleOwnershipTransfer_VehiclePriceEstimations_VehiclePriceEstimationId",
                table: "VehicleOwnershipTransfer",
                column: "VehiclePriceEstimationId",
                principalTable: "VehiclePriceEstimations",
                principalColumn: "VehiclePriceEstimationId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
