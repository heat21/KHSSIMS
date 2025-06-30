using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [Route("api/reports")]
    [ApiController]
    public class LicenseReportByLevelController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private static readonly object TableBorder;

        public LicenseReportByLevelController(
            ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ILicenseLevelService licenseLevelService)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licenseLevelService = licenseLevelService;
        }

        [HttpGet("generate-license-report")]
        public async Task<IActionResult> GenerateLicenseReport()
        {
            // Fetch all licenses
            var licenses = await _licenseService.GetList();

            // Fetch all license types and levels
            var licenseTypes = await _licenseTypeService.GetList();
            var licenseLevels = await _licenseLevelService.GetList();

            // Classify licenses by Type and Level (handle nullable LicenseLevelId)
            var classifiedLicenses = licenses
                .GroupBy(l => new { l.LicenseTypeId, l.LicenseLevelId })
                .Select(g => new LicenseClassificationModel
                {
                    Type = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == g.Key.LicenseTypeId)?.Name ?? "N/A", // Get Type Name
                    Level = g.Key.LicenseLevelId.HasValue
                        ? licenseLevels.FirstOrDefault(ll => ll.LicenseLevelId == g.Key.LicenseLevelId)?.Name ?? "N/A" // Get Level Name
                        : "N/A", // Handle null Level
                    Count = g.Count()
                }).ToList();

            // Generate PDF
            var pdfDocument = GenerateReportPdf(classifiedLicenses);

            // Return PDF as a file
            var pdfStream = pdfDocument.GeneratePdf();
            return File(pdfStream, "application/pdf", "LicenseClassificationReport.pdf");
        }

        private static Document GenerateReportPdf(List<LicenseClassificationModel> classifiedLicenses)
        {
            var totalCount = classifiedLicenses.Count;
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    // Header
                    page.Header()
                        .AlignCenter()
                        .Text("License Classification Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Blue.Medium);

                    // Unique license levels
                    var uniqueLevels = classifiedLicenses
                        .Select(l => l.Level)
                        .Distinct()
                        .OrderBy(l => l)
                        .ToList();

                    // Unique license types
                    var uniqueLicenseTypes = classifiedLicenses
                        .Select(l => l.Type)
                        .Distinct()
                        .OrderBy(t => t)
                        .ToList();

                    // Content Section
                    page.Content().Column(content =>
                    {
                        content.Item().PaddingBottom(10)
                            .Text("Classification of Licenses by Type and Level")
                            .FontSize(14)
                            .Bold();
                        content.Item().Text($"Total Number of Total licese types isuued : {totalCount}").FontSize(14).Bold();
                        // Loop through each license type and generate a section
                        foreach (var licenseType in uniqueLicenseTypes)
                        {
                            content.Item().PaddingTop(15)
                                .Text(licenseType) // License Type Heading
                                .FontSize(14)
                                .Bold()
                                .FontColor(Colors.Blue.Medium);

                            content.Item().Table(table =>
                            {
                                // Define table columns
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Type column
                                    foreach (var _ in uniqueLevels)
                                    {
                                        columns.RelativeColumn(2); // Dynamic level columns
                                    }
                                    columns.RelativeColumn(2); // Total column
                                });

                                // Table Header
                                table.Header(header =>
                                {
                                    header.Cell().Border(1).BorderColor(Colors.Black)
                                        .Text("Level").FontSize(10).Bold();

                                    foreach (var level in uniqueLevels)
                                    {
                                        header.Cell().Border(1).BorderColor(Colors.Black)
                                            .Text(level).FontSize(10).Bold();
                                    }

                                    header.Cell().Border(1).BorderColor(Colors.Black)
                                        .Text("Total").FontSize(10).Bold();
                                });

                                // Filter data for this license type
                                var licenseData = classifiedLicenses.Where(l => l.Type == licenseType).ToList();

                                // Table Body - License classification data
                                foreach (var level in uniqueLevels)
                                {
                                    table.Cell().Border(1).BorderColor(Colors.Black)
                                        .Text(level).FontSize(10).Bold(); // License Level Column

                                    foreach (var subLevel in uniqueLevels)
                                    {
                                        var count = licenseData.FirstOrDefault(l => l.Level == subLevel)?.Count ?? 0;
                                        table.Cell().Border(1).BorderColor(Colors.Black)
                                            .Text(count.ToString()).FontSize(10);
                                    }

                                    var totalForLevel = licenseData.Where(l => l.Level == level).Sum(l => l.Count);
                                    table.Cell().Border(1).BorderColor(Colors.Black)
                                        .Text(totalForLevel.ToString()).FontSize(10).Bold();
                                }
                            });
                        }
                    });

                    // Footer with page number
                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Page ").FontSize(10);
                            text.CurrentPageNumber().FontSize(10);
                        });
                });
            });
        }



    }

    // Define a strongly-typed model for classified licenses
    public class LicenseClassificationModel
    {
        public string Type { get; set; } // LicenseType Name
        public string Level { get; set; } // LicenseLevel Name (or "N/A" for null)
        public int Count { get; set; } // Count of licenses
    }
}