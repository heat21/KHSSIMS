using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class estimation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BrandName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Fax",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FristName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GovernmentBodyOwnerLocalName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GovernmentBodyOwnerName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupLocalName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseNumber",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "VehiclePriceEstimations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageFristName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageLastName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalLanguageMiddleName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationLocalName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationName",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhoto",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerTypes",
                table: "VehiclePriceEstimations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "POBox",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Profession",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryPhoneNumber",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceNumber",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TinNo",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "VehiclePriceEstimations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsItApproved",
                table: "VehicleOwnershipTransfer",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "EmailAddress",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "Fax",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "FristName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "GovernmentBodyOwnerLocalName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "GovernmentBodyOwnerName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "GroupLocalName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "HouseNumber",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LocalLanguageFristName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LocalLanguageLastName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "LocalLanguageMiddleName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "OrganizationLocalName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "OrganizationName",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "OwnerPhoto",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "OwnerTypes",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "POBox",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "Profession",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "SecondaryPhoneNumber",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "ServiceNumber",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "TinNo",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "VehiclePriceEstimations");

            migrationBuilder.DropColumn(
                name: "IsItApproved",
                table: "VehicleOwnershipTransfer");
        }
    }
}
