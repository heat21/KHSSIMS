using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Dtos.ReportDtos.LicenseReports;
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
    public class LicenseRenewalRepController : ControllerBase
    {
        private readonly ILicenseRenewalService _licenseRenewalService;
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;

        public LicenseRenewalRepController(
            ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ILicenseRenewalService licenseRenewalService)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licenseRenewalService = licenseRenewalService;
        }

        [HttpPost("license-renewal-report")]
        public async Task<IActionResult> GetPaymentReport(LicenseRenewalRepParam parameterDto)
        {
            if (parameterDto == null)
            {
                return BadRequest("Invalid request parameters.");
            }

            // Fetch all license renewals
            var allLicenseRenewals = await _licenseRenewalService.GetList();

            // Filter license renewals based on the provided parameters
            var filteredLicenseRenewals = allLicenseRenewals
                .Where(p =>
                    // Date range filtering
                    (!parameterDto.FromDate.HasValue || p.CreatedDate.Date >= parameterDto.FromDate.Value.Date) &&
                    (!parameterDto.UpDate.HasValue || p.CreatedDate.Date <= parameterDto.UpDate.Value.Date) &&

                    // Reason filtering
                    (parameterDto.Reason == null || p.Reason == parameterDto.Reason) &&

                    // Username filtering
                    (parameterDto.UserName == null || string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&

                    // License type filtering
                    (parameterDto.LicenseTypeId == null || parameterDto.LicenseTypeId == 0 || p.LicenseTypeId == parameterDto.LicenseTypeId)
                )
                .OrderBy(p => p.LicenseRenewalId)
                .ToList();

            if (!filteredLicenseRenewals.Any())
            {
                return BadRequest("No licenses found for the specified criteria.");
            }

            // Fetch additional data
            var licenseTypes = await _licenseTypeService.GetList();
            var licenses = await _licenseService.GetList();

            // Map to report model
            var licenseReportList = filteredLicenseRenewals.Select(license =>
            {
                var relatedLicense = licenses.FirstOrDefault(l => l.LicenseId == license.LicenseId);
                var fullName = relatedLicense != null
                    ? $"{relatedLicense.FirstName} {relatedLicense.MiddleName} {relatedLicense.LastName}"
                    : "N/A";

                var licenseTypeId = relatedLicense?.LicenseTypeId ?? 0;
                var licenseTypeName = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == licenseTypeId)?.Name ?? "N/A";

                return new LicenseRenewalReadModel
                {
                    CreatedBy = license.CreatedBy,
                    FullName = fullName,
                    LicenseType = licenseTypeName,
                    CreatedDate = license.CreatedDate,
                    LicenseId = license.LicenseId,
                    Reason = license.Reason
                };
            }).ToList();

            // Generate PDF
            var pdfDocument = GenerateReportPdf(licenseReportList, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();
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
		private static IDocument GenerateReportPdf(List<LicenseRenewalReadModel> licenseReadModels, LicenseRenewalRepParam request)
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
                        content.Item().Text($"Total Number of Renewals: {totalCount}").FontSize(14).Bold();


                        content.Item().PaddingVertical(10).Text("Licenses Renewed by Created By and Created Date Details").FontSize(14).Bold();
						content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
						content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
						content.Item().Text($"To: {ToEthiopianDate(request.UpDate)}").FontSize(12);

						content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("#").FontSize(10).Bold();
                                header.Cell().Text("License ID").FontSize(10).Bold();
                                header.Cell().Text("Full Name").FontSize(10).Bold();
                                header.Cell().Text("License Type").FontSize(10).Bold();
                                header.Cell().Text("Created By").FontSize(10).Bold();
                                header.Cell().Text("Created Date").FontSize(10).Bold();
                                header.Cell().Text("Reason").FontSize(10).Bold();
                            });

                            int rowNumber = 1;
                            foreach (var vehicle in licenseReadModels)
                            {
                                table.Cell().Text(rowNumber.ToString()).FontSize(10);
                                table.Cell().Text(vehicle.LicenseId.ToString()).FontSize(10);
                                table.Cell().Text(vehicle.FullName ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.LicenseType ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.CreatedBy ?? "N/A").FontSize(10);
								table.Cell().Text(ToEthiopianDate(vehicle.CreatedDate));
								table.Cell().Text(vehicle.Reason).FontSize(7);
                                rowNumber++;
                            }
                        });
                    });
                });
            });
        }
    }
}