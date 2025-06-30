using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.LMSServices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/reports")]
    [ApiController]
    public class AllLicenseReportController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicensePrintLogService _licensePrintLogService;
        private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger

        public AllLicenseReportController(
            ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ILicensePrintLogService licensePrintLogService,
            ILogger<ApplicantDocumentController> logger)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licensePrintLogService = licensePrintLogService;
            _logger = logger;
        }

        [HttpPost("all-license-report")]
        public async Task<IActionResult> GetPlateReport(AllLicenseRepParam parameterDto)
        {
            

            // Fetch all license records asynchronously
            var allLicenses = await _licenseService.GetList();

            // Log the FullName for debugging
            foreach (var license in allLicenses)
            {
                _logger.LogInformation($"License ID: {license.LicenseId}");
            }

            var licenseTypes = await _licenseTypeService.GetList();

            var filteredLicenses = allLicenses
                 // Use parallel processing for filtering (if the dataset is large)
                .Where(p =>
                   // If FromDate is provided, filter; otherwise, return all
                   (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
      ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
      : parameterDto.FromDate.HasValue
          ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
          : parameterDto.UpDate.HasValue
              ? p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
              : true
  ) &&
                       (parameterDto.Gender == null || p.Gender == parameterDto.Gender) && // Filter by gender or include all
                                                                                           // If UserName is provided, filter; otherwise, return all
                    (string.IsNullOrEmpty(parameterDto.UserName) ||
                     string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&

                    // If LicenseTypeId is provided (not 0), filter; otherwise, return all
                    (!parameterDto.LicenseTypeId.HasValue || parameterDto.LicenseTypeId == 0 || p.LicenseTypeId == parameterDto.LicenseTypeId)
                )
                .OrderBy(p => p.LicenseId)
                .ToList();

            // Handle empty results
            if (!filteredLicenses.Any())
            {
                filteredLicenses = new List<LicenseDto>();
            }

            // Prepare the list of filtered licenses
            List<AllLicenseReadModel> list = new();
            foreach (var license in filteredLicenses)
            {
                var licenseTypeName = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == license.LicenseTypeId)?.Name ?? "N/A";

                var licenseReadModel = new AllLicenseReadModel
                {
                    CreatedBy = license.CreatedBy,
                    LicenseId = license.LicenseId,
                    LicenseTypeId = license.LicenseTypeId,
                    LicenseType = licenseTypeName,
                    //FullName = license.FullName, // Commented out as requested
                    CreatedDate = license.CreatedDate,
                    //RegistrationType = license.RegistrationType
                };
                list.Add(licenseReadModel);
            }

            // Generate the PDF report asynchronously
            var pdfDocument =  GenerateReportPdf(list, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            // Return the PDF as a file response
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
		private static IDocument GenerateReportPdf(List<AllLicenseReadModel> licenseReadModels, AllLicenseRepParam request)
        {
           
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    // Header Section
                    page.Header()
                        .AlignCenter()
                        .Text("All License Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Red.Lighten4);

                    page.Content().Column(content =>
                    {
                        // Report details
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {request.FromDate:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"To: {request.UpDate:yyyy-MM-dd}").FontSize(12);
						content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
						content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
						content.Item().Text($"To: {ToEthiopianDate(request.UpDate)}").FontSize(12);
						content.Item().PaddingVertical(10).Text("Registered Licenses by Printed On Details").FontSize(14).Bold();

                        // Table Section
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Role Number
                                columns.RelativeColumn(2); // License ID
                               // columns.RelativeColumn(2); // Full Name (commented out)
                                columns.RelativeColumn(2); // License Type
                                columns.RelativeColumn(2); // Created By
                                columns.RelativeColumn(2); // Created Date
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("#").FontSize(10).Bold(); // Role Number Header
                                header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("License ID").FontSize(10).Bold();
                                //header.Cell().Text("Full Name").FontSize(10).Bold(); // Commented out
                                header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("License Type").FontSize(10).Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Created By").FontSize(10).Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Created Date").FontSize(10).Bold();
                            });
                            int roleNumber = 1;
                            // Table Rows
                            foreach (var license in licenseReadModels )
                            {
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(roleNumber.ToString()).FontSize(10);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.LicenseId?.ToString() ?? "N/A").FontSize(10);
                                //table.Cell().Text(license.FullName ?? "---").FontSize(10); // Commented out
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.LicenseType ?? "N/A").FontSize(10);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(license.CreatedBy ?? "N/A").FontSize(10);
								table.Cell().Border(1).Padding(5).AlignCenter().Text(ToEthiopianDate(license.CreatedDate));
								roleNumber++;
                            }
                        });
                    });

                    // Footer Section
                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated by License Management System ").FontSize(10);
                            text.CurrentPageNumber().FontSize(10);
                            text.Span(" / ");
                            text.TotalPages().FontSize(10);
                        });
                });
            });
        }
    }

    public class AllLicenseRepParam
    {
        public DateTime? FromDate { get; set; }
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int? FromYear { get; set; }
        public int? LicenseTypeId { get; set; }
        public string? UserName { get; set; }
        public Gender? Gender { get; set; }
    }

    public class AllLicenseReadModel
    {
        public string? CreatedBy { get; set; }
        public int? LicenseId { get; set; }
        public int? LicenseTypeId { get; set; }
        public string? LicenseType { get; set; }
        public string? FullName { get; set; } // Commented out as requested
        public DateTime? CreatedDate { get; set; }
        
    }
}