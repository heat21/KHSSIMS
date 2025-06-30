using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LicenseReport
{
	[Route("api/[controller]")]
	[ApiController]
	public class LicenseTransferOutRepController : ControllerBase
	{
		private readonly ILicenseService _licenseService;
		private readonly ILicenseTypeService _licenseTypeService;
		private readonly ILicenseLevelService _licenseLevelService;

		public LicenseTransferOutRepController(
			ILicenseService licenseService,
			ILicenseTypeService licenseTypeService,
			ILicenseLevelService licenseLevelService)
		{
			_licenseService = licenseService;
			_licenseTypeService = licenseTypeService;
			_licenseLevelService = licenseLevelService;
		}

		[HttpPost("transfer-license-report")]
		public async Task<IActionResult> GenerateLicenseReport([FromBody] LicenseTransferParam? parameters)
		{
			// Initialize parameters if null
			parameters ??= new LicenseTransferParam();

			// Base query with transferred filter
			var licenses = (await _licenseService.GetList())
				.Where(l => l.IsTransfered==true) // Correct property name (check if it's IsTransferred or IsTransfered in your entity)
				.AsQueryable();

			// Apply LicenseType filter
			if (parameters.LicenseTypeId.HasValue)
			{
				licenses = licenses.Where(l => l.LicenseTypeId == parameters.LicenseTypeId);
			}

			// Apply date filters
			if (parameters.FromDate.HasValue)
			{
				var fromDate = parameters.FromDate.Value.Date;
				licenses = licenses.Where(l => l.TransferedDate >= fromDate); // Correct property name
			}

			if (parameters.UpDate.HasValue)
			{
				var toDate = parameters.UpDate.Value.Date.AddDays(1).AddTicks(-1);
				licenses = licenses.Where(l => l.TransferedDate <= toDate); // Correct property name
			}

			var filteredLicenses = licenses.ToList();

			// Get reference data
			var licenseTypes = await _licenseTypeService.GetList();
			var licenseLevels = await _licenseLevelService.GetList();

			// Transform data for report
			var reportData = filteredLicenses.Select(l => new LicenseTransferModel
			{
				LicenseId = l.LicenseId,
				FullName = $"{l.FirstName} {l.MiddleName} {l.LastName}".Trim(),
				Type = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == l.LicenseTypeId)?.Name ?? "N/A",
				Level = l.LicenseLevelId.HasValue
					? licenseLevels.FirstOrDefault(ll => ll.LicenseLevelId == l.LicenseLevelId)?.Name ?? "N/A"
					: "N/A",
				Count = 1
			}).ToList();

			// Generate PDF
			var pdfDocument = GenerateReportPdf(reportData);
			var pdfStream = pdfDocument.GeneratePdf();
			return File(pdfStream, "application/pdf", "TransferLicensesReport.pdf");
		}

		private static Document GenerateReportPdf(List<LicenseTransferModel> data)
		{
			return Document.Create(container =>
			{
				container.Page(page =>
				{
					page.Size(PageSizes.A4);
					page.Margin(2, Unit.Centimetre);
					page.PageColor(Colors.White);
					page.DefaultTextStyle(x => x.FontSize(10));

					// Header
					page.Header()
						.AlignCenter()
						.Text("Transferred Licenses Report")
						.FontSize(18)
						.Bold();

					// Content
					page.Content().Column(column =>
					{
						// Summary
						column.Item().Text($"Total Licenses: {data.Count}")
							.FontSize(12)
							.Bold();

						// Detailed Table
						column.Item().Table(table =>
						{
							// Define columns
							table.ColumnsDefinition(columns =>
							{
								columns.RelativeColumn(1);  // ID
								columns.RelativeColumn(3);  // Name
								columns.RelativeColumn(2);  // Type
								columns.RelativeColumn(2);  // Level
							});

							// Table Header
							table.Header(header =>
							{
								header.Cell().Text("License ID").Bold();
								header.Cell().Text("Full Name").Bold();
								header.Cell().Text("Type").Bold();
								header.Cell().Text("Level").Bold();
							});

							// Table Rows
							foreach (var item in data)
							{
								table.Cell().Text(item.LicenseId.ToString());
								table.Cell().Text(item.FullName);
								table.Cell().Text(item.Type);
								table.Cell().Text(item.Level);
							}
						});
					});
				});
			});
		}
	}

	public class LicenseTransferModel
	{
		public int LicenseId { get; set; }
		public string? FullName { get; set; }
		public string? Type { get; set; }
		public string? Level { get; set; }
		public int Count { get; set; }
	}

	public class LicenseTransferParam
	{
		public int? LicenseTypeId { get; set; }
		public DateTime? FromDate { get; set; }
		public DateTime? UpDate { get; set; }
	}
}