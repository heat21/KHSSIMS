using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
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
	public class GenderPdfReportController(
		IApplicantService applicantService,
		IExamService examService,
		IPracticalExamService examPracticalService,
		IExamScheduleService examScheduleService,
		IApplicantExamScheduleRepository applicantExamScheduleRepository) : ControllerBase
	{
		private readonly IApplicantService _applicantService = applicantService;
		private readonly IExamService _examService = examService;
		private readonly IPracticalExamService _examPracticalService = examPracticalService;
		private readonly IExamScheduleService _examScheduleService = examScheduleService;
		private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository = applicantExamScheduleRepository;

		[HttpPost("detailed-gender-report")]
		public async Task<IActionResult> GetDetailedGenderExamReport(GenderParam parameterDto)
		{
			parameterDto ??= new GenderParam();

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
			var reportData = new List<ByGenderReportDto>();
			var applicantDetails = new List<ApplicantExamDetailDto>();

			var allApplicants = await _applicantExamScheduleRepository.GetSchedulesWithGender() ?? [];

			if (parameterDto.Gender.HasValue)
			{
				allApplicants = allApplicants.Where(x => x.Gender == parameterDto.Gender.Value).ToList();
			}

			var maleApplicants = allApplicants.Where(x => x.Gender == Gender.Male).Select(x => x.ApplicantId).ToList();
			var femaleApplicants = allApplicants.Where(x => x.Gender == Gender.Female).Select(x => x.ApplicantId).ToList();

			if (parameterDto.ExamType == ExamType.Theory)
			{
				var exams = (parameterDto.DateFrom.HasValue && parameterDto.DateTo.HasValue)
					? await _examService.GetExamByDateRange(parameterDto.DateFrom.Value, parameterDto.DateTo.Value) ?? []
					: await _examService.GetAllExams() ?? [];

				if (parameterDto.LicenseTypeId.GetValueOrDefault() != 0)
				{
					var filteredApplicants = await _applicantService.GetByLicenseTypeId(parameterDto.LicenseTypeId.Value);
					var filteredApplicantIds = filteredApplicants.Select(x => x.ApplicantId).ToList();
					exams = exams.Where(e => filteredApplicantIds.Contains(e.ApplicantId)).ToList();
				}

				if (parameterDto.ExamPlaceId.GetValueOrDefault() != 0)
				{
					var schedules = await _examScheduleService.GetByExamPlaceId(parameterDto.ExamPlaceId.Value) ?? [];
					var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
					var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds) ?? [];
					var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
					exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
				}

				if (parameterDto.ExamShiftId.GetValueOrDefault() != 0)
				{
					var schedules = await _examScheduleService.GetByShiftId(parameterDto.ExamShiftId.Value) ?? [];
					var scheduleIds = schedules.Select(x => x.ExamScheduleId).ToList();
					var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(scheduleIds) ?? [];
					var applicantScheduleIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
					exams = exams.Where(e => applicantScheduleIds.Contains(e.ApplicantExamScheduleId)).ToList();
				}

				foreach (var exam in exams)
				{
					var applicant = await _applicantService.GetById(exam.ApplicantId);
					if (applicant?.Data != null)
					{
						applicantDetails.Add(new ApplicantExamDetailDto
						{
							ApplicantId = exam.ApplicantId,
							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName?.Trim()} {applicant.Data.LastName}".Trim(),
							Gender = allApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId)?.Gender.ToString() ?? "Unknown",
							ExamStatus = exam.ExamStatus.ToString(),
							ExamDate = exam.ExamDate
						});
					}
				}

				reportData = GenerateGenderReportData(exams, maleApplicants, femaleApplicants);
			}
			else
			{
				var exams = (parameterDto.DateFrom.HasValue && parameterDto.DateTo.HasValue)
					? await _examPracticalService.GetExamByDateRange(parameterDto.DateFrom.Value, parameterDto.DateTo.Value) ?? []
					: await _examPracticalService.GetAllExams() ?? [];

				if (parameterDto.LicenseTypeId.GetValueOrDefault() != 0)
				{
					var filteredApplicants = await _applicantService.GetByLicenseTypeId(parameterDto.LicenseTypeId.Value);
					var filteredApplicantIds = filteredApplicants.Select(x => x.ApplicantId).ToList();
					exams = exams.Where(e => filteredApplicantIds.Contains(e.ApplicantId)).ToList();
				}

				if (parameterDto.ExamPlaceId.GetValueOrDefault() != 0)
				{
					exams = exams.Where(e => e.ExamPlaceId == parameterDto.ExamPlaceId).ToList();
				}

				foreach (var exam in exams)
				{
					var applicant = await _applicantService.GetById(exam.ApplicantId);
					if (applicant?.Data != null)
					{
						applicantDetails.Add(new ApplicantExamDetailDto
						{
							ApplicantId = exam.ApplicantId,
							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName?.Trim()} {applicant.Data.LastName}".Trim(),
							Gender = allApplicants.FirstOrDefault(a => a.ApplicantId == exam.ApplicantId)?.Gender.ToString() ?? "Unknown",
							ExamStatus = exam.ExamStatus.ToString(),
							ExamDate = exam.ExamDate
						});
					}
				}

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

		private static List<ByGenderReportDto> GenerateGenderReportData(
			List<ExamDto> exams,
			List<int> maleApplicants,
			List<int> femaleApplicants)
		{
			return new()
			{
				new()
				{
					Result = "Pass",
					Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass),
					Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass),
					Total = exams.Count(e => e.ExamStatus == ExamStatus.Pass)
				},
				new()
				{
					Result = "Fail",
					Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail),
					Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail),
					Total = exams.Count(e => e.ExamStatus == ExamStatus.Fail)
				},
				new()
				{
					Result = "Not taken",
					Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New),
					Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New),
					Total = exams.Count(e => e.ExamStatus == ExamStatus.New)
				},
				new()
				{
					Result = "Total",
					Male = exams.Count(e => maleApplicants.Contains(e.ApplicantId)),
					Female = exams.Count(e => femaleApplicants.Contains(e.ApplicantId)),
					Total = exams.Count
				}
			};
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
						content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
						content.Item().Text($"From: {request.DateFrom:yyyy-MM-dd}").FontSize(12);
						content.Item().Text($"To: {request.DateTo:yyyy-MM-dd}").FontSize(12);
						content.Item().Text($"Exam Type: {request.ExamType}").FontSize(12);
						content.Item().PaddingVertical(10).Text("Licenses Injuncted by Created By and Created Date Details").FontSize(14).Bold();
						content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
						content.Item().Text($"From: {ToEthiopianDate(request.DateFrom)}").FontSize(12);
						content.Item().Text($"To: {ToEthiopianDate(request.DateTo)}").FontSize(12);
						if (request.LicenseTypeId != 0)
							content.Item().Text($"License Type ID: {request.LicenseTypeId}").FontSize(12);
						if (request.ExamPlaceId != 0)
							content.Item().Text($"Exam Place ID: {request.ExamPlaceId}").FontSize(12);
						if (request.ExamShiftId != 0)
							content.Item().Text($"Exam Shift ID: {request.ExamShiftId}").FontSize(12);

						content.Item().PaddingVertical(10).Text("Summary Statistics").FontSize(14).Bold();
						content.Item().Table(summaryTable =>
						{
							summaryTable.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn(3);
								columns.RelativeColumn(2);
								columns.RelativeColumn(2);
								columns.RelativeColumn(2);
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

						content.Item().PaddingVertical(10).Text("Applicant Details").FontSize(14).Bold();
						content.Item().Table(detailTable =>
						{
							detailTable.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn(1);
								columns.RelativeColumn(3);
								columns.RelativeColumn(2);
								columns.RelativeColumn(2);
								columns.RelativeColumn(2);
								columns.RelativeColumn(1);
							});

							detailTable.Header(header =>
							{
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Roll No.").FontSize(10).Bold();
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Applicant Name").FontSize(10).Bold();
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Gender").FontSize(10).Bold();
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Exam Status").FontSize(10).Bold();
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("Exam Date").FontSize(10).Bold();
								header.Cell().Background(Colors.Grey.Lighten3).AlignCenter().Text("ID").FontSize(10).Bold();
							});

							var orderedApplicants = applicantDetails.OrderBy(a => a.FullName).ToList();
							for (int i = 0; i < orderedApplicants.Count; i++)
							{
								var applicant = orderedApplicants[i];
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text((i + 1).ToString()).FontSize(9);
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text(applicant.FullName).FontSize(9);
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text(applicant.Gender).FontSize(9);
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text(applicant.ExamStatus).FontSize(9);
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text(ToEthiopianDate(applicant.ExamDate));
								detailTable.Cell().Border(1).Padding(5).AlignCenter().Text(applicant.ApplicantId.ToString()).FontSize(9);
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

    public class GenderParam
    {
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? FromDay { get; set; }
    public int? FromMonth { get; set; }
    public int? FromYear { get; set; }
    public int? DayTo { get; set; }
    public int? MonthTo { get; set; }
    public int? YearTo { get; set; }
    public int? LicenseTypeId { get; set; }
    public int? ExamShiftId { get; set; }
    public int? ExamPlaceId { get; set; }
    public ExamType? ExamType { get; set; }
    public ExamTypeSelector? ExamTypes { get; set; }
    public Gender? Gender { get; set; } // New gender filt
                                        }

    public class ApplicantExamDetailDto
	{
		public int ApplicantId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string Gender { get; set; } = "Unknown";
		public string ExamStatus { get; set; } = string.Empty;
		public DateTime? ExamDate { get; set; } 
	}
}