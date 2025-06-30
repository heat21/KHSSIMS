using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialResetMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccidentCauses",
                columns: table => new
                {
                    AccidentCauseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccidentCauseName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccidentCauses", x => x.AccidentCauseId);
                });

            migrationBuilder.CreateTable(
                name: "AccidentType",
                columns: table => new
                {
                    AccidentTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccidentTypeName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Accident__DF01314A8ECD760E", x => x.AccidentTypeId);
                });

            migrationBuilder.CreateTable(
                name: "AnnualInspection",
                columns: table => new
                {
                    AnnualInspectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoadUnit = table.Column<float>(type: "real", nullable: false),
                    TechnicianName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GarageInstitutionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderNumber = table.Column<int>(type: "int", nullable: false),
                    VerifiedLoadSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionTableNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomDutyWorkerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionMachineNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TownRegionWorkerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    MajorId = table.Column<int>(type: "int", nullable: true),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: true),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualInspection", x => x.AnnualInspectionId);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    CountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NationalityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CountryDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryLocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NationalityDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NationalityLocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "CountryMade",
                columns: table => new
                {
                    CountryMadeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryMadeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryMadeCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CountryMadePoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryMade", x => x.CountryMadeId);
                });

            migrationBuilder.CreateTable(
                name: "DepreciationAdjustments",
                columns: table => new
                {
                    DepreciationAdjustmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePeriod = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepreciationAdjustmentPoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepreciationAdjustments", x => x.DepreciationAdjustmentId);
                });

            migrationBuilder.CreateTable(
                name: "ExamSettings",
                columns: table => new
                {
                    ExamSettingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PassMark = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    NumberOfQuestion = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    TimeDurationInMinute = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSettings", x => x.ExamSettingId);
                });

            migrationBuilder.CreateTable(
                name: "ExamShifts",
                columns: table => new
                {
                    ExamShiftId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamShifts", x => x.ExamShiftId);
                });

            migrationBuilder.CreateTable(
                name: "Incident",
                columns: table => new
                {
                    IncidentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IncidentType = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    IncidentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IncidentTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cause = table.Column<int>(type: "int", nullable: false),
                    ImpactDamage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DamageAmount = table.Column<decimal>(type: "decimal(18,2)", maxLength: 50, nullable: false),
                    ReportedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incident", x => x.IncidentId);
                });

            migrationBuilder.CreateTable(
                name: "InflationAdjustments",
                columns: table => new
                {
                    InflationAdjustmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePeriod = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InflationAdjustmentPoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InflationAdjustments", x => x.InflationAdjustmentId);
                });

            migrationBuilder.CreateTable(
                name: "InspectionInstitution",
                columns: table => new
                {
                    InspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionInstitutionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageInspectionInstitutionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectionInstitutionShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LocalLanguageInspectionInstitutionShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhysicalAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    POBox = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SecondaryPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BrandName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TinNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionInstitution", x => x.InspectionInstitutionRegistrationId);
                });

            migrationBuilder.CreateTable(
                name: "Kebele",
                columns: table => new
                {
                    KebeleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kebele", x => x.KebeleId);
                });

            migrationBuilder.CreateTable(
                name: "LetterHeader",
                columns: table => new
                {
                    LetterHeaderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhysicalAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LetterHeader", x => x.LetterHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "LetterRequestingRegistration",
                columns: table => new
                {
                    LetterRequestingRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LetterRequestingRegistration", x => x.LetterRequestingRegistrationId);
                });

            migrationBuilder.CreateTable(
                name: "LetterType",
                columns: table => new
                {
                    LetterTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LetterTypeCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LetterType", x => x.LetterTypeId);
                });

            migrationBuilder.CreateTable(
                name: "LicenseLevels",
                columns: table => new
                {
                    LicenseLevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameEnglish = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseLevels", x => x.LicenseLevelId);
                });

            migrationBuilder.CreateTable(
                name: "LicenseTypes",
                columns: table => new
                {
                    LicenseTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseTypes", x => x.LicenseTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Major",
                columns: table => new
                {
                    MajorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MajorCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LocalLanguageCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ServiceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageService = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Digits = table.Column<int>(type: "int", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasMinor = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Major", x => x.MajorId);
                });

            migrationBuilder.CreateTable(
                name: "Minor",
                columns: table => new
                {
                    MinorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MinorCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Minor", x => x.MinorId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentOrder",
                columns: table => new
                {
                    PaymentOrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PaymentOrderStatus = table.Column<bool>(type: "bit", nullable: false),
                    PaymentOrderTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOrder", x => x.PaymentOrderId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentOrderType",
                columns: table => new
                {
                    PaymentOrderTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentCategory = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOrderType", x => x.PaymentOrderTypeId);
                });

            migrationBuilder.CreateTable(
                name: "PlateSizes",
                columns: table => new
                {
                    PlateSizeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlateWidth = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlateHeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlateDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlateSizes", x => x.PlateSizeId);
                });

            migrationBuilder.CreateTable(
                name: "QuestionCategories",
                columns: table => new
                {
                    QuestionCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionCategories", x => x.QuestionCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Region",
                columns: table => new
                {
                    RegionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Region", x => x.RegionId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyCategories",
                columns: table => new
                {
                    ThirdPartyCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyCategories", x => x.ThirdPartyCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "TrainingCenter",
                columns: table => new
                {
                    TrainingCenterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TradeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BrandName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TinNo = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingCenter", x => x.TrainingCenterId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInjunctionReasons",
                columns: table => new
                {
                    VehicleInjunctionReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InjunctionReasonCode = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleInjunctionReasons", x => x.VehicleInjunctionReasonId);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                columns: table => new
                {
                    VehicleModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Width = table.Column<float>(type: "real", nullable: false),
                    Length = table.Column<float>(type: "real", nullable: false),
                    Height = table.Column<float>(type: "real", nullable: false),
                    FrontBoardSize = table.Column<float>(type: "real", nullable: false),
                    AxelLength = table.Column<int>(type: "int", nullable: false),
                    EngineCapacity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CylinderQuantity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HorsePower = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManfacturerFactory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TyerFrontType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TyerRearType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TyerFrontQuantity = table.Column<int>(type: "int", nullable: false),
                    TyerRearQuantity = table.Column<int>(type: "int", nullable: false),
                    AxleFrontQuantity = table.Column<int>(type: "int", nullable: false),
                    AxleRearQuantity = table.Column<int>(type: "int", nullable: false),
                    Totalweight = table.Column<float>(type: "real", nullable: false),
                    Unitweight = table.Column<float>(type: "real", nullable: false),
                    LoadSize = table.Column<float>(type: "real", nullable: false),
                    LoadAmount = table.Column<float>(type: "real", nullable: false),
                    DrivingType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarshType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModels", x => x.VehicleModelId);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePlateCategory",
                columns: table => new
                {
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehiclePlateCategoryCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclePlateCategory", x => x.VehiclePlateCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "WantedDrivers",
                columns: table => new
                {
                    WantedDriverId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WantedStatus = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    WantedReason = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WantedDrivers", x => x.WantedDriverId);
                });

            migrationBuilder.CreateTable(
                name: "WantedVehicles",
                columns: table => new
                {
                    WantedVehicleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlateNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WantedStatus = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    WantedReason = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WantedVehicles", x => x.WantedVehicleId);
                });

            migrationBuilder.CreateTable(
                name: "Wereda",
                columns: table => new
                {
                    WeredaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wereda", x => x.WeredaId);
                });

            migrationBuilder.CreateTable(
                name: "Zone",
                columns: table => new
                {
                    ZoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zone", x => x.ZoneId);
                });

            migrationBuilder.CreateTable(
                name: "ExamSchedules",
                columns: table => new
                {
                    ExamScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamPlace = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExamDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    ExamType = table.Column<int>(type: "int", nullable: false),
                    ExamShiftId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSchedules", x => x.ExamScheduleId);
                    table.ForeignKey(
                        name: "FK_ExamSchedules_ExamShifts_ExamShiftId",
                        column: x => x.ExamShiftId,
                        principalTable: "ExamShifts",
                        principalColumn: "ExamShiftId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncidentDocuments",
                columns: table => new
                {
                    IncidentDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilePath = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", maxLength: 50, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IncidentId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentDocuments", x => x.IncidentDocumentId);
                    table.ForeignKey(
                        name: "FK_IncidentDocuments_Incident_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incident",
                        principalColumn: "IncidentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Penalty",
                columns: table => new
                {
                    PenaltyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Violation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FineAmount = table.Column<decimal>(type: "decimal(18,2)", maxLength: 50, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", maxLength: 50, nullable: false),
                    IssuedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IncidentId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Penalty", x => x.PenaltyId);
                    table.ForeignKey(
                        name: "FK_Penalty_Incident_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incident",
                        principalColumn: "IncidentId");
                });

            migrationBuilder.CreateTable(
                name: "LetterTemplates",
                columns: table => new
                {
                    LetterTemplatesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleOne = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleTwo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleThree = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleFour = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleFive = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleSix = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArticleSeven = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsEnjoinedNotIssue = table.Column<bool>(type: "bit", nullable: false),
                    IsDutyFreeNotIssue = table.Column<bool>(type: "bit", nullable: false),
                    LetterRequestingRegistrationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LetterTemplates", x => x.LetterTemplatesId);
                    table.ForeignKey(
                        name: "FK_LetterTemplates_LetterRequestingRegistration_LetterRequestingRegistrationId",
                        column: x => x.LetterRequestingRegistrationId,
                        principalTable: "LetterRequestingRegistration",
                        principalColumn: "LetterRequestingRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExamSettingCategories",
                columns: table => new
                {
                    ExamSettingCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionCategoryId = table.Column<int>(type: "int", nullable: false),
                    NumberOfQuestion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSettingCategories", x => x.ExamSettingCategoryId);
                    table.ForeignKey(
                        name: "FK_ExamSettingCategories_QuestionCategories_QuestionCategoryId",
                        column: x => x.QuestionCategoryId,
                        principalTable: "QuestionCategories",
                        principalColumn: "QuestionCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Question",
                columns: table => new
                {
                    QuestionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Language = table.Column<int>(type: "int", nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    TextQuestion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionImge = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    QuestionImageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuestionCategoryId = table.Column<int>(type: "int", nullable: false),
                    IsChoice1Image = table.Column<bool>(type: "bit", nullable: true),
                    Choice1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice1Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsChoice2Image = table.Column<bool>(type: "bit", nullable: true),
                    Choice2Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice2Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsChoice3Image = table.Column<bool>(type: "bit", nullable: true),
                    Choice3Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice3Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsChoice4Image = table.Column<bool>(type: "bit", nullable: true),
                    Choice4Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice4Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsChoice5Image = table.Column<bool>(type: "bit", nullable: true),
                    Choice5Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice5Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsCommonToAll = table.Column<bool>(type: "bit", nullable: false),
                    Answer = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question", x => x.QuestionId);
                    table.ForeignKey(
                        name: "FK_Question_QuestionCategories_QuestionCategoryId",
                        column: x => x.QuestionCategoryId,
                        principalTable: "QuestionCategories",
                        principalColumn: "QuestionCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThridPartyRegistrations",
                columns: table => new
                {
                    ThirdPartyRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThirdPartyCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThridPartyRegistrations", x => x.ThirdPartyRegistrationId);
                    table.ForeignKey(
                        name: "FK_ThridPartyRegistrations_ThirdPartyCategories_ThirdPartyCategoryId",
                        column: x => x.ThirdPartyCategoryId,
                        principalTable: "ThirdPartyCategories",
                        principalColumn: "ThirdPartyCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Applicant",
                columns: table => new
                {
                    ApplicantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstNameEnglish = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleNameEnglish = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastNameEnglish = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Gender = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", maxLength: 100, nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nationalty = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantPhoto = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    HouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Approval = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    Education = table.Column<int>(type: "int", nullable: false),
                    TheoreticalExam = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    PracticalExam = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    LicenseLevelId = table.Column<int>(type: "int", nullable: false),
                    TrainingCenterId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicant", x => x.ApplicantId);
                    table.ForeignKey(
                        name: "FK_Applicant_LicenseLevels_LicenseLevelId",
                        column: x => x.LicenseLevelId,
                        principalTable: "LicenseLevels",
                        principalColumn: "LicenseLevelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Applicant_TrainingCenter_TrainingCenterId",
                        column: x => x.TrainingCenterId,
                        principalTable: "TrainingCenter",
                        principalColumn: "TrainingCenterId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlateNumberIssuances",
                columns: table => new
                {
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlateState = table.Column<int>(type: "int", nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlateNumberIssuanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlateNumberReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullPlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualPlateNumberReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReturned = table.Column<bool>(type: "bit", nullable: true),
                    IsTemporary = table.Column<bool>(type: "bit", nullable: true),
                    MajorId = table.Column<int>(type: "int", nullable: false),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: true),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: false),
                    PlateSizeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlateNumberIssuances", x => x.PlateNumberIssuanceId);
                    table.ForeignKey(
                        name: "FK_PlateNumberIssuances_Major_MajorId",
                        column: x => x.MajorId,
                        principalTable: "Major",
                        principalColumn: "MajorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlateNumberIssuances_PlateSizes_PlateSizeId",
                        column: x => x.PlateSizeId,
                        principalTable: "PlateSizes",
                        principalColumn: "PlateSizeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlateNumberIssuances_VehiclePlateCategory_VehiclePlateCategoryId",
                        column: x => x.VehiclePlateCategoryId,
                        principalTable: "VehiclePlateCategory",
                        principalColumn: "VehiclePlateCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleType",
                columns: table => new
                {
                    VehicleTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleType", x => x.VehicleTypeId);
                    table.ForeignKey(
                        name: "FK_VehicleType_VehiclePlateCategory_VehiclePlateCategoryId",
                        column: x => x.VehiclePlateCategoryId,
                        principalTable: "VehiclePlateCategory",
                        principalColumn: "VehiclePlateCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectorTechnicianRegistrations",
                columns: table => new
                {
                    InspectorTechnicianRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectorTechnicianRegistrationCode = table.Column<int>(type: "int", nullable: false),
                    FristName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageFristName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageLastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    HouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkExperience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionInstitutionRegistrationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectorTechnicianRegistrations", x => x.InspectorTechnicianRegistrationId);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_InspectionInstitution_InspectionInstitutionRegistrationId",
                        column: x => x.InspectionInstitutionRegistrationId,
                        principalTable: "InspectionInstitution",
                        principalColumn: "InspectionInstitutionRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_Kebele_KebeleId",
                        column: x => x.KebeleId,
                        principalTable: "Kebele",
                        principalColumn: "KebeleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_Region_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Region",
                        principalColumn: "RegionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_Wereda_WeredaId",
                        column: x => x.WeredaId,
                        principalTable: "Wereda",
                        principalColumn: "WeredaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorTechnicianRegistrations_Zone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    OwnerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FristName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageFristName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Profession = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    HouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    OwnerType = table.Column<int>(type: "int", nullable: false),
                    OrganizationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationLocalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    POBox = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrandName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TinNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GovernmentBodyOwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GovernmentBodyOwnerLocalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.OwnerId);
                    table.ForeignKey(
                        name: "FK_Owners_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Owners_Kebele_KebeleId",
                        column: x => x.KebeleId,
                        principalTable: "Kebele",
                        principalColumn: "KebeleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Owners_Region_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Region",
                        principalColumn: "RegionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Owners_Wereda_WeredaId",
                        column: x => x.WeredaId,
                        principalTable: "Wereda",
                        principalColumn: "WeredaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Owners_Zone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Choice",
                columns: table => new
                {
                    ChoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", maxLength: 50, nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Choice", x => x.ChoiceId);
                    table.ForeignKey(
                        name: "FK_Choice_Question_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Question",
                        principalColumn: "QuestionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantDocuments",
                columns: table => new
                {
                    ApplicantDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantDocumentTypes = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantDocuments", x => x.ApplicantDocumentId);
                    table.ForeignKey(
                        name: "FK_ApplicantDocuments_Applicant_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicant",
                        principalColumn: "ApplicantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantExamSchedules",
                columns: table => new
                {
                    ApplicantExamScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamScheduleId = table.Column<int>(type: "int", nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantExamSchedules", x => x.ApplicantExamScheduleId);
                    table.ForeignKey(
                        name: "FK_ApplicantExamSchedules_Applicant_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicant",
                        principalColumn: "ApplicantId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantExamSchedules_ExamSchedules_ExamScheduleId",
                        column: x => x.ExamScheduleId,
                        principalTable: "ExamSchedules",
                        principalColumn: "ExamScheduleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "License",
                columns: table => new
                {
                    LicenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstNameEnglish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleNameEnglish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastNameEnglish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Photo = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    HouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupplierPlace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicantId = table.Column<int>(type: "int", nullable: true),
                    LicenseTypeId = table.Column<int>(type: "int", nullable: false),
                    LicenseLevelId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_License", x => x.LicenseId);
                    table.ForeignKey(
                        name: "FK_License_Applicant_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicant",
                        principalColumn: "ApplicantId");
                    table.ForeignKey(
                        name: "FK_License_LicenseLevels_LicenseLevelId",
                        column: x => x.LicenseLevelId,
                        principalTable: "LicenseLevels",
                        principalColumn: "LicenseLevelId");
                    table.ForeignKey(
                        name: "FK_License_LicenseTypes_LicenseTypeId",
                        column: x => x.LicenseTypeId,
                        principalTable: "LicenseTypes",
                        principalColumn: "LicenseTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificationType = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    NotificationTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NotificationContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NotificationGatway = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    NotificationStatus = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notification_Applicant_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicant",
                        principalColumn: "ApplicantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlateNumberReturn",
                columns: table => new
                {
                    PlateNumberReturnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActualPlateNumberReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlateNumberReturn", x => x.PlateNumberReturnId);
                    table.ForeignKey(
                        name: "FK_PlateNumberReturn_PlateNumberIssuances_PlateNumberIssuanceId",
                        column: x => x.PlateNumberIssuanceId,
                        principalTable: "PlateNumberIssuances",
                        principalColumn: "PlateNumberIssuanceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Point = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CapacityUnit = table.Column<int>(type: "int", nullable: false),
                    MinCapacity = table.Column<int>(type: "int", nullable: false),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.ServiceTypeId);
                    table.ForeignKey(
                        name: "FK_ServiceTypes_VehicleType_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "VehicleType",
                        principalColumn: "VehicleTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Exam",
                columns: table => new
                {
                    ExamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamPlace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExamDate = table.Column<DateTime>(type: "datetime2", maxLength: 50, nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", maxLength: 50, nullable: false),
                    Step = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ExamStartingTime = table.Column<TimeOnly>(type: "time", maxLength: 50, nullable: false),
                    ExamEndingTime = table.Column<TimeOnly>(type: "time", maxLength: 50, nullable: true),
                    ExamDuration = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ExamStatus = table.Column<int>(type: "int", nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    ApplicantExamScheduleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exam", x => x.ExamId);
                    table.ForeignKey(
                        name: "FK_Exam_ApplicantExamSchedules_ApplicantExamScheduleId",
                        column: x => x.ApplicantExamScheduleId,
                        principalTable: "ApplicantExamSchedules",
                        principalColumn: "ApplicantExamScheduleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyMade",
                columns: table => new
                {
                    CompanyMadeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyMadeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CompanyMadeCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false),
                    CompanyMadePoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyMade", x => x.CompanyMadeId);
                    table.ForeignKey(
                        name: "FK_CompanyMade_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "ServiceTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExamDetail",
                columns: table => new
                {
                    ExamDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserAnswer = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                    CorrectAnswer = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamDetail", x => x.ExamDetailId);
                    table.ForeignKey(
                        name: "FK_ExamDetail_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exam",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamDetail_Question_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Question",
                        principalColumn: "QuestionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRegistration",
                columns: table => new
                {
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleSourceType = table.Column<int>(type: "int", nullable: false),
                    ServiceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeclarationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeclarationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaxPaymentOrderPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    Percentage = table.Column<int>(type: "int", maxLength: 10, nullable: true),
                    CustomDutyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SurTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeclarationValueAddedTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BillOfLadingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeclarationRemovalNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InvoicePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InvoiceValueAddedTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChassisNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EngineNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AuctionPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AuctionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AuctionStampDuty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StampDutyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DutyFree = table.Column<bool>(type: "bit", nullable: true),
                    StampDuty = table.Column<bool>(type: "bit", nullable: true),
                    ManufactureYear = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BodyManufacturer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChasisManufacturer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BodyColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehiclePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyMadeId = table.Column<int>(type: "int", nullable: true),
                    CountryMadeId = table.Column<int>(type: "int", nullable: true),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: true),
                    VehicleModelId = table.Column<int>(type: "int", nullable: true),
                    OwnerId = table.Column<int>(type: "int", nullable: true),
                    MajorId = table.Column<int>(type: "int", nullable: true),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRegistration", x => x.VehicleRegistrationId);
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_CompanyMade_CompanyMadeId",
                        column: x => x.CompanyMadeId,
                        principalTable: "CompanyMade",
                        principalColumn: "CompanyMadeId");
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_CountryMade_CountryMadeId",
                        column: x => x.CountryMadeId,
                        principalTable: "CountryMade",
                        principalColumn: "CountryMadeId");
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_Major_MajorId",
                        column: x => x.MajorId,
                        principalTable: "Major",
                        principalColumn: "MajorId");
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "ServiceTypeId");
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_VehicleModels_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalTable: "VehicleModels",
                        principalColumn: "VehicleModelId");
                    table.ForeignKey(
                        name: "FK_VehicleRegistration_VehiclePlateCategory_VehiclePlateCategoryId",
                        column: x => x.VehiclePlateCategoryId,
                        principalTable: "VehiclePlateCategory",
                        principalColumn: "VehiclePlateCategoryId");
                });

            migrationBuilder.CreateTable(
                name: "FileAttachments",
                columns: table => new
                {
                    FileAttachmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttachmentDocumentTypes = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileAttachments", x => x.FileAttachmentId);
                    table.ForeignKey(
                        name: "FK_FileAttachments_VehicleRegistration_VehicleRegistrationId",
                        column: x => x.VehicleRegistrationId,
                        principalTable: "VehicleRegistration",
                        principalColumn: "VehicleRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspection",
                columns: table => new
                {
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedService = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomDutyPeriod = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FrontBoardSize = table.Column<float>(type: "real", nullable: false),
                    BackBoardSize = table.Column<float>(type: "real", nullable: false),
                    VehicleColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoadUnit = table.Column<float>(type: "real", nullable: false),
                    OrderNumber = table.Column<int>(type: "int", nullable: false),
                    VerifiedLoadSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionTableNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomDutyWorkerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionMachineNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TownRegionWorkerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CompanyMadeId = table.Column<int>(type: "int", nullable: true),
                    CountryMadeId = table.Column<int>(type: "int", nullable: true),
                    VehicleModelId = table.Column<int>(type: "int", nullable: true),
                    MajorId = table.Column<int>(type: "int", nullable: true),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: true),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    InspectionCheckListId = table.Column<int>(type: "int", nullable: false),
                    VehicleInspectionReasonId = table.Column<int>(type: "int", nullable: false),
                    InspectorRegistrationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleInspection", x => x.VehicleInspectionId);
                    table.ForeignKey(
                        name: "FK_VehicleInspection_CompanyMade_CompanyMadeId",
                        column: x => x.CompanyMadeId,
                        principalTable: "CompanyMade",
                        principalColumn: "CompanyMadeId");
                    table.ForeignKey(
                        name: "FK_VehicleInspection_CountryMade_CountryMadeId",
                        column: x => x.CountryMadeId,
                        principalTable: "CountryMade",
                        principalColumn: "CountryMadeId");
                    table.ForeignKey(
                        name: "FK_VehicleInspection_Major_MajorId",
                        column: x => x.MajorId,
                        principalTable: "Major",
                        principalColumn: "MajorId");
                    table.ForeignKey(
                        name: "FK_VehicleInspection_PlateNumberIssuances_PlateNumberIssuanceId",
                        column: x => x.PlateNumberIssuanceId,
                        principalTable: "PlateNumberIssuances",
                        principalColumn: "PlateNumberIssuanceId");
                    table.ForeignKey(
                        name: "FK_VehicleInspection_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "ServiceTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleInspection_VehicleModels_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalTable: "VehicleModels",
                        principalColumn: "VehicleModelId");
                    table.ForeignKey(
                        name: "FK_VehicleInspection_VehicleRegistration_VehicleRegistrationId",
                        column: x => x.VehicleRegistrationId,
                        principalTable: "VehicleRegistration",
                        principalColumn: "VehicleRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleInspection_VehicleType_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "VehicleType",
                        principalColumn: "VehicleTypeId");
                });

            migrationBuilder.CreateTable(
                name: "VehicleOwnershipCertificate",
                columns: table => new
                {
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnershipNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MajorId = table.Column<int>(type: "int", nullable: true),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: true),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    OwnerId = table.Column<int>(type: "int", nullable: true),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: false),
                    VehicleModelId = table.Column<int>(type: "int", nullable: true),
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: false),
                    CountryMadeId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleOwnershipCertificate", x => x.VehicleOwnershipCertificateId);
                    table.ForeignKey(
                        name: "FK_VehicleOwnershipCertificate_VehicleRegistration_VehicleRegistrationId",
                        column: x => x.VehicleRegistrationId,
                        principalTable: "VehicleRegistration",
                        principalColumn: "VehicleRegistrationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionCheckLists",
                columns: table => new
                {
                    InspectionCheckListId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RollNumber = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InspectionList = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectionResultDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionCheckLists", x => x.InspectionCheckListId);
                    table.ForeignKey(
                        name: "FK_InspectionCheckLists_VehicleInspection_VehicleInspectionId",
                        column: x => x.VehicleInspectionId,
                        principalTable: "VehicleInspection",
                        principalColumn: "VehicleInspectionId");
                });

            migrationBuilder.CreateTable(
                name: "InspectorRegistrations",
                columns: table => new
                {
                    InspectorRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectorRegistrationCode = table.Column<int>(type: "int", nullable: false),
                    FristName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageFristName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalLanguageMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageLastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    HouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    WeredaId = table.Column<int>(type: "int", nullable: false),
                    KebeleId = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectorRegistrations", x => x.InspectorRegistrationId);
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_Kebele_KebeleId",
                        column: x => x.KebeleId,
                        principalTable: "Kebele",
                        principalColumn: "KebeleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_Region_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Region",
                        principalColumn: "RegionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_VehicleInspection_VehicleInspectionId",
                        column: x => x.VehicleInspectionId,
                        principalTable: "VehicleInspection",
                        principalColumn: "VehicleInspectionId");
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_Wereda_WeredaId",
                        column: x => x.WeredaId,
                        principalTable: "Wereda",
                        principalColumn: "WeredaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectorRegistrations_Zone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspectionReason",
                columns: table => new
                {
                    VehicleInspectionReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionReasonCode = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleInspectionId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleInspectionReason", x => x.VehicleInspectionReasonId);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionReason_VehicleInspection_VehicleInspectionId",
                        column: x => x.VehicleInspectionId,
                        principalTable: "VehicleInspection",
                        principalColumn: "VehicleInspectionId");
                });

            migrationBuilder.CreateTable(
                name: "DutyFreeVehicleServices",
                columns: table => new
                {
                    DutyFreeVehicleServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DutyType = table.Column<int>(type: "int", nullable: false),
                    ServiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyFreeAllowanceLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyFreeIssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DutyFreeReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyFreeIssueNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDutyFreeApproved = table.Column<bool>(type: "bit", nullable: false),
                    DutyFreeReleaseLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyFreeReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DutyFreeReleaseReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DutyFreeReleaseNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDutyFreeReleased = table.Column<bool>(type: "bit", nullable: false),
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DutyFreeVehicleServices", x => x.DutyFreeVehicleServiceId);
                    table.ForeignKey(
                        name: "FK_DutyFreeVehicleServices_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                        column: x => x.VehicleOwnershipCertificateId,
                        principalTable: "VehicleOwnershipCertificate",
                        principalColumn: "VehicleOwnershipCertificateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LetterServices",
                columns: table => new
                {
                    LetterServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LetterRequester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterRequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LetterResponseNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterResponseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LetterContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterServiceNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResponseLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsTransferApproved = table.Column<bool>(type: "bit", nullable: false),
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: false),
                    LetterTemplatesId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LetterServices", x => x.LetterServiceId);
                    table.ForeignKey(
                        name: "FK_LetterServices_LetterTemplates_LetterTemplatesId",
                        column: x => x.LetterTemplatesId,
                        principalTable: "LetterTemplates",
                        principalColumn: "LetterTemplatesId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LetterServices_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                        column: x => x.VehicleOwnershipCertificateId,
                        principalTable: "VehicleOwnershipCertificate",
                        principalColumn: "VehicleOwnershipCertificateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInjunctions",
                columns: table => new
                {
                    VehicleInjunctionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InjunctionStatus = table.Column<int>(type: "int", nullable: true),
                    InjunctionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLetterReceptionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsInjunctionApproved = table.Column<bool>(type: "bit", nullable: false),
                    InjunctionApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLiftedReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InjunctionLiftedReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedReceivedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionDuration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftingRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InjunctionLiftedApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInjunctionLiftedApprovedBy = table.Column<bool>(type: "bit", nullable: false),
                    Appendix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: false),
                    VehicleInjunctionReasonId = table.Column<int>(type: "int", nullable: true),
                    VehicleRegistrationId = table.Column<int>(type: "int", nullable: true),
                    ThirdPartyRegistrationId = table.Column<int>(type: "int", nullable: true),
                    MajorId = table.Column<int>(type: "int", nullable: true),
                    PlateNumberIssuanceId = table.Column<int>(type: "int", nullable: true),
                    VehiclePlateCategoryId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleInjunctions", x => x.VehicleInjunctionId);
                    table.ForeignKey(
                        name: "FK_VehicleInjunctions_ThridPartyRegistrations_ThirdPartyRegistrationId",
                        column: x => x.ThirdPartyRegistrationId,
                        principalTable: "ThridPartyRegistrations",
                        principalColumn: "ThirdPartyRegistrationId");
                    table.ForeignKey(
                        name: "FK_VehicleInjunctions_VehicleInjunctionReasons_VehicleInjunctionReasonId",
                        column: x => x.VehicleInjunctionReasonId,
                        principalTable: "VehicleInjunctionReasons",
                        principalColumn: "VehicleInjunctionReasonId");
                    table.ForeignKey(
                        name: "FK_VehicleInjunctions_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                        column: x => x.VehicleOwnershipCertificateId,
                        principalTable: "VehicleOwnershipCertificate",
                        principalColumn: "VehicleOwnershipCertificateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePriceEstimations",
                columns: table => new
                {
                    VehiclePriceEstimationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoadSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoadAmount = table.Column<int>(type: "int", nullable: false),
                    CustomDutyPaymentOrderPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SGS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstimationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceOffered = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InitialPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SellingEstimatedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastEstimationPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReportType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsResultIGiven = table.Column<bool>(type: "bit", nullable: false),
                    LetterNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehiclePriceEstimationReasonId = table.Column<int>(type: "int", nullable: false),
                    InflationAdjustmentId = table.Column<int>(type: "int", nullable: false),
                    DepreciationAdjustmentId = table.Column<int>(type: "int", nullable: false),
                    CountryMadeId = table.Column<int>(type: "int", nullable: false),
                    CompanyMadeId = table.Column<int>(type: "int", nullable: false),
                    VehicleOwnershipCertificateId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclePriceEstimations", x => x.VehiclePriceEstimationId);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimations_CompanyMade_CompanyMadeId",
                        column: x => x.CompanyMadeId,
                        principalTable: "CompanyMade",
                        principalColumn: "CompanyMadeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimations_CountryMade_CountryMadeId",
                        column: x => x.CountryMadeId,
                        principalTable: "CountryMade",
                        principalColumn: "CountryMadeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimations_DepreciationAdjustments_DepreciationAdjustmentId",
                        column: x => x.DepreciationAdjustmentId,
                        principalTable: "DepreciationAdjustments",
                        principalColumn: "DepreciationAdjustmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimations_InflationAdjustments_InflationAdjustmentId",
                        column: x => x.InflationAdjustmentId,
                        principalTable: "InflationAdjustments",
                        principalColumn: "InflationAdjustmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimations_VehicleOwnershipCertificate_VehicleOwnershipCertificateId",
                        column: x => x.VehicleOwnershipCertificateId,
                        principalTable: "VehicleOwnershipCertificate",
                        principalColumn: "VehicleOwnershipCertificateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleOwnershipTransfer",
                columns: table => new
                {
                    VehicleOwnershipTransferId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehiclePriceEstimationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleOwnershipTransfer", x => x.VehicleOwnershipTransferId);
                    table.ForeignKey(
                        name: "FK_VehicleOwnershipTransfer_VehiclePriceEstimations_VehiclePriceEstimationId",
                        column: x => x.VehiclePriceEstimationId,
                        principalTable: "VehiclePriceEstimations",
                        principalColumn: "VehiclePriceEstimationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePriceEstimationReasons",
                columns: table => new
                {
                    VehiclePriceEstimationReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PriceEstimationReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LocalLanguageDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehiclePriceEstimationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclePriceEstimationReasons", x => x.VehiclePriceEstimationReasonId);
                    table.ForeignKey(
                        name: "FK_VehiclePriceEstimationReasons_VehiclePriceEstimations_VehiclePriceEstimationId",
                        column: x => x.VehiclePriceEstimationId,
                        principalTable: "VehiclePriceEstimations",
                        principalColumn: "VehiclePriceEstimationId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applicant_LicenseLevelId",
                table: "Applicant",
                column: "LicenseLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicant_TrainingCenterId",
                table: "Applicant",
                column: "TrainingCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantDocuments_ApplicantId",
                table: "ApplicantDocuments",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantExamSchedules_ApplicantId",
                table: "ApplicantExamSchedules",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantExamSchedules_ExamScheduleId",
                table: "ApplicantExamSchedules",
                column: "ExamScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Choice_QuestionId",
                table: "Choice",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMade_ServiceTypeId",
                table: "CompanyMade",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DutyFreeVehicleServices_VehicleOwnershipCertificateId",
                table: "DutyFreeVehicleServices",
                column: "VehicleOwnershipCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ApplicantExamScheduleId",
                table: "Exam",
                column: "ApplicantExamScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamDetail_ExamId",
                table: "ExamDetail",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamDetail_QuestionId",
                table: "ExamDetail",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSchedules_ExamShiftId",
                table: "ExamSchedules",
                column: "ExamShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSettingCategories_QuestionCategoryId",
                table: "ExamSettingCategories",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAttachments_VehicleRegistrationId",
                table: "FileAttachments",
                column: "VehicleRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentDocuments_IncidentId",
                table: "IncidentDocuments",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionCheckLists_VehicleInspectionId",
                table: "InspectionCheckLists",
                column: "VehicleInspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_CountryId",
                table: "InspectorRegistrations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_KebeleId",
                table: "InspectorRegistrations",
                column: "KebeleId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_RegionId",
                table: "InspectorRegistrations",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_VehicleInspectionId",
                table: "InspectorRegistrations",
                column: "VehicleInspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_WeredaId",
                table: "InspectorRegistrations",
                column: "WeredaId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorRegistrations_ZoneId",
                table: "InspectorRegistrations",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_CountryId",
                table: "InspectorTechnicianRegistrations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorTechnicianRegistrations_InspectionInstitutionRegistrationId",
                table: "InspectorTechnicianRegistrations",
                column: "InspectionInstitutionRegistrationId");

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

            migrationBuilder.CreateIndex(
                name: "IX_LetterServices_LetterTemplatesId",
                table: "LetterServices",
                column: "LetterTemplatesId");

            migrationBuilder.CreateIndex(
                name: "IX_LetterServices_VehicleOwnershipCertificateId",
                table: "LetterServices",
                column: "VehicleOwnershipCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_LetterTemplates_LetterRequestingRegistrationId",
                table: "LetterTemplates",
                column: "LetterRequestingRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_License_ApplicantId",
                table: "License",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_License_LicenseLevelId",
                table: "License",
                column: "LicenseLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_License_LicenseTypeId",
                table: "License",
                column: "LicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_ApplicantId",
                table: "Notification",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_CountryId",
                table: "Owners",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_KebeleId",
                table: "Owners",
                column: "KebeleId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_RegionId",
                table: "Owners",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_WeredaId",
                table: "Owners",
                column: "WeredaId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_ZoneId",
                table: "Owners",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Penalty_IncidentId",
                table: "Penalty",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_PlateNumberIssuances_MajorId",
                table: "PlateNumberIssuances",
                column: "MajorId");

            migrationBuilder.CreateIndex(
                name: "IX_PlateNumberIssuances_PlateSizeId",
                table: "PlateNumberIssuances",
                column: "PlateSizeId");

            migrationBuilder.CreateIndex(
                name: "IX_PlateNumberIssuances_VehiclePlateCategoryId",
                table: "PlateNumberIssuances",
                column: "VehiclePlateCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PlateNumberReturn_PlateNumberIssuanceId",
                table: "PlateNumberReturn",
                column: "PlateNumberIssuanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Question_QuestionCategoryId",
                table: "Question",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_VehicleTypeId",
                table: "ServiceTypes",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThridPartyRegistrations_ThirdPartyCategoryId",
                table: "ThridPartyRegistrations",
                column: "ThirdPartyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInjunctions_ThirdPartyRegistrationId",
                table: "VehicleInjunctions",
                column: "ThirdPartyRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInjunctions_VehicleInjunctionReasonId",
                table: "VehicleInjunctions",
                column: "VehicleInjunctionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInjunctions_VehicleOwnershipCertificateId",
                table: "VehicleInjunctions",
                column: "VehicleOwnershipCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_CompanyMadeId",
                table: "VehicleInspection",
                column: "CompanyMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_CountryMadeId",
                table: "VehicleInspection",
                column: "CountryMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_MajorId",
                table: "VehicleInspection",
                column: "MajorId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_PlateNumberIssuanceId",
                table: "VehicleInspection",
                column: "PlateNumberIssuanceId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_ServiceTypeId",
                table: "VehicleInspection",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_VehicleModelId",
                table: "VehicleInspection",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_VehicleRegistrationId",
                table: "VehicleInspection",
                column: "VehicleRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspection_VehicleTypeId",
                table: "VehicleInspection",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionReason_VehicleInspectionId",
                table: "VehicleInspectionReason",
                column: "VehicleInspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipCertificate_VehicleRegistrationId",
                table: "VehicleOwnershipCertificate",
                column: "VehicleRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnershipTransfer_VehiclePriceEstimationId",
                table: "VehicleOwnershipTransfer",
                column: "VehiclePriceEstimationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePriceEstimationReasons_VehiclePriceEstimationId",
                table: "VehiclePriceEstimationReasons",
                column: "VehiclePriceEstimationId");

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
                name: "IX_VehicleRegistration_CompanyMadeId",
                table: "VehicleRegistration",
                column: "CompanyMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRegistration_CountryMadeId",
                table: "VehicleRegistration",
                column: "CountryMadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRegistration_MajorId",
                table: "VehicleRegistration",
                column: "MajorId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRegistration_ServiceTypeId",
                table: "VehicleRegistration",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRegistration_VehicleModelId",
                table: "VehicleRegistration",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRegistration_VehiclePlateCategoryId",
                table: "VehicleRegistration",
                column: "VehiclePlateCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleType_VehiclePlateCategoryId",
                table: "VehicleType",
                column: "VehiclePlateCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccidentCauses");

            migrationBuilder.DropTable(
                name: "AccidentType");

            migrationBuilder.DropTable(
                name: "AnnualInspection");

            migrationBuilder.DropTable(
                name: "ApplicantDocuments");

            migrationBuilder.DropTable(
                name: "Choice");

            migrationBuilder.DropTable(
                name: "DutyFreeVehicleServices");

            migrationBuilder.DropTable(
                name: "ExamDetail");

            migrationBuilder.DropTable(
                name: "ExamSettingCategories");

            migrationBuilder.DropTable(
                name: "ExamSettings");

            migrationBuilder.DropTable(
                name: "FileAttachments");

            migrationBuilder.DropTable(
                name: "IncidentDocuments");

            migrationBuilder.DropTable(
                name: "InspectionCheckLists");

            migrationBuilder.DropTable(
                name: "InspectorRegistrations");

            migrationBuilder.DropTable(
                name: "InspectorTechnicianRegistrations");

            migrationBuilder.DropTable(
                name: "LetterHeader");

            migrationBuilder.DropTable(
                name: "LetterServices");

            migrationBuilder.DropTable(
                name: "LetterType");

            migrationBuilder.DropTable(
                name: "License");

            migrationBuilder.DropTable(
                name: "Minor");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropTable(
                name: "PaymentOrder");

            migrationBuilder.DropTable(
                name: "PaymentOrderType");

            migrationBuilder.DropTable(
                name: "Penalty");

            migrationBuilder.DropTable(
                name: "PlateNumberReturn");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "VehicleInjunctions");

            migrationBuilder.DropTable(
                name: "VehicleInspectionReason");

            migrationBuilder.DropTable(
                name: "VehicleOwnershipTransfer");

            migrationBuilder.DropTable(
                name: "VehiclePriceEstimationReasons");

            migrationBuilder.DropTable(
                name: "WantedDrivers");

            migrationBuilder.DropTable(
                name: "WantedVehicles");

            migrationBuilder.DropTable(
                name: "Exam");

            migrationBuilder.DropTable(
                name: "Question");

            migrationBuilder.DropTable(
                name: "InspectionInstitution");

            migrationBuilder.DropTable(
                name: "LetterTemplates");

            migrationBuilder.DropTable(
                name: "LicenseTypes");

            migrationBuilder.DropTable(
                name: "Country");

            migrationBuilder.DropTable(
                name: "Kebele");

            migrationBuilder.DropTable(
                name: "Region");

            migrationBuilder.DropTable(
                name: "Wereda");

            migrationBuilder.DropTable(
                name: "Zone");

            migrationBuilder.DropTable(
                name: "Incident");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "ThridPartyRegistrations");

            migrationBuilder.DropTable(
                name: "VehicleInjunctionReasons");

            migrationBuilder.DropTable(
                name: "VehicleInspection");

            migrationBuilder.DropTable(
                name: "VehiclePriceEstimations");

            migrationBuilder.DropTable(
                name: "ApplicantExamSchedules");

            migrationBuilder.DropTable(
                name: "QuestionCategories");

            migrationBuilder.DropTable(
                name: "LetterRequestingRegistration");

            migrationBuilder.DropTable(
                name: "ThirdPartyCategories");

            migrationBuilder.DropTable(
                name: "PlateNumberIssuances");

            migrationBuilder.DropTable(
                name: "DepreciationAdjustments");

            migrationBuilder.DropTable(
                name: "InflationAdjustments");

            migrationBuilder.DropTable(
                name: "VehicleOwnershipCertificate");

            migrationBuilder.DropTable(
                name: "Applicant");

            migrationBuilder.DropTable(
                name: "ExamSchedules");

            migrationBuilder.DropTable(
                name: "PlateSizes");

            migrationBuilder.DropTable(
                name: "VehicleRegistration");

            migrationBuilder.DropTable(
                name: "LicenseLevels");

            migrationBuilder.DropTable(
                name: "TrainingCenter");

            migrationBuilder.DropTable(
                name: "ExamShifts");

            migrationBuilder.DropTable(
                name: "CompanyMade");

            migrationBuilder.DropTable(
                name: "CountryMade");

            migrationBuilder.DropTable(
                name: "Major");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropTable(
                name: "VehicleType");

            migrationBuilder.DropTable(
                name: "VehiclePlateCategory");
        }
    }
}
