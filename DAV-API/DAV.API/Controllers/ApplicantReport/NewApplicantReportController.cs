using DAV.Application.Dtos.ReportDtos.ApplicantReport;
using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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
    public class NewApplicantReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ITrainingCenterService _trainingCenterService;

        public NewApplicantReportController(IApplicantService applicantService, ILicenseTypeService licenseTypeService, ITrainingCenterService trainingCenterService)
        {
            _applicantService = applicantService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;

        }

        [HttpPost("applicant-report")]
        public async Task<IActionResult> GetPaymentReport(ApplicantReportParamDto? parameterDto)
        {
            var allApplicants = await _applicantService.GetList();

            parameterDto ??= new ApplicantReportParamDto();

            var filteredApplicants = allApplicants
                .Where(p =>
                    (!parameterDto.FromDate.HasValue || p.CreatedDate.Date >= parameterDto.FromDate.Value.Date) &&
                    (!parameterDto.UpDate.HasValue || p.CreatedDate.Date <= parameterDto.UpDate.Value.Date) &&
                    (parameterDto.Gender == null || p.Gender == parameterDto.Gender) &&
                    (string.IsNullOrWhiteSpace(parameterDto.UserName) || string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&
                    (parameterDto.LicenseTypeId == null || parameterDto.LicenseTypeId == 0 || p.LicenseTypeId == parameterDto.LicenseTypeId) &&
                    (parameterDto.TrainingcenterId == null || parameterDto.TrainingcenterId == 0 || p.TrainingCenterId == parameterDto.TrainingcenterId)
                )
                .OrderBy(p => p.ApplicantId)
                .ToList();

            var licenseTypes = await _licenseTypeService.GetList();
            var tc = await _trainingCenterService.GetList();

            var applicantReportList = filteredApplicants.Select(applicant => new ApplicantReportReadDto
            {
                CreatedBy = applicant.CreatedBy,
                FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}",
                LicenseType = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == applicant.LicenseTypeId)?.Name ?? "N/A",
                Trainingceter = tc.FirstOrDefault(lt => lt.TrainingCenterId == applicant.TrainingCenterId)?.TradeName ?? "N/A",
                CreatedDate = applicant.CreatedDate,
                ApplicantId = applicant.ApplicantId,
                Gender = applicant.Gender
            }).ToList();

            var pdfDocument = GenerateReportPdf(applicantReportList, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", "ApplicantReport.pdf");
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
		private static IDocument GenerateReportPdf(List<ApplicantReportReadDto> applicantReadModels, ApplicantReportParamDto request)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    // ... existing page configuration ...

                    page.Content().Column(content =>
                    {
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {(request.FromDate.HasValue ? request.FromDate.Value.ToString("yyyy-MM-dd") : "All")}").FontSize(12);
                        content.Item().Text($"To: {(request.UpDate.HasValue ? request.UpDate.Value.ToString("yyyy-MM-dd") : "All")}").FontSize(12);
						content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
						content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
						content.Item().Text($"To: {ToEthiopianDate(request.UpDate)}").FontSize(12);
						// Table with Borders
						content.Item().Table(table =>
                        {
                            // Table Columns (Fix: Ensure 8 columns to match headers/body)
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);  // Roll Number
                                columns.RelativeColumn(2);  // Applicant ID
                                columns.RelativeColumn(3);  // Full Name
                                columns.RelativeColumn(2);  // Gender
                                columns.RelativeColumn(3);  // License Type
                                columns.RelativeColumn(3);  // Training Center
                                columns.RelativeColumn(3);  // Created By
                                columns.RelativeColumn(3);  // Created Date
                            });

                            // Table Header with Borders
                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(2).Text("Roll No").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Applicant ID").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Full Name").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Gender").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("License Type").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Training Center").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Created By").FontSize(10).Bold();
                                header.Cell().Border(1).Padding(2).Text("Created Date").FontSize(10).Bold();
                            });

                            // Table Rows with Borders
                            int rollNumber = 1;
                            foreach (var applicant in applicantReadModels)
                            {
                                table.Cell().Border(1).Padding(2).Text(rollNumber.ToString()).FontSize(10); // Roll Number
                                table.Cell().Border(1).Padding(2).Text(applicant.ApplicantId.ToString()).FontSize(10); // Applicant ID
                                table.Cell().Border(1).Padding(2).Text(applicant.FullName ?? "N/A").FontSize(10); // Full Name
                                table.Cell().Border(1).Padding(2).Text(applicant.Gender.ToString() ?? "N/A").FontSize(10); // Gender
                                table.Cell().Border(1).Padding(2).Text(applicant.LicenseType ?? "N/A").FontSize(10); // License Type
                                table.Cell().Border(1).Padding(2).Text(applicant.Trainingceter ?? "N/A").FontSize(10); // TrainingCenter
                                table.Cell().Border(1).Padding(2).Text(applicant.CreatedBy ?? "N/A").FontSize(10); // Created By
								table.Cell().Border(1).Padding(5).AlignCenter().Text(ToEthiopianDate(applicant.CreatedDate)); // Created Date

								rollNumber++;
                            }
                        });
                    });

                    // Footer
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
}