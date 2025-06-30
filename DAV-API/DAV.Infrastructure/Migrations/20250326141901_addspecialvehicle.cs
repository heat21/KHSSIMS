using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addspecialvehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsItFroFederal",
                table: "VehiclePriceEstimations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AnnualInspectionforSpecialCase",
                columns: table => new
                {
                    AnnualInspectionSpecialCaseVehicleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PreviousInspectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    LetterHeaderId = table.Column<int>(type: "int", nullable: true),
                    PlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChasisNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EngineNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: true),
                    UnitOfMesearmentId = table.Column<int>(type: "int", nullable: true),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    InspectionTechnicianId = table.Column<int>(type: "int", nullable: false),
                    InspectionInstitutionId = table.Column<int>(type: "int", nullable: false),
                    VehicleModelId = table.Column<int>(type: "int", nullable: true),
                    AnnualInspectioDay = table.Column<int>(type: "int", nullable: true),
                    AnnualInspectioMonth = table.Column<int>(type: "int", nullable: true),
                    AnnualInspectioYear = table.Column<int>(type: "int", nullable: true),
                    PerviousInspectioDay = table.Column<int>(type: "int", nullable: true),
                    PerviousInspectioMonth = table.Column<int>(type: "int", nullable: true),
                    PerviousInspectioYear = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualInspectionforSpecialCase", x => x.AnnualInspectionSpecialCaseVehicleId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnnualInspectionforSpecialCase");

            migrationBuilder.DropColumn(
                name: "IsItFroFederal",
                table: "VehiclePriceEstimations");
        }
    }
}
