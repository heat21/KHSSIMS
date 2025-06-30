using DAV.Application.Dtos.LMS;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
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
			try
			{
				if (dto == null) return BadRequest("Request parameters cannot be null");

				dto.DateFrom ??= DateTime.MinValue;
				dto.DateTo ??= DateTime.MaxValue;
				dto.ExamType ??= ExamType.Theory;

				var reportData = await GenerateTrainingCenterReportData(dto);
				if (reportData == null || reportData.Count == 0) return BadRequest("No exam data found");

				string centerName = "All Training Centers";
				if (dto.TrainingCenterId.HasValue && dto.TrainingCenterId != 0)
				{
					var trainingCenterResponse = await _trainingCenterService.GetById(dto.TrainingCenterId.Value);
					centerName = trainingCenterResponse?.Data?.BrandName ?? $"Center ID: {dto.TrainingCenterId}";
				}

				var pdfDocument = GenerateTrainingCenterReportPdf(reportData, dto, centerName);
				var pdfStream = pdfDocument.GeneratePdf();

				return File(pdfStream, "application/pdf", $"TrainingCenterReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Report generation error: {ex.Message}");
			}
		}

		private async Task<List<TrainingCenterApplicantDto>> GenerateTrainingCenterReportData(TrainingCenterParam dto)
		{
			try
			{
				// Avoid chained await access
				var licenseTypeList = await _licenseTypeService.GetList();
				var trainingCenterList = await _trainingCenterService.GetList();

				// No `.Data` access - just use the lists directly
				var licenseTypes = licenseTypeList.ToList() ?? new List<LicenseTypeDto>();
				var trainingCenters = trainingCenterList.ToList() ?? new List<TrainingCenterDto>();

				var reportData = new List<TrainingCenterApplicantDto>();

				// Date processing
				DateTime fromDate = dto.DateFrom ?? DateTime.MinValue;
				DateTime toDate = dto.DateTo ?? DateTime.MaxValue;
				if (fromDate > toDate) (fromDate, toDate) = (toDate, fromDate);

				// Fetch applicants based on Training Center
				IEnumerable<ApplicantDto> applicants;
				if (dto.TrainingCenterId.HasValue && dto.TrainingCenterId != 0)
				{
					var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId.Value);
					applicants = centerApplicants ?? Enumerable.Empty<ApplicantDto>();
				}
				else
				{
					var allApplicants = await _applicantService.GetList();
					applicants = allApplicants ?? Enumerable.Empty<ApplicantDto>();
				}

				// Filter by License Type
				if (dto.LicenseTypeId.HasValue && dto.LicenseTypeId != 0)
				{
					var licenseApplicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId.Value);
					if (licenseApplicants != null)
					{
						var licenseApplicantIds = new HashSet<int>(licenseApplicants.Select(x => x.ApplicantId));
						applicants = applicants.Where(a => licenseApplicantIds.Contains(a.ApplicantId));
					}
				}

				// Generate report data based on exam type
				if (dto.ExamType == ExamType.Theory)
				{
					var exams = await _examService.GetExamByDateRange(fromDate, toDate);
					if (exams != null)
					{
						reportData = ProcessTheoryExams(exams, applicants, licenseTypes, trainingCenters);
					}
				}
				else
				{
					var practicalExams = await _examPracticalService.GetExamByDateRange(fromDate, toDate);
					if (practicalExams != null)
					{
						reportData = ProcessPracticalExams(practicalExams, applicants, licenseTypes, trainingCenters);
					}
				}

				return reportData;
			}
			catch
			{
				return new List<TrainingCenterApplicantDto>();
			}
		}

		private List<TrainingCenterApplicantDto> ProcessTheoryExams(
			IEnumerable<ExamDto> exams,
			IEnumerable<ApplicantDto> applicants,
			List<LicenseTypeDto> licenseTypes,
			List<TrainingCenterDto> trainingCenters)
		{
			var applicantDict = applicants.ToDictionary(a => a.ApplicantId);
			var licenseTypeDict = licenseTypes?.ToDictionary(lt => lt.LicenseTypeId, lt => lt.Name) ?? new Dictionary<int, string>();
			var trainingCenterDict = trainingCenters?.ToDictionary(tc => tc.TrainingCenterId, tc => tc.BrandName) ?? new Dictionary<int, string>();

			return exams
				.Where(e => e.ThoeryExamType == ThoeryExamType.RealExam && applicantDict.ContainsKey(e.ApplicantId))
				.Select(e =>
				{
					var applicant = applicantDict[e.ApplicantId];
					return new TrainingCenterApplicantDto
					{
						FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
						Gender = applicant.Gender,
						ScheduleDay = EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						ScheduleMonth = EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						ScheduleYear = EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						RegistrationNumber = applicant.ApplicantId,
						ExamStatus = e.ExamStatus,
						Score = e.Score,
						LicenseTypeName = licenseTypeDict.GetValueOrDefault(applicant.LicenseTypeId, "N/A"),
						TrainingCenterName = trainingCenterDict.GetValueOrDefault(applicant.TrainingCenterId, "N/A")
					};
				}).ToList();
		}


		private List<TrainingCenterApplicantDto> ProcessPracticalExams(
			List<PracticalExamDto> exams,
			IEnumerable<ApplicantDto> applicants,
			List<LicenseTypeDto> licenseTypes,
			List<TrainingCenterDto> trainingCenters)
		{
			var applicantDict = applicants.ToDictionary(a => a.ApplicantId);
			var licenseTypeDict = licenseTypes?.ToDictionary(lt => lt.LicenseTypeId, lt => lt.Name) ?? new Dictionary<int, string>();
			var trainingCenterDict = trainingCenters?.ToDictionary(tc => tc.TrainingCenterId, tc => tc.BrandName) ?? new Dictionary<int, string>();

			return exams.Where(e => applicantDict.ContainsKey(e.ApplicantId))
				.Select(e =>
				{
					var applicant = applicantDict[e.ApplicantId];
					return new TrainingCenterApplicantDto
					{
						FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}".Trim(),
						Gender = applicant.Gender,
						ScheduleDay = EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						ScheduleMonth = EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						ScheduleYear = EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
						RegistrationNumber = applicant.ApplicantId,
						ExamStatus = e.ExamStatus,
						Score = e.Score,
						LicenseTypeName = licenseTypeDict.GetValueOrDefault(applicant.LicenseTypeId, "N/A"),
						TrainingCenterName = trainingCenterDict.GetValueOrDefault(applicant.TrainingCenterId, "N/A")
					};
				}).ToList();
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
						.PaddingBottom(10)
						.Text($"Training Center Exam Report - {trainingCenterName}")
						.FontSize(18)
						.SemiBold()
						.FontColor(Colors.Blue.Darken3);

					page.Content().Column(content =>
					{
						content.Item().Table(metadata =>
						{
							metadata.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn();
								columns.RelativeColumn();
							});

							metadata.Cell().Border(0.5f).Padding(5).Text("Report Date:").Bold();
							metadata.Cell().Border(0.5f).Padding(5).Text($"{DateTime.Now:yyyy-MM-dd}");
							metadata.Cell().Border(0.5f).Padding(5).Text("Period:");
							metadata.Cell().Border(0.5f).Padding(5).Text($"{request.DateFrom:yyyy-MM-dd} to {request.DateTo:yyyy-MM-dd}");
							metadata.Cell().Border(0.5f).Padding(5).Text("Exam Type:");
							metadata.Cell().Border(0.5f).Padding(5).Text(request.ExamType.ToString());
							if (request.LicenseTypeId != 0)
							{
								metadata.Cell().Border(0.5f).Padding(5).Text("License Type:");
								metadata.Cell().Border(0.5f).Padding(5).Text(request.LicenseTypeId.ToString());
							}
						});

						content.Item().PaddingTop(15).Text("Summary Statistics").FontSize(14).Bold();
						content.Item().Table(summary =>
						{
							summary.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn(3);
								columns.RelativeColumn(2);
							});

							summary.Header(header =>
							{
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Exam Status").Bold();
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Count").Bold();
							});

							var statusGroups = reportData.GroupBy(x => x.ExamStatus);
							foreach (var group in statusGroups)
							{
								summary.Cell().Border(0.5f).Padding(5).Text(group.Key.ToString());
								summary.Cell().Border(0.5f).Padding(5).Text(group.Count().ToString());
							}

							summary.Cell().Border(0.5f).Background(Colors.Grey.Lighten3).Padding(5).Text("Total").Bold();
							summary.Cell().Border(0.5f).Background(Colors.Grey.Lighten3).Padding(5).Text(reportData.Count.ToString()).Bold();
						});

						content.Item().PaddingTop(15).Text("Applicant Details").FontSize(14).Bold();
						content.Item().Table(details =>
						{
							details.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn(2.5f);
								columns.RelativeColumn(1.2f);
								columns.RelativeColumn(1.8f);
								columns.RelativeColumn(2f);
								columns.RelativeColumn(1.2f);
								columns.RelativeColumn(1.2f);
								columns.RelativeColumn(1.5f);
								columns.RelativeColumn(1.2f);
							});

							details.Header(header =>
							{
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Name");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Gender");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("License Type");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Training Center");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Status");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Score");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Exam Date (EC)");
								header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("Reg No");
							});

							foreach (var applicant in reportData.OrderBy(a => a.FullName))
							{
								details.Cell().Border(0.5f).Padding(5).Text(applicant.FullName);
								details.Cell().Border(0.5f).Padding(5).Text(applicant.Gender.ToString());
								details.Cell().Border(0.5f).Padding(5).Text(applicant.LicenseTypeName);
								details.Cell().Border(0.5f).Padding(5).Text(applicant.TrainingCenterName);
								details.Cell().Border(0.5f).Padding(5).Text(applicant.ExamStatus.ToString());

								details.Cell().Border(0.5f).Padding(5).Text(text =>
								{
									if (applicant.Score.HasValue)
									{
										var scoreColor = applicant.Score >= 75 ? Colors.Green.Darken3 :
													   applicant.Score >= 50 ? Colors.Orange.Darken3 :
													   Colors.Red.Darken3;
										text.Span(applicant.Score.Value.ToString("0.00")).FontColor(scoreColor).Bold();
									}
									else
									{
										text.Span("N/A").FontColor(Colors.Grey.Medium);
									}
								});

								details.Cell().Border(0.5f).Padding(5)
									.Text($"{applicant.ScheduleDay}/{applicant.ScheduleMonth}/{applicant.ScheduleYear}");
								details.Cell().Border(0.5f).Padding(5).Text(applicant.RegistrationNumber.ToString());
							}
						});
					});

					page.Footer()
						.AlignCenter()
						.Text(text =>
						{
							text.Span("Page ").FontSize(10);
							text.CurrentPageNumber().FontSize(10);
							text.Span(" of ").FontSize(10);
							text.TotalPages().FontSize(10);
							text.Span(" | Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")).FontSize(10);
						});
				});
			});
		}

		public class TrainingCenterApplicantDto
		{
			public string FullName { get; set; }
			public Gender Gender { get; set; }
			public int ScheduleDay { get; set; }
			public int ScheduleMonth { get; set; }
			public int ScheduleYear { get; set; }
			public decimal? Score { get; set; }
			public int RegistrationNumber { get; set; }
			public ExamStatus ExamStatus { get; set; }
			public bool Description { get; set; }
			public string LicenseTypeName { get; set; }
			public string TrainingCenterName { get; set; }
		}
	}
}