using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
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
    public class ExamNotFinishReportPdfController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IUserService _userService;

        public ExamNotFinishReportPdfController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            ILicenseLevelService licenseLevelService,
            IExamScheduleService examScheduleService,
            IUserService userService)
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _licenseLevelService = licenseLevelService;
            _examScheduleService = examScheduleService;
            _userService = userService;
        }

        [HttpPost("not-finish-pdf")]
        public async Task<IActionResult> GenerateNotFinishedExamsReportPdf([FromBody] NotFinishParam dto)
        {
            try
            {
                var (reportData, applicantDetails) = await GenerateReportData(dto);

                if (reportData.Count == 0)
                {
                    return BadRequest("No not-finished exam data found for the specified criteria.");
                }

                var pdfDocument = GeneratePdfReport(reportData, applicantDetails, dto);
                var pdfStream = pdfDocument.GeneratePdf();

                return File(pdfStream, "application/pdf",
                    $"NotFinishedExamsReport_{dto.DateFrom:yyyyMMdd}_to_{dto.DateTo:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        private async Task<(List<ExamNotFinshedReportDto>, List<ApplicantExamNotFinshDetailDto>)> GenerateReportData(NotFinishParam dto)
        {
            List<ExamNotFinshedReportDto> summaryList = new();
            List<ApplicantExamNotFinshDetailDto> applicantDetails = new();

            // Retrieve exams and license types
            var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
            var practicalExams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
            var licenseTypes = await _licenseTypeService.GetList();

            // Process not-finished theory exams
            foreach (var exam in exams.Where(x => x.ExamStatus == ExamStatus.New))
            {
                var applicant = await _applicantService.GetById(exam.ApplicantId);
                if (applicant != null && applicant.Data != null)
                {
                    applicantDetails.Add(new ApplicantExamNotFinshDetailDto
                    {
                        FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}".Trim(),
                        LicenseType = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == applicant.Data.LicenseTypeId)?.Name ?? "Unknown",
                        ExamType = ExamType.Theory.ToString(),
                        ExamStatus = exam.ExamStatus,
                        ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                    });
                }
            }

            // Process not-finished practical exams
            foreach (var exam in practicalExams.Where(x => x.ExamStatus == ExamStatus.New))
            {
                var applicant = await _applicantService.GetById(exam.ApplicantId);
                if (applicant != null && applicant.Data != null)
                {
                    applicantDetails.Add(new ApplicantExamNotFinshDetailDto
                    {
                        FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}".Trim(),
                        LicenseType = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == applicant.Data.LicenseTypeId)?.Name ?? "Unknown",
                        ExamType = ExamType.Practical.ToString(),
                        ExamStatus = exam.ExamStatus,
                        ExamDate = exam.ExamDate.ToString("yyyy-MM-dd")
                    });
                }
            }

            // Generate summary by license type
            foreach (var licenseType in licenseTypes)
            {
                var applicants = await _applicantService.GetByLicenseTypeId(licenseType.LicenseTypeId);
                var applicantIds = applicants.Select(x => x.ApplicantId).ToList();

                var record = new ExamNotFinshedReportDto
                {
                    LicenseType = licenseType.Name,
                    DetailDtos = new List<ExamNoFinshedDetailDto>()
                };

                // Theory exams
                record.DetailDtos.Add(new ExamNoFinshedDetailDto
                {
                    ExamType = ExamType.Theory.ToString(),
                    Total = exams.Count(e => applicantIds.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New)
                });

                // Practical exams
                record.DetailDtos.Add(new ExamNoFinshedDetailDto
                {
                    ExamType = ExamType.Practical.ToString(),
                    Total = practicalExams.Count(e => applicantIds.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New)
                });

                summaryList.Add(record);
            }

            return (summaryList, applicantDetails);
        }

        private static Document GeneratePdfReport(
            List<ExamNotFinshedReportDto> reportData,
            List<ApplicantExamNotFinshDetailDto> applicantDetails,
            NotFinishParam request)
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
                        .Text("Not-Finished Exams Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.Red.Darken3);

                    page.Content().Column(content =>
                    {
                        // Report header information
                        content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
                        content.Item().Text($"From: {request.DateFrom:yyyy-MM-dd}").FontSize(12);
                        content.Item().Text($"To: {request.DateTo:yyyy-MM-dd}").FontSize(12);

                        // Summary statistics by license type
                        content.Item().PaddingVertical(10).Text("Not-Finished Exams Summary").FontSize(14).Bold();

                        foreach (var licenseRecord in reportData.Where(x => x.DetailDtos.Sum(d => d.Total) > 0))
                        {
                            content.Item().PaddingVertical(5).Text(licenseRecord.LicenseType).FontSize(12).Bold();

                            content.Item().Table(licenseTable =>
                            {
                                licenseTable.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Exam Type
                                    columns.RelativeColumn(2); // Count
                                });

                                licenseTable.Header(header =>
                                {
                                    header.Cell().Text("Exam Type").FontSize(10).Bold();
                                    header.Cell().Text("Count").FontSize(10).Bold();
                                });

                                foreach (var detail in licenseRecord.DetailDtos.Where(d => d.Total > 0))
                                {
                                    licenseTable.Cell().Text(detail.ExamType).FontSize(10);
                                    licenseTable.Cell().Text(detail.Total.ToString()).FontSize(10);
                                }

                                // Add total row
                                licenseTable.Cell().Text("Total").FontSize(10).Bold();
                                licenseTable.Cell().Text(licenseRecord.DetailDtos.Sum(x => x.Total).ToString()).FontSize(10).Bold();
                            });
                        }

                        // Grand totals section
                        content.Item().PaddingVertical(10).Text("Grand Totals").FontSize(14).Bold();
                        content.Item().Table(totalTable =>
                        {
                            totalTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Exam Type
                                columns.RelativeColumn(2); // Count
                            });

                            totalTable.Header(header =>
                            {
                                header.Cell().Text("Exam Type").FontSize(10).Bold();
                                header.Cell().Text("Count").FontSize(10).Bold();
                            });

                            var theoryTotal = reportData.Sum(x => x.DetailDtos.First(d => d.ExamType == ExamType.Theory.ToString()).Total);
                            var practicalTotal = reportData.Sum(x => x.DetailDtos.First(d => d.ExamType == ExamType.Practical.ToString()).Total);

                            totalTable.Cell().Text("Theory Exams").FontSize(10);
                            totalTable.Cell().Text(theoryTotal.ToString()).FontSize(10);

                            totalTable.Cell().Text("Practical Exams").FontSize(10);
                            totalTable.Cell().Text(practicalTotal.ToString()).FontSize(10);

                            totalTable.Cell().Text("Total Not-Finished").FontSize(10).Bold();
                            totalTable.Cell().Text((theoryTotal + practicalTotal).ToString()).FontSize(10).Bold();
                        });

                        // Applicant details section
                        if (applicantDetails.Any())
                        {
                            content.Item().PageBreak();
                            content.Item().PaddingVertical(10).Text("Applicants with Not-Finished Exams").FontSize(14).Bold();
                            content.Item().Table(detailTable =>
                            {
                                detailTable.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Name
                                    columns.RelativeColumn(2); // License Type
                                    columns.RelativeColumn(2); // Exam Type
                                    columns.RelativeColumn(2); // Status
                                    columns.RelativeColumn(2); // Exam Date
                                });

                                detailTable.Header(header =>
                                {
                                    header.Cell().Text("Applicant Name").FontSize(10).Bold();
                                    header.Cell().Text("License Type").FontSize(10).Bold();
                                    header.Cell().Text("Exam Type").FontSize(10).Bold();
                                    header.Cell().Text("Status").FontSize(10).Bold();
                                    header.Cell().Text("Exam Date").FontSize(10).Bold();
                                });

                                foreach (var applicant in applicantDetails.OrderBy(a => a.LicenseType).ThenBy(a => a.FullName))
                                {
                                    detailTable.Cell().Text(applicant.FullName).FontSize(9);
                                    detailTable.Cell().Text(applicant.LicenseType).FontSize(9);
                                    detailTable.Cell().Text(applicant.ExamType).FontSize(9);
                                    detailTable.Cell().Text(applicant.ExamStatus.ToString()).FontSize(9);
                                    detailTable.Cell().Text(applicant.ExamDate).FontSize(9);
                                }
                            });
                        }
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

    public class ApplicantExamNotFinshDetailDto
    {
        public string FullName { get; set; }
        public string LicenseType { get; set; }
        public string ExamType { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public string ExamDate { get; set; }
    }
}