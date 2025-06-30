using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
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
    public class LicenseInjunctionReportController : ControllerBase
    {
        private readonly ILicenseInjunctionService _licenseInjunctionService;
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;

        public LicenseInjunctionReportController(
            ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ILicenseInjunctionService licenseInjunctionService)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licenseInjunctionService = licenseInjunctionService;
        }

        [HttpPost("license-injunction-report")]
        public async Task<IActionResult> GetPaymentReport(LicenseInjunctionParamRep parameterDto)
        {
            // Validate input
            if (parameterDto == null)
            {
                return BadRequest("Invalid request parameters.");
            }

            // Fetch all license injunctions
            var allLicenseInjunctions = await _licenseInjunctionService.GetList();

            // Apply filters based on nullable parameters
            var filteredLicenseInjunctions = allLicenseInjunctions
                .Where(p =>
                   // Filter by FromDate (if provided)
                   (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
      ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
      : parameterDto.FromDate.HasValue
          ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
          : parameterDto.UpDate.HasValue
              ? p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
              : true
  ) &&
                                         // Filter by gender or include all
                             (parameterDto.InjunctionStatus == null || p.InjunctionStatus == parameterDto.InjunctionStatus) &&
                    // Filter by UserName (if provided)
                    (string.IsNullOrEmpty(parameterDto.UserName) ||
                     string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&

                    // Filter by LicenseTypeId (if provided and not 0)
                    (!parameterDto.LicenseTypeId.HasValue || parameterDto.LicenseTypeId == 0
                        ))
                .OrderBy(p => p.LicenseInjunctionId)
                .ToList();

            // Check if any records match the criteria
            if (!filteredLicenseInjunctions.Any())
            {
                return BadRequest("No licenses found for the specified criteria.");
            }

            // Fetch additional data for mapping
            var licenseTypes = await _licenseTypeService.GetList();
            var licenses = await _licenseService.GetList();

            // Map data to the report model
            var licenseReportList = filteredLicenseInjunctions.Select(license =>
            {
                var relatedLicense = licenses.FirstOrDefault(l => l.LicenseId == license.LicenseId);
                var fullName = relatedLicense != null
                    ? $"{relatedLicense.FirstName} {relatedLicense.MiddleName} {relatedLicense.LastName}"
                    : "N/A";

                var licenseTypeId = relatedLicense?.LicenseTypeId ?? 0;
                var licenseTypeName = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == licenseTypeId)?.Name ?? "N/A";

                return new LicenseInjunctionReadModel
                {
                    CreatedBy = license.CreatedBy,
                    FullName = fullName,
                    LicenseType = licenseTypeName,
                    CreatedDate = license.CreatedDate,
                    LicenseId = license.LicenseId
                };
            }).ToList();

            // Generate PDF report
            var pdfDocument = GenerateReportPdf(licenseReportList, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            // Return the PDF file
            return File(pdfStream, "application/pdf", "LicenseReport.pdf");
        }
		private static string ToEthiopianDate(DateTime? gregorianDate)
		{
			if (!gregorianDate.HasValue)
				return " "; // Placeholder for null dates
			return XAPI.EthiopicDateTime.GetEthiopicDate(gregorianDate.Value.Day, gregorianDate.Value.Month, gregorianDate.Value.Year);
		}
		private static string GetDateRangeText(DateTime? fromDate, DateTime? upToDate)
		{
			if (fromDate.HasValue && upToDate.HasValue)
			{
				return $"From {ToEthiopianDate(fromDate)} to {ToEthiopianDate(upToDate)}";
			}
			else if (fromDate.HasValue)
			{
				return $"From {ToEthiopianDate(fromDate)}";
			}
			else if (upToDate.HasValue)
			{
				return $"Up to {ToEthiopianDate(upToDate)}";
			}
			else
			{
				return "All Dates";
			}
		}
		private static IDocument GenerateReportPdf(List<LicenseInjunctionReadModel> licenseReadModels, LicenseInjunctionParamRep request)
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
                        .Text("License Injunction Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Red.Lighten4);

                    page.Content().Column(content =>
                    {
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {request.FromDate:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"To: {request.UpDate:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"Total Number of Injunctions: {totalCount}").FontSize(14).Bold();

                        content.Item().PaddingVertical(10).Text("Injunction Details").FontSize(14).Bold();

						content.Item().PaddingVertical(10).Text("Licenses Injuncted by Created By and Created Date Details").FontSize(14).Bold();
						content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
						content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
						content.Item().Text($"To: {ToEthiopianDate(request.UpDate)}").FontSize(12);

						content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
							{
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("#").FontSize(10).Bold();
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("License ID").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Full Name").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("License Type").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Created By").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Created Date").FontSize(10).Bold();
                            });
							int rowNumber = 1;
							foreach (var license in licenseReadModels)
                            {
								table.Cell().Border(1).Padding(5).AlignCenter().Text(rowNumber.ToString()).FontSize(10);
								table.Cell().Border(1).Padding(5).AlignCenter().Text(license.LicenseId.ToString()).FontSize(10);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.FullName ?? "N/A").FontSize(10);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.LicenseType ?? "N/A").FontSize(10);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.CreatedBy ?? "N/A").FontSize(10);
								table.Cell().Border(1).Padding(5).AlignCenter().Text(ToEthiopianDate(license.CreatedDate));
								rowNumber++;
							}
                        });
                    });
                });
            });
        }
    }
}
