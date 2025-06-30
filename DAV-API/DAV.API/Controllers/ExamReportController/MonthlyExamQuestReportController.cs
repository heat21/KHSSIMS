using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using DAV.Application.Dtos.LMS.ReportDtos;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class MonthlyExamQuestReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;

        public MonthlyExamQuestReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            IExamScheduleService examScheduleService,
            IApplicantExamScheduleRepository applicantExamScheduleRepository)
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _examScheduleService = examScheduleService;
            _applicantExamScheduleRepository = applicantExamScheduleRepository;
        }

        [HttpPost("monthly-pdf")]
        public async Task<IActionResult> GenerateMonthlyReportPdf([FromBody] MonthParam dto)
        {
            try
            {
                var (summaryData, applicantDetails) = await GenerateReportData(dto);

                if (summaryData.Count == 0)
                {
                    return BadRequest("No exam data found for the specified criteria.");
                }

                var pdfDocument = GeneratePdfReport(summaryData, applicantDetails, dto);
                var pdfStream = pdfDocument.GeneratePdf();

                return File(pdfStream, "application/pdf",
                    $"MonthlyExamReport_{dto.DateFrom:yyyyMMdd}_to_{dto.DateTo:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        private async Task<(List<ReportForMonthDto>, List<ApplicantMonthExamDetailDto>)> GenerateReportData(MonthParam dto)
        {
            var summaryData = new List<ReportForMonthDto>();
            var applicantDetails = new List<ApplicantMonthExamDetailDto>();

            if (dto.ExamType == ExamType.Theory)
            {
                var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

                // Apply filters
                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                if (dto.ExamPlaceId != 0)
                {
                    var schedules = await _examScheduleService.GetByExamPlaceId(dto.ExamPlaceId);
                    var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds);
                    var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                // Generate applicant details
                foreach (var exam in exams)
                {
                    var applicantResponse = await _applicantService.GetById(exam.ApplicantId);
                    if (applicantResponse != null && applicantResponse.Data != null)
                    {
                        applicantDetails.Add(new ApplicantMonthExamDetailDto
                        {
                            FullName = $"{applicantResponse.Data.FirstName} {applicantResponse.Data.MiddleName} {applicantResponse.Data.LastName}".Trim(),
                            ExamStatus = exam.ExamStatus,
                            ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                        });
                    }
                }

                // Generate summary data
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Pass",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Pass)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Fail",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Fail)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Not taken",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.New)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Total",
                    Total = exams.Count
                });
            }
            else
            {
                var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                if (dto.ExamPlaceId != 0)
                {
                    exams = exams.Where(e => e.ExamPlaceId == dto.ExamPlaceId).ToList();
                }

                // Generate applicant details
                foreach (var exam in exams)
                {
                    var applicantResponse = await _applicantService.GetById(exam.ApplicantId);
                    if (applicantResponse != null && applicantResponse.Data != null)
                    {
                        applicantDetails.Add(new ApplicantMonthExamDetailDto
                        {
                            FullName = $"{applicantResponse.Data.FirstName} {applicantResponse.Data.MiddleName} {applicantResponse.Data.LastName}".Trim(),
                            ExamStatus = exam.ExamStatus,
                            ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                        });
                    }
                }

                // Generate summary data
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Pass",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Pass)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Fail",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Fail)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Not taken",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.New)
                });
                summaryData.Add(new ReportForMonthDto
                {
                    Result = "Total",
                    Total = exams.Count
                });
            }

            return (summaryData, applicantDetails);
        }

        private static Document GeneratePdfReport(
            List<ReportForMonthDto> summaryData,
            List<ApplicantMonthExamDetailDto> applicantDetails,
            MonthParam request)
        {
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
                        .Text("Monthly Exam Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Blue.Darken3);

                    page.Content().Column(content =>
                    {
                        // Report header information
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {request.DateFrom:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"To: {request.DateTo:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"Exam Type: {request.ExamType}").FontSize(12);

                        if (request.LicenseTypeId != 0)
                        {
                            content.Item().Text($"License Type ID: {request.LicenseTypeId}").FontSize(12);
                        }

                        if (request.ExamPlaceId != 0)
                        {
                            content.Item().Text($"Exam Place ID: {request.ExamPlaceId}").FontSize(12);
                        }

                        // Summary statistics
                        content.Item().PaddingVertical(10).Text("Exam Results Summary").FontSize(14).Bold();
                        content.Item().Table(summaryTable =>
                        {
                            summaryTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Result
                                columns.RelativeColumn(2); // Count
                            });

                            summaryTable.Header(header =>
                            {
                                header.Cell().Text("Result").FontSize(10).Bold();
                                header.Cell().Text("Count").FontSize(10).Bold();
                            });

                            foreach (var item in summaryData)
                            {
                                summaryTable.Cell().Text(item.Result).FontSize(10);
                                summaryTable.Cell().Text(item.Total.ToString()).FontSize(10);
                            }
                        });

                        // Detailed applicant table
                        content.Item().PaddingVertical(10).Text("Applicant Details").FontSize(14).Bold();
                        content.Item().Table(detailTable =>
                        {
                            detailTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4); // Name
                                columns.RelativeColumn(2); // Status
                                columns.RelativeColumn(2); // Exam Date
                            });

                            detailTable.Header(header =>
                            {
                                header.Cell().Text("Applicant Name").FontSize(10).Bold();
                                header.Cell().Text("Exam Status").FontSize(10).Bold();
                                header.Cell().Text("Exam Date").FontSize(10).Bold();
                            });

                            foreach (var applicant in applicantDetails.OrderBy(a => a.FullName))
                            {
                                detailTable.Cell().Text(applicant.FullName).FontSize(9);
                                detailTable.Cell().Text(applicant.ExamStatus.ToString()).FontSize(9);
                                detailTable.Cell().Text(applicant.ExamDate).FontSize(9);
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated by Learning Management System ").FontSize(10);
                            text.CurrentPageNumber().FontSize(10);
                            text.Span(" / ");
                            text.TotalPages().FontSize(10);
                        });
                });
            });
        }
    }

    public class ApplicantMonthExamDetailDto
    {
        public string FullName { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public string ExamDate { get; set; }
    }
}