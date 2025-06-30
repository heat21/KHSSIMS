using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using XAPI;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class TrainingCenterPdfReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly ILicenseTypeService _licenseTypeService;

        public TrainingCenterPdfReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            ITrainingCenterService trainingCenterService,
            ILicenseTypeService licenseTypeService)
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _trainingCenterService = trainingCenterService;
            _licenseTypeService = licenseTypeService;
        }

        [HttpPost("training-center-pdf")]
        public async Task<IActionResult> GetTrainingCenterReportPdf([FromBody] TrainingCenterParam dto)
        {
            var reportData = await GenerateTrainingCenterReportData(dto);

            if (reportData.Count == 0)
            {
                return BadRequest("No exam data found for the specified criteria.");
            }

            var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId);
            var centerName = trainingCenter?.Data.BrandName ?? "Unknown Training Center";

            var pdfDocument = GenerateTrainingCenterReportPdf(reportData, dto, centerName);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", $"TrainingCenterReport_{centerName}.pdf");
        }

        private async Task<List<TrainingCenterApplicantDto>> GenerateTrainingCenterReportData(TrainingCenterParam dto)
        {
            var reportData = new List<TrainingCenterApplicantDto>();

            if (dto.ExamType == ExamType.Theory)
            {
                var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
                var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId);

                if (trainingCenter == null)
                {
                    return reportData;
                }

                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId) ?? [];
                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                exams = exams.Where(e => cAIds.Contains(e.ApplicantId)).ToList();

                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId) ?? [];
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                reportData = exams.Select(e =>
                {
                    var applicant = centerApplicants.FirstOrDefault(x => x.ApplicantId == e.ApplicantId);
                    if (applicant == null) return null;

                    return new TrainingCenterApplicantDto
                    {
                        FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
                        Gender = applicant.Gender,
                        ScheduleDay = XAPI.EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleYear = XAPI.EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        RegistrationNumber = applicant.ApplicantId,
                        ExamStatus = e.ExamStatus,
                        Description = false
                    };
                }).Where(x => x != null).ToList();
            }
            else
            {
                var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
                var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId);

                if (trainingCenter == null)
                {
                    return reportData;
                }

                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId) ?? [];
                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                exams = exams.Where(e => cAIds.Contains(e.ApplicantId)).ToList();

                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId) ?? [];
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                reportData = exams.Select(e =>
                {
                    var applicant = centerApplicants.FirstOrDefault(x => x.ApplicantId == e.ApplicantId);
                    if (applicant == null) return null;

                    return new TrainingCenterApplicantDto
                    {
                        FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
                        Gender = applicant.Gender,
                        ScheduleDay = EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleMonth = EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleYear = EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        RegistrationNumber = applicant.ApplicantId,
                        ExamStatus = e.ExamStatus,
                        Description = false
                    };
                }).Where(x => x != null).ToList();
            }

            return reportData;
        }

        private static Document GenerateTrainingCenterReportPdf(
            List<TrainingCenterApplicantDto> reportData,
            TrainingCenterParam request,
            string trainingCenterName)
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
                        .Text($"Training Center Exam Report - {trainingCenterName}")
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
                        content.Item().Text($"Training Center: {trainingCenterName}").FontSize(12);

                        if (request.LicenseTypeId != 0)
                        {
                            content.Item().Text($"License Type ID: {request.LicenseTypeId}").FontSize(12);
                        }

                        // Summary statistics
                        content.Item().PaddingVertical(10).Text("Summary Statistics").FontSize(14).Bold();
                        content.Item().Table(summaryTable =>
                        {
                            summaryTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Status
                                columns.RelativeColumn(2); // Count
                            });

                            summaryTable.Header(header =>
                            {
                                header.Cell().Text("Exam Status").FontSize(10).Bold();
                                header.Cell().Text("Count").FontSize(10).Bold();
                            });

                            var statusGroups = reportData.GroupBy(x => x.ExamStatus);
                            foreach (var group in statusGroups)
                            {
                                summaryTable.Cell().Text(group.Key.ToString()).FontSize(10);
                                summaryTable.Cell().Text(group.Count().ToString()).FontSize(10);
                            }

                            summaryTable.Cell().Text("Total").FontSize(10).Bold();
                            summaryTable.Cell().Text(reportData.Count.ToString()).FontSize(10);
                        });

                        // Detailed applicant table
                        content.Item().PaddingVertical(10).Text("Applicant Details").FontSize(14).Bold();
                        content.Item().Table(detailTable =>
                        {
                            detailTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Name
                                columns.RelativeColumn(1); // Gender
                                columns.RelativeColumn(1); // Status
                                columns.RelativeColumn(2); // Exam Date (Ethiopian)
                                columns.RelativeColumn(1); // Reg Number
                            });

                            detailTable.Header(header =>
                            {
                                header.Cell().Text("Applicant Name").FontSize(10).Bold();
                                header.Cell().Text("Gender").FontSize(10).Bold();
                                header.Cell().Text("Status").FontSize(10).Bold();
                                header.Cell().Text("Exam Date (EC)").FontSize(10).Bold();
                                header.Cell().Text("Reg No").FontSize(10).Bold();
                            });

                            foreach (var applicant in reportData.OrderBy(a => a.FullName))
                            {
                                detailTable.Cell().Text(applicant.FullName).FontSize(9);
                                detailTable.Cell().Text(applicant.Gender.ToString()).FontSize(9);
                                detailTable.Cell().Text(applicant.ExamStatus.ToString()).FontSize(9);
                                detailTable.Cell().Text($"{applicant.ScheduleDay}/{applicant.ScheduleMonth}/{applicant.ScheduleYear}").FontSize(9);
                                detailTable.Cell().Text(applicant.RegistrationNumber.ToString()).FontSize(9);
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

    public class TrainingCenterApplicantDto
    {
        public string FullName { get; set; }
        public Gender Gender { get; set; }
        public int ScheduleDay { get; set; }
        public int ScheduleMonth { get; set; }
        public int ScheduleYear { get; set; }
        public int RegistrationNumber { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public bool Description { get; set; }
    }
}