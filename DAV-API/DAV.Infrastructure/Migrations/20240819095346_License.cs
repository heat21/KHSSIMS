using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class License : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "LetterHeaderId",
            //    table: "VehicleInjunctions",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "OwnerId",
            //    table: "VehicleInjunctions",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BirthDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BirthMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BirthYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IssueDay",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IssueMonth",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IssueYear",
                table: "License",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            //migrationBuilder.CreateTable(
            //    name: "LicenseRenewals",
            //    columns: table => new
            //    {
            //        LicenseRenewalId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        RenewalDay = table.Column<int>(type: "int", nullable: false),
            //        RenewalMonth = table.Column<int>(type: "int", nullable: false),
            //        RenewalYear = table.Column<int>(type: "int", nullable: false),
            //        RenewalFromDay = table.Column<int>(type: "int", nullable: false),
            //        RenewalFromMonth = table.Column<int>(type: "int", nullable: false),
            //        RenewalFromYear = table.Column<int>(type: "int", nullable: false),
            //        RenewalUpToDay = table.Column<int>(type: "int", nullable: false),
            //        RenewalUpToMonth = table.Column<int>(type: "int", nullable: false),
            //        RenewalUpToYear = table.Column<int>(type: "int", nullable: false),
            //        Reason = table.Column<int>(type: "int", nullable: false),
            //        LetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        CardSerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        LetterDay = table.Column<int>(type: "int", nullable: false),
            //        LetterMonth = table.Column<int>(type: "int", nullable: false),
            //        LetterYear = table.Column<int>(type: "int", nullable: false),
            //        CountryId = table.Column<int>(type: "int", nullable: false),
            //        LicenseId = table.Column<int>(type: "int", nullable: false),
            //        ForiegnLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PoliceLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PoliceLetterDay = table.Column<int>(type: "int", nullable: true),
            //        PoliceLetterMonth = table.Column<int>(type: "int", nullable: true),
            //        PoliceLetterYear = table.Column<int>(type: "int", nullable: true),
            //        IsRenewalApproved = table.Column<bool>(type: "bit", nullable: false),
            //        InsertedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_LicenseRenewals", x => x.LicenseRenewalId);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LicenseRenewals");

            migrationBuilder.DropColumn(
                name: "LetterHeaderId",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "VehicleInjunctions");

            migrationBuilder.DropColumn(
                name: "BirthDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "BirthMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "BirthYear",
                table: "License");

            migrationBuilder.DropColumn(
                name: "IssueDay",
                table: "License");

            migrationBuilder.DropColumn(
                name: "IssueMonth",
                table: "License");

            migrationBuilder.DropColumn(
                name: "IssueYear",
                table: "License");
        }
    }
}
