using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LicensePrintLogHistoryIntgr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LicensePrintLog",
                columns: table => new
                {
                    LicensePrintLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NormalizedLicensePrintLogId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrintableLicenseType = table.Column<int>(type: "int", nullable: false),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    PrintedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrintedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicensePrintLog", x => x.LicensePrintLogId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LicensePrintLog");
        }
    }
}
