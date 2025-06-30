using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class estimationprice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimationReasons_VehiclePriceEstimations_VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons");

            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimations_CompanyMade_CompanyMadeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimations_CountryMade_CountryMadeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimations_DepreciationAdjustments_DepreciationAdjustmentId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimations_InflationAdjustments_InflationAdjustmentId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropForeignKey(
                name: "FK_VehiclePriceEstimations_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimations_CompanyMadeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimations_CountryMadeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimations_DepreciationAdjustmentId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimations_InflationAdjustmentId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimations_VehicleOwnershipCertificateId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropIndex(
                name: "IX_VehiclePriceEstimationReasons_VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons");

            migrationBuilder.DropColumn(
                name: "VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons");

            migrationBuilder.AlterColumn<int>(
                name: "VehiclePriceEstimationReasonId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleInspectionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "InflationAdjustmentId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DepreciationAdjustmentId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CountryMadeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CompanyMadeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BodyTypeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuyerFullName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuyerKebele",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuyerRegionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuyerWeredaId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuyerZoneId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CommittePoint",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractorFullName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractorKebele",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContractorRegionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContractorWeredaId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContractorZoneId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KebeleId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LetterHeaderId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceTypeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleTypeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeredaId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyTypeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BuyerFullName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BuyerKebele",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BuyerRegionId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BuyerWeredaId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "BuyerZoneId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "CommittePoint",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ContractorFullName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ContractorKebele",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ContractorRegionId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ContractorWeredaId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ContractorZoneId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "KebeleId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "VehicleTypeId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "WeredaId",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "VehiclePriceEstimations");

            migrationBuilder.AlterColumn<int>(
                name: "VehiclePriceEstimationReasonId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleInspectionId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InflationAdjustmentId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepreciationAdjustmentId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CountryMadeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CompanyMadeId",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimations_CompanyMadeId",
                table: "VehiclePriceEstimations",
                column: "CompanyMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimations_CountryMadeId",
                table: "VehiclePriceEstimations",
                column: "CountryMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimations_DepreciationAdjustmentId",
                table: "VehiclePriceEstimations",
                column: "DepreciationAdjustmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimations_InflationAdjustmentId",
                table: "VehiclePriceEstimations",
                column: "InflationAdjustmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimations_VehicleOwnershipCertificateId",
                table: "VehiclePriceEstimations",
                column: "VehicleOwnershipCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimationReasons_VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons",
                column: "VehiclePriceEstimationId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimationReasons_VehiclePriceEstimations_VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons",
                column: "VehiclePriceEstimationId",
                principalTable: "VehiclePriceEstimations",
                principalColumn: "VehiclePriceEstimationId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimations_CompanyMade_CompanyMadeId",
                table: "VehiclePriceEstimations",
                column: "CompanyMadeId",
                principalTable: "CompanyMade",
                principalColumn: "CompanyMadeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimations_CountryMade_CountryMadeId",
                table: "VehiclePriceEstimations",
                column: "CountryMadeId",
                principalTable: "CountryMade",
                principalColumn: "CountryMadeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimations_DepreciationAdjustments_DepreciationAdjustmentId",
                table: "VehiclePriceEstimations",
                column: "DepreciationAdjustmentId",
                principalTable: "DepreciationAdjustments",
                principalColumn: "DepreciationAdjustmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimations_InflationAdjustments_InflationAdjustmentId",
                table: "VehiclePriceEstimations",
                column: "InflationAdjustmentId",
                principalTable: "InflationAdjustments",
                principalColumn: "InflationAdjustmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehiclePriceEstimations_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                table: "VehiclePriceEstimations",
                column: "VehicleOwnershipCertificateId",
                principalTable: "VehicleOwnershipCertificate",
                principalColumn: "VehicleOwnershipCertificateId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
