using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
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
    [Route("api/reports/exam")]
    [ApiController]
    public class GenderPdfReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;

        public GenderPdfReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamScheduleService examScheduleService,
            IApplicantExamScheduleRepository applicantExamScheduleRepository)
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examScheduleService = examScheduleService;
            _applicantExamScheduleRepository = applicantExamScheduleRepository;
        }

        [HttpPost("detailed-gender-report")]
        public async Task<IActionResult> GetDetailedGenderExamReport(GenderParam parameterDto)
        {
            var (reportData, applicantDetails) = await GenerateDetailedReportData(parameterDto);

            if (reportData.Count == 0)
            {
                return BadRequest("No exam data found for the specified criteria.");
            }

            var pdfDocument = GenerateDetailedReportPdf(reportData, applicantDetails, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", "DetailedExamReportByGender.pdf");
        }

        private async Task<(List<ByGenderReportDto>, List<ApplicantExamDetailDto>)> GenerateDetailedReportData(GenderParam parameterDto)
        {
            List<ByGenderReportDto> reportData = [];
            List<ApplicantExamDetailDto> applicantDetails = [];
            List<int> maleApplicants = [];
            List<int> femaleApplicants = [];

            var allApplicants = await _applicantExamScheduleRepository.GetSchedulesWithGender();
            maleApplicants = allApplicants.Where(x => x.Gender == Gender.Male).Select(x => x.ApplicantId).ToList();
            femaleApplicants = allApplicants.Where(x => x.Gender == Gender.Female).Select(x => x.ApplicantId).ToList();

            if (parameterDto.ExamType == ExamType.Theory)
            {
                var exams = await _examService.GetExamByDateRange(parameterDto.DateFrom, parameterDto.DateTo);

                // Apply filters
                if (parameterDto.LicenseTypeId != 0)
                {
                    var filteredApplicants = await _applicantService.GetByLicenseTypeId(parameterDto.LicenseTypeId);
                    var filteredApplicantIds = filteredApplicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => filteredApplicantIds.Contains(e.ApplicantId)).ToList();
                }

                if (parameterDto.ExamPlaceId != 0)
                {
                    var schedules = await _examScheduleService.GetByExamPlaceId(parameterDto.ExamPlaceId);
                    var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds);
                    var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                if (parameterDto.ExamShiftId != 0)
                {
                    var schedules = await _examScheduleService.GetByShiftId(parameterDto.ExamShiftId);
                    var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds);
                    var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                // Generate applicant details
                foreach (var exam in exams)
                {
                    var applicant = await _applicantService.GetById(exam.ApplicantId);
                    if (applicant != null)
                    {
                        applicantDetails.Add(new ApplicantExamDetailDto
                        {
                            ApplicantId = exam.ApplicantId,
                            FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}".Trim(),
                            Gender = allApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId)?.Gender.ToString() ?? "Unknown",
                            ExamStatus = exam.ExamStatus.ToString(),
                            ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                        });
                    }
                }

                reportData = GenerateGenderReportData(exams, maleApplicants, femaleApplicants);
            }
            else
            {
                var exams = await _examPracticalService.GetExamByDateRange(parameterDto.DateFrom, parameterDto.DateTo);

                if (parameterDto.LicenseTypeId != 0)
                {
                    var filteredApplicants = await _applicantService.GetByLicenseTypeId(parameterDto.LicenseTypeId);
                    var filteredApplicantIds = filteredApplicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => filteredApplicantIds.Contains(e.ApplicantId)).ToList();
                }

                if (parameterDto.ExamPlaceId != 0)
                {
                    exams = exams.Where(e => e.ExamPlaceId == parameterDto.ExamPlaceId).ToList();
                }

                // Generate applicant details
                foreach (var exam in exams)
                {
                    var applicant = await _applicantService.GetById(exam.ApplicantId);
                    if (applicant != null)
                    {
                        applicantDetails.Add(new ApplicantExamDetailDto
                        {
                            ApplicantId = exam.ApplicantId,
                            FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}".Trim(),
                            Gender = allApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId)?.Gender.ToString() ?? "Unknown",
                            ExamStatus = exam.ExamStatus.ToString(),
                            ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                        });
                    }
                }

                // Convert PracticalExamDto to ExamDto for the report generation
                var examDtos = exams.Select(e => new ExamDto
                {
                    ApplicantId = e.ApplicantId,
                    ExamStatus = e.ExamStatus,
                    ExamDate = e.ExamDate,
                    ExamStartingTime = TimeOnly.FromDateTime(DateTime.Now)

            }).ToList();

                reportData = GenerateGenderReportData(examDtos, maleApplicants, femaleApplicants);
            }

            return (reportData, applicantDetails);
        }

        private static List<ByGenderReportDto> GenerateGenderReportData(List<ExamDto> exams, List<int> maleApplicants, List<int> femaleApplicants)
        {
            return
            [
                new ByGenderReportDto
                {
                    Result = "Pass",
                    Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass),
                    Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass),
                    Total = exams.Count(e => e.ExamStatus == ExamStatus.Pass)
                },
                new ByGenderReportDto
                {
                    Result = "Fail",
                    Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail),
                    Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail),
                    Total = exams.Count(e => e.ExamStatus == ExamStatus.Fail)
                },
                new ByGenderReportDto
                {
                    Result = "Not taken",
                    Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New),
                    Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New),
                    Total = exams.Count(e => e.ExamStatus == ExamStatus.New)
                },
                new ByGenderReportDto
                {
                    Result = "Total",
                    Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId)),
                    Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId)),
                    Total = exams.Count
                }
            ];
        }

        private static Document GenerateDetailedReportPdf(
            List<ByGenderReportDto> reportData,
            List<ApplicantExamDetailDto> applicantDetails,
            GenderParam request)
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
                        .Text("Detailed Exam Report by Gender")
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

                        // Summary table
                        content.Item().PaddingVertical(10).Text("Summary Statistics").FontSize(14).Bold();
                        content.Item().Table(summaryTable =>
                        {
                            summaryTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Result
                                columns.RelativeColumn(2); // Male
                                columns.RelativeColumn(2); // Female
                                columns.RelativeColumn(2); // Total
                            });

                            summaryTable.Header(header =>
                            {
                                header.Cell().Text("Result").FontSize(10).Bold();
                                header.Cell().Text("Male").FontSize(10).Bold();
                                header.Cell().Text("Female").FontSize(10).Bold();
                                header.Cell().Text("Total").FontSize(10).Bold();
                            });

                            foreach (var item in reportData)
                            {
                                summaryTable.Cell().Text(item.Result).FontSize(10);
                                summaryTable.Cell().Text(item.Male.ToString()).FontSize(10);
                                summaryTable.Cell().Text(item.Female.ToString()).FontSize(10);
                                summaryTable.Cell().Text(item.Total.ToString()).FontSize(10);
                            }
                        });

                        // Detailed applicant table
                        content.Item().PaddingVertical(10).Text("Applicant Details").FontSize(14).Bold();
                        content.Item().Table(detailTable =>
                        {
                            detailTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Name
                                columns.RelativeColumn(2); // Gender
                                columns.RelativeColumn(2); // Status
                                columns.RelativeColumn(2); // Exam Date
                                columns.RelativeColumn(1); // ID
                            });

                            detailTable.Header(header =>
                            {
                                header.Cell().Text("Applicant Name").FontSize(10).Bold();
                                header.Cell().Text("Gender").FontSize(10).Bold();
                                header.Cell().Text("Exam Status").FontSize(10).Bold();
                                header.Cell().Text("Exam Date").FontSize(10).Bold();
                                header.Cell().Text("ID").FontSize(10).Bold();
                            });

                            foreach (var applicant in applicantDetails.OrderBy(a => a.FullName))
                            {
                                detailTable.Cell().Text(applicant.FullName).FontSize(9);
                                detailTable.Cell().Text(applicant.Gender).FontSize(9);
                                detailTable.Cell().Text(applicant.ExamStatus).FontSize(9);
                                detailTable.Cell().Text(applicant.ExamDate).FontSize(9);
                                detailTable.Cell().Text(applicant.ApplicantId.ToString()).FontSize(9);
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
        public int ApplicantId { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string ExamStatus { get; set; }
        public string ExamDate { get; set; }
    }
}