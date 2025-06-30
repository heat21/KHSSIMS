using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.ReportDtos.ApplicantReport;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/reports")]
    [ApiController]
    public class SingleApplicantReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _practicalExamService;
        private readonly ILicenseTypeService _licenseTypeService;

        public SingleApplicantReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService practicalExamService,
            ILicenseTypeService licenseTypeService)
        {
            _applicantService = applicantService;
            _examService = examService;
            _practicalExamService = practicalExamService;
            _licenseTypeService = licenseTypeService;
        }

        [HttpGet("single-applicant-report/{applicantId}")]
        public async Task<IActionResult> GetApplicantReport(int applicantId)
        {
            try
            {
                var applicant = await _applicantService.GetById(applicantId);
                if (applicant?.Data == null)
                    return NotFound("Applicant not found");

                var allLicenseTypes = await _licenseTypeService.GetList();
                var examsResponse = await _examService.GetExamsByApplicantIdAsync(applicantId);
                var practicalExamsResponse = await _practicalExamService.GetPracticalExamsByApplicantIdAsync(applicantId);

                var reportData = new SingleApplicantReportReadDto
                {
                    ApplicantId = applicant.Data.ApplicantId,
                    FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
                    CreatedDate = applicant.Data.CreatedDate,
                   // PhotoUrl = applicant.Data.ApplicantPhoto ?? "No",
                    Gender = applicant.Data.Gender,
                    LicenseType = allLicenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == applicant.Data.LicenseTypeId)?.Name ?? "N/A",
                    CreatedBy = applicant.Data.CreatedBy,
                    ExamScores = examsResponse?.Select(e => new ExamScoreRepDto
                    {
                        ExamType = e.ThoeryExamType.ToString(),
                        Score = e.Score,
                        Status = e.ExamStatus.ToString(),
                        ExamDate = e.ExamDate
                    }).ToList() ?? new List<ExamScoreRepDto>(),
                    PracticalExamResults = practicalExamsResponse?.Select(pe => new PracticalExamResultDto
                    {
                        ExamDate = pe.ExamDate,
                        //Result = pe.Result.ToString(),
                        Score = pe.Score,
                        Status = pe.ExamStatus
                    }).ToList() ?? new List<PracticalExamResultDto>(),
                    AllLicenseTypes = allLicenseTypes?.Select(lt => new LicenseTypeDto
                    {
                        LicenseTypeId = lt.LicenseTypeId,
                        Name = lt.Name
                    }).ToList() ?? new List<LicenseTypeDto>()
                };

                var pdfDocument = GenerateReportPdf(reportData);
                var pdfStream = new MemoryStream();
                pdfDocument.GeneratePdf(pdfStream);
                pdfStream.Position = 0;

                return File(pdfStream, "application/pdf", $"ApplicantReport_{applicantId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while generating the report: {ex.Message}");
            }
        }

private Document GenerateReportPdf(SingleApplicantReportReadDto data)
{
    return Document.Create(container =>
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(20);
            page.DefaultTextStyle(x => x.FontSize(10));

            // Corrected header section
            page.Header()
                .AlignCenter()
                .Text(text =>
                {
                    text.Span("Applicant Detailed Report")
                        .Bold()
                        .FontSize(16);
                });
              

            page.Content().Column(content =>
            {
                // Applicant Information Section (photo commented out)
                content.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text($"Full Name: {data.FullName}").Bold();
                        column.Item().Text($"Applicant ID: {data.ApplicantId}");
                        column.Item().Text($"Gender: {data.Gender}");
                        column.Item().Text($"License Type: {data.LicenseType}");
                        column.Item().Text($"Registration Date: {data.CreatedDate:yyyy-MM-dd}");
                        column.Item().Text($"Created By: {data.CreatedBy}");
                    });
                });

                // Theoretical Exam Results
                content.Item().PaddingTop(15).Column(column =>
                {
                    column.Item().Text("Theoretical Exam Results").Bold().FontSize(12);
                    
                    if (data.ExamScores.Count > 0)
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Exam Type
                                columns.RelativeColumn(2); // Date
                                columns.RelativeColumn(1.5f); // Score
                                columns.RelativeColumn(1.5f); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Exam Type");
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Date");
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Score");
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Status");
                            });

                            foreach (var exam in data.ExamScores)
                            {
                                table.Cell().BorderBottom(1).Padding(5).Text(exam.ExamType);
                                table.Cell().BorderBottom(1).Padding(5).Text(exam.ExamDate.ToString("yyyy-MM-dd"));
                                table.Cell().BorderBottom(1).Padding(5).AlignRight().Text(exam.Score.ToString("0.00"));
                                table.Cell().BorderBottom(1).Padding(5).Text(exam.Status);
                            }
                        });
                    }
                    else
                    {
                        column.Item().Text("No theoretical exam results available").Italic();
                    }
                });

                // Practical Exam Results
                content.Item().PaddingTop(15).Column(column =>
                {
                    column.Item().Text("Practical Exam Results").Bold().FontSize(12);

                    if (data.PracticalExamResults.Count > 0)
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Date
                                columns.RelativeColumn(1.5f); // Score
                                columns.RelativeColumn(2); // Result
                                columns.RelativeColumn(1.5f); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Date");
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Score");
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Status");
                            });

                            foreach (var pe in data.PracticalExamResults)
                            {
                                table.Cell().BorderBottom(1).Padding(5).Text(pe.ExamDate.ToString("yyyy-MM-dd"));
                                table.Cell().BorderBottom(1).Padding(5).AlignRight().Text(pe.Score.ToString("0.00"));
                                table.Cell().BorderBottom(1).Padding(5).Text(pe.Status.ToString());
                            }
                        });
                    }
                    else
                    {
                        column.Item().Text("No practical exam results available").Italic();
                    }
                });
            });

            page.Footer()
                .AlignCenter()
                .Text(x =>
                {
                    x.Span("Generated on: ");
                    x.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    x.Span(" | Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
        });
    });
}

        public class SingleApplicantReportReadDto
        {
            public int ApplicantId { get; set; }
            public string FullName { get; set; }
            public DateTime CreatedDate { get; set; }
            public byte PhotoUrl { get; set; }
            public Gender Gender { get; set; }
            public string LicenseType { get; set; }
            public string CreatedBy { get; set; }
            public List<ExamScoreRepDto> ExamScores { get; set; }
            public List<PracticalExamResultDto> PracticalExamResults { get; set; }
            public List<LicenseTypeDto> AllLicenseTypes { get; set; }
        }

        public class ExamScoreRepDto
        {
            public string ExamType { get; set; }
            public decimal Score { get; set; }
            public string Status { get; set; }
            public DateTime ExamDate { get; set; }
        }

        public class PracticalExamResultDto
        {
            public DateTime ExamDate { get; set; }
           // public string Result { get; set; }
            public decimal Score { get; set; }
            public ExamStatus Status { get; set; }
        }
    }
}