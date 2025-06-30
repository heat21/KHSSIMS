using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.Settings;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/reports")]
    [ApiController]
    public class AllLicenseReportCreateDateController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicensePrintLogService _licensePrintLogService;

        public AllLicenseReportCreateDateController(ILicenseService licenseService, ILicenseTypeService licenseTypeService, ILicensePrintLogService licensePrintLogService)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licensePrintLogService = licensePrintLogService;
        }
        [HttpPost("license-report")]
        public async Task<IActionResult> GetPaymentReport(NewLicenseRepParam parameterDto)
        {
            var allLicenses = await _licenseService.GetList();
            var allPrintLogs = await _licensePrintLogService.GetList();

            if (allLicenses == null || !allLicenses.Any() || allPrintLogs == null || !allPrintLogs.Any())
            {
                return BadRequest("No license or print log data found.");
            }

            var joinedData = allLicenses
                .Join(allPrintLogs,
                      license => license.LicenseId,
                      printLog => printLog.LicenseId,
                      (license, printLog) => new
                      {
                          License = license,
                          PrintOn = printLog.PrintedOn
                      })
                .ToList();

            Console.WriteLine($"Total records in joinedData: {joinedData.Count}");

            if (!joinedData.Any())
            {
                return BadRequest("Joined data is empty.");
            }

            // Ensure separate list

                Console.WriteLine($"Applying filters: {parameterDto.FromDate}, {parameterDto.UpDate}, {parameterDto.UserName}, {parameterDto.RegistrationType}, {parameterDto.LicenseTypeId}");

                var isFilteringApplied = parameterDto.FromDate.HasValue ||
                         parameterDto.UpDate.HasValue ||
                         !string.IsNullOrEmpty(parameterDto.UserName) ||
                         parameterDto.RegistrationType != null ||
                         parameterDto.LicenseTypeId != 0;

                var filteredData = isFilteringApplied
                    ? joinedData
                        .Where(p =>
                            (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
      ? p.PrintOn.Date >= parameterDto.FromDate.Value.Date && p.PrintOn.Date <= parameterDto.UpDate.Value.Date
      : parameterDto.FromDate.HasValue
          ? p.PrintOn.Date == parameterDto.FromDate.Value.Date
          : parameterDto.UpDate.HasValue
              ? p.PrintOn.Date <= parameterDto.UpDate.Value.Date
              : true
  ) &&
                            (parameterDto.RegistrationType == null || p.License.RegistrationType == parameterDto.RegistrationType) &&
                            (string.IsNullOrEmpty(parameterDto.UserName) ||
                             string.Equals(p.License.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&
                            (parameterDto.LicenseTypeId != 0 || p.License.LicenseTypeId == parameterDto.LicenseTypeId))
                        .OrderBy(p => p.License.LicenseId)
                        .ToList()
                    : joinedData.ToList(); // ✅ Ensure all records are assigned when no filters

                Console.WriteLine($"Total records in filteredData (after filtering): {filteredData.Count}");

            if (!filteredData.Any())
            {
                return BadRequest("No licenses found for the specified criteria.");
            }

            var licenseTypes = await _licenseTypeService.GetList();

            var licenseReportList = filteredData.Select(data => new NewLicenseReadModel
            {
                CreatedBy = data.License.CreatedBy,
                FullName = $"{data.License.FirstName} {data.License.MiddleName} {data.License.LastName}",
                LicenseType = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == data.License.LicenseTypeId)?.Name ?? "N/A",
                CreatedDate = data.License.CreatedDate,
                PrintOn = data.PrintOn,
                LicenseId = data.License.LicenseId,
                RegistrationType = data.License.RegistrationType
            }).ToList();

            var pdfDocument = GenerateReportPdf(licenseReportList, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", "LicenseReport.pdf");
        }

        public class LicensePrintDto
        {
            public LicenseDto License { get; set; }
            public DateTime PrintOn { get; set; }
        }
        private static IDocument GenerateReportPdf(List<NewLicenseReadModel> licenseReadModels, NewLicenseRepParam request)
        {
            var totalCount = licenseReadModels.Count;
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    page.Header()
                        .AlignCenter()
                        .Text("License Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Red.Lighten4);

                    page.Content().Column(content =>
                    {
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {request.FromDate:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"To: {request.UpDate:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"Total Number of Issued Licenses: {totalCount}").FontSize(14).Bold();

                        content.Item().PaddingVertical(10).Text("Registered Licenses by Printed On Details").FontSize(14).Bold();
                        content.Item().PaddingVertical(10).Text($"Registration Type: {request.RegistrationType}").FontSize(14).Bold();

                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // License ID
                                columns.RelativeColumn(2); // Full Name
                                columns.RelativeColumn(2); // License Type
                                columns.RelativeColumn(2); // Created By
                                columns.RelativeColumn(2); // Print On
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Text("License ID").FontSize(10).Bold();
                                header.Cell().Text("Full Name").FontSize(10).Bold();
                                header.Cell().Text("License Type").FontSize(10).Bold();
                                header.Cell().Text("Created By").FontSize(10).Bold();
                                header.Cell().Text("Print On").FontSize(10).Bold(); // Use Print On instead of Created Date
                            });

                            // Table Rows
                            foreach (var license in licenseReadModels)
                            {
                                table.Cell().Text(license.LicenseId.ToString()).FontSize(10);
                                table.Cell().Text(license.FullName ?? "N/A").FontSize(7);
                                table.Cell().Text(license.LicenseType ?? "N/A").FontSize(7);
                                table.Cell().Text(license.CreatedBy ?? "N/A").FontSize(10);
                                table.Cell().Text(license.PrintOn?.ToString("yyyy-MM-dd") ?? string.Empty).FontSize(7); // Use Print On
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated by Vehicle Management System ").FontSize(10);
                            text.CurrentPageNumber().FontSize(10);
                            text.Span(" / ");
                            text.TotalPages().FontSize(10);
                        });
                });
            });
        }
    }
}