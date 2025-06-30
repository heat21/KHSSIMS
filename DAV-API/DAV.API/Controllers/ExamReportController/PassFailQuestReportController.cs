using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using DAV.Application.Services.LMSSrvices;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class PassFailQuestReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;
        private readonly ILogger<ExamPassFailReportController> _logger;

        public PassFailQuestReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            IExamScheduleService examScheduleService,
            IApplicantExamScheduleRepository applicantExamScheduleRepository,
            ILogger<ExamPassFailReportController> logger)
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _examScheduleService = examScheduleService;
            _applicantExamScheduleRepository = applicantExamScheduleRepository;
            _logger = logger;
        }

        [HttpPost("exam-pass-fail-pdf")]
        public async Task<IActionResult> GeneratePassFailReportPdf([FromBody] ExamPassFailParam dto)
        {
            try
            {
                _logger.LogInformation("Starting PDF report generation with parameters: {@dto}", dto);

                var (summaryData, detailedData) = await GenerateReportData(dto);

                if (summaryData.Count == 0)
                {
                    _logger.LogWarning("No exam data found for the specified criteria");
                    return BadRequest("No exam data found for the specified criteria.");
                }

                var pdfDocument = GeneratePdfReport(summaryData, detailedData, dto);
                var pdfStream = pdfDocument.GeneratePdf();

                _logger.LogInformation("Successfully generated PDF report");
                return File(pdfStream, "application/pdf", $"ExamPassFailReport_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF report");
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task<(List<PassFailReportDto>, List<ApplicantExamDetailDto>)> GenerateReportData(ExamPassFailParam dto)
        {
            var summaryData = new List<PassFailReportDto>();
            var detailedData = new List<ApplicantExamDetailDto>();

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

                if (dto.ExamShiftId != 0)
                {
                    var schedules = await _examScheduleService.GetByShiftId(dto.ExamShiftId);
                    var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds);
                    var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                var trainingCenters = await _trainingCenterService.GetList();

                foreach (var center in trainingCenters)
                {
                    var centerApplicants = await _applicantService.GetByCenterId(center.TrainingCenterId);
                    var centerApplicantIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                    var centerExams = exams.Where(e => centerApplicantIds.Contains(e.ApplicantId)).ToList();

                    // Generate detailed data
                    foreach (var exam in centerExams)
                    {
                        var applicant = centerApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId);
                        if (applicant != null)
                        {
                            detailedData.Add(new ApplicantExamDetailDto
                            {
                                TrainingCenter = center.TradeName,
                                FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
                                RegistrationNumber = applicant.ApplicantId,
                                ExamStatus = exam.ExamStatus,
                                ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                            });
                        }
                    }

                    // Generate summary data
                    var summary = new PassFailReportDto
                    {
                        TrainingCenter = center.TradeName,
                        Passed = centerExams.Count(e => e.ExamStatus == ExamStatus.Pass),
                        Failed = centerExams.Count(e => e.ExamStatus == ExamStatus.Fail),
                        NotTakingExam = centerExams.Count(e => e.ExamStatus == ExamStatus.New)
                    };
                    summary.Total = summary.Passed + summary.Failed + summary.NotTakingExam;

                    if (summary.Total > 0)
                    {
                        summary.PercentPassed = Math.Round((summary.Passed / (decimal)summary.Total) * 100, 2);
                        summary.PercentFailed = Math.Round((summary.Failed / (decimal)summary.Total) * 100, 2);
                        summary.PercentNotTakingExam = Math.Round((summary.NotTakingExam / (decimal)summary.Total) * 100, 2);
                    }

                    summaryData.Add(summary);
                }
            }
            else
            {
                var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

                // Apply filters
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

                var trainingCenters = await _trainingCenterService.GetList();

                foreach (var center in trainingCenters)
                {
                    var centerApplicants = await _applicantService.GetByCenterId(center.TrainingCenterId);
                    var centerApplicantIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                    var centerExams = exams.Where(e => centerApplicantIds.Contains(e.ApplicantId)).ToList();

                    // Generate detailed data
                    foreach (var exam in centerExams)
                    {
                        var applicant = centerApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId);
                        if (applicant != null)
                        {
                            detailedData.Add(new ApplicantExamDetailDto
                            {
                                TrainingCenter = center.TradeName,
                                FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
                                RegistrationNumber = applicant.ApplicantId,
                                ExamStatus = exam.ExamStatus,
                                ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                            });
                        }
                    }

                    // Generate summary data
                    var summary = new PassFailReportDto
                    {
                        TrainingCenter = center.TradeName,
                        Passed = centerExams.Count(e => e.ExamStatus == ExamStatus.Pass),
                        Failed = centerExams.Count(e => e.ExamStatus == ExamStatus.Fail),
                        NotTakingExam = centerExams.Count(e => e.ExamStatus == ExamStatus.New)
                    };
                    summary.Total = summary.Passed + summary.Failed + summary.NotTakingExam;

                    if (summary.Total > 0)
                    {
                        summary.PercentPassed = Math.Round((summary.Passed / (decimal)summary.Total) * 100, 2);
                        summary.PercentFailed = Math.Round((summary.Failed / (decimal)summary.Total) * 100, 2);
                        summary.PercentNotTakingExam = Math.Round((summary.NotTakingExam / (decimal)summary.Total) * 100, 2);
                    }

                    summaryData.Add(summary);
                }
            }

            return (summaryData, detailedData);
        }

        private static Document GeneratePdfReport(
            List<PassFailReportDto> summaryData,
            List<ApplicantExamDetailDto> detailedData,
            ExamPassFailParam request)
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
                        .Text("Exam Pass/Fail Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Red.Lighten4);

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

                        if (request.ExamShiftId != 0)
                        {
                            content.Item().Text($"Exam Shift ID: {request.ExamShiftId}").FontSize(12);
                        }

                        // Summary statistics
                        content.Item().PaddingVertical(10).Text("Summary by Training Center").FontSize(14).Bold();
                        content.Item().Table(summaryTable =>
                        {
                            summaryTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Training Center
                                columns.RelativeColumn(1); // Passed
                                columns.RelativeColumn(1); // Failed
                                columns.RelativeColumn(1); // Not Taken
                                columns.RelativeColumn(1); // Total
                                columns.RelativeColumn(1); // % Passed
                                columns.RelativeColumn(1); // % Failed
                                columns.RelativeColumn(1); // % Not Taken
                            });

                            summaryTable.Header(header =>
                            {
                                header.Cell().Text("Training Center").FontSize(10).Bold();
                                header.Cell().Text("Passed").FontSize(10).Bold();
                                header.Cell().Text("Failed").FontSize(10).Bold();
                                header.Cell().Text("Not Taken").FontSize(10).Bold();
                                header.Cell().Text("Total").FontSize(10).Bold();
                                header.Cell().Text("% Passed").FontSize(10).Bold();
                                header.Cell().Text("% Failed").FontSize(10).Bold();
                                header.Cell().Text("% Not Taken").FontSize(10).Bold();
                            });

                            foreach (var item in summaryData.OrderByDescending(x => x.Total))
                            {
                                summaryTable.Cell().Text(item.TrainingCenter).FontSize(9);
                                summaryTable.Cell().Text(item.Passed.ToString()).FontSize(9);
                                summaryTable.Cell().Text(item.Failed.ToString()).FontSize(9);
                                summaryTable.Cell().Text(item.NotTakingExam.ToString()).FontSize(9);
                                summaryTable.Cell().Text(item.Total.ToString()).FontSize(9);
                                summaryTable.Cell().Text($"{item.PercentPassed}%").FontSize(9);
                                summaryTable.Cell().Text($"{item.PercentFailed}%").FontSize(9);
                                summaryTable.Cell().Text($"{item.PercentNotTakingExam}%").FontSize(9);
                            }
                        });

                        // Detailed applicant data
                        content.Item().PaddingVertical(10).Text("Applicant Details").FontSize(14).Bold();
                        content.Item().Table(detailTable =>
                        {
                            detailTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Training Center
                                columns.RelativeColumn(3); // Name
                                columns.RelativeColumn(1); // Reg No
                                columns.RelativeColumn(1); // Status
                                columns.RelativeColumn(2); // Exam Date
                            });

                            detailTable.Header(header =>
                            {
                                header.Cell().Text("Training Center").FontSize(10).Bold();
                                header.Cell().Text("Applicant Name").FontSize(10).Bold();
                                header.Cell().Text("Reg No").FontSize(10).Bold();
                                header.Cell().Text("Status").FontSize(10).Bold();
                                header.Cell().Text("Exam Date").FontSize(10).Bold();
                            });

                            foreach (var applicant in detailedData.OrderBy(a => a.TrainingCenter).ThenBy(a => a.FullName))
                            {
                                detailTable.Cell().Text(applicant.TrainingCenter).FontSize(9);
                                detailTable.Cell().Text(applicant.FullName).FontSize(9);
                                detailTable.Cell().Text(applicant.RegistrationNumber.ToString()).FontSize(9);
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

    public class ApplicantExamDetailDto
    {
        public string TrainingCenter { get; set; }
        public string FullName { get; set; }
        public int RegistrationNumber { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public string ExamDate { get; set; }
    }
}