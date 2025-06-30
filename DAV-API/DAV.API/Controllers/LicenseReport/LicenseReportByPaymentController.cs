using Azure.Core;
using DAV.Application.Dtos.ReportDtos.ApplicantReport;
using DAV.Application.Dtos.ReportDtos.LicenseReport;
using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common;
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
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/reports")]
    [ApiController]
    public class LicenseReportByPaymentController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IPaymentOrderTypeService _paymentOrderTypeService;
        private readonly IPaymentOrderService _paymentOrderService;

        public LicenseReportByPaymentController(ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            IPaymentOrderTypeService paymentOrderTypeService,
            IPaymentOrderService paymentOrderService)
        {
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _paymentOrderTypeService = paymentOrderTypeService;
            _paymentOrderService = paymentOrderService;
        }
		[HttpPost("license-payment-report")]
		public async Task<IActionResult> GetPaymentReport([FromBody] LicensePaymentReportParamDto? parameterDto)
		{
			parameterDto ??= new LicensePaymentReportParamDto();
			ProcessDateComponents(parameterDto);

			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var allPaymentOrders = await _paymentOrderService.GetList();
			var allLicenses = await _licenseService.GetList();
			var licenseTypes = await _licenseTypeService.GetList();
			var paymentOrderTypes = await _paymentOrderTypeService.GetList();

			var query = from payment in allPaymentOrders
						where payment.PaymentCategory == PaymentCategory.License // Main category filter
						join license in allLicenses on payment.PaymentOrderId equals license.PaymentOrderId
						join paymentType in paymentOrderTypes on payment.PaymentOrderTypeId equals paymentType.PaymentOrderTypeId
						select new { Payment = payment, License = license, PaymentType = paymentType };

			var filteredData = query
				.Where(x =>
					// Date filtering
					(!parameterDto.FromDate.HasValue || x.Payment.CreatedDate.Date >= parameterDto.FromDate.Value.Date) &&
					(!parameterDto.UpDate.HasValue || x.Payment.CreatedDate.Date <= parameterDto.UpDate.Value.Date) &&

					// License type filter
					(parameterDto.LicenseTypeId == null || x.License.LicenseTypeId == parameterDto.LicenseTypeId) &&

					// Payment type filter
					(parameterDto.PaymentOrderTypeId == null || x.Payment.PaymentOrderTypeId == parameterDto.PaymentOrderTypeId) &&

					// Gender filter
					(parameterDto.Gender == null || x.License.Gender == parameterDto.Gender) &&

					// Username filter
					(string.IsNullOrWhiteSpace(parameterDto.UserName) ||
					 (x.Payment.CreatedBy != null &&
					  x.Payment.CreatedBy.Equals(parameterDto.UserName, StringComparison.OrdinalIgnoreCase)))
				)
				.OrderBy(x => x.Payment.CreatedDate)
				.ToList();

			var reportData = new List<LicensePaymentReportReadDto>();
			int rollNumber = 1;

			foreach (var item in filteredData)
			{
				var payment = item.Payment;
				var license = item.License;

				var fullName = $"{license.FirstName} {license.MiddleName} {license.LastName}".Trim();

				reportData.Add(new LicensePaymentReportReadDto
				{
					RollNumber = rollNumber++,
					LicenseId = license.LicenseId,
					FullName = string.IsNullOrWhiteSpace(fullName) ? "N/A" : fullName,
					Gender = license.Gender.ToString(),
					LicenseType = licenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == license.LicenseTypeId)?.Name ?? "N/A",
					PaymentOrderType = paymentOrderTypes
						.FirstOrDefault(pot => pot.PaymentOrderTypeId == payment.PaymentOrderTypeId)?.Description ?? "N/A",
					CreatedBy = payment.CreatedBy,
					CreatedDate = payment.CreatedDate
				});
			}

			if (!reportData.Any())
				return BadRequest("No data found for the specified criteria.");

			var pdfDocument = GenerateReportPdf(reportData, parameterDto);
			var pdfStream = pdfDocument.GeneratePdf();

			return File(pdfStream, "application/pdf", "IntegratedLicensePaymentReport.pdf");
		}
		private void ProcessDateComponents(LicensePaymentReportParamDto parameterDto)
        {
            // Process From Date components
            if (!parameterDto.FromDate.HasValue &&
                parameterDto.FromDay.HasValue &&
                parameterDto.FromMonth.HasValue &&
                parameterDto.FromYear.HasValue)
            {
                try
                {
                    parameterDto.FromDate = new DateTime(
                        parameterDto.FromYear.Value,
                        parameterDto.FromMonth.Value,
                        parameterDto.FromDay.Value);
                }
                catch (ArgumentOutOfRangeException)
                {
                    ModelState.AddModelError("FromDate", "Invalid date components");
                }
            }

            // Process Up Date components
            if (!parameterDto.UpDate.HasValue &&
                parameterDto.UpDay.HasValue &&
                parameterDto.UpMonth.HasValue &&
                parameterDto.UpYear.HasValue)
            {
                try
                {
                    parameterDto.UpDate = new DateTime(
                        parameterDto.UpYear.Value,
                        parameterDto.UpMonth.Value,
                        parameterDto.UpDay.Value);
                }
                catch (ArgumentOutOfRangeException)
                {
                    ModelState.AddModelError("UpDate", "Invalid date components");
                }
            }

            if (!ModelState.IsValid)
            {
                throw new BadHttpRequestException("Invalid date parameters");
            }
        }

        private static string ToEthiopianDate(DateTime? gregorianDate)
        {
            if (!gregorianDate.HasValue)
                return " ";
            return XAPI.EthiopicDateTime.GetEthiopicDate(
                gregorianDate.Value.Day,
                gregorianDate.Value.Month,
                gregorianDate.Value.Year);
        }

        private static IDocument GenerateReportPdf(List<LicensePaymentReportReadDto> data, LicensePaymentReportParamDto parameters)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header()
                        .AlignCenter()
                        .Text("Integrated License Payment Report")
                        .FontSize(16).Bold();

                    page.Content().Column(content =>
                    {
                        content.Item().PaddingBottom(10).Column(col =>
                        {
                            col.Item().Text($"Report Period: {DateTime.Now:yyyy-MM-dd}");
                            col.Item().Text($"Date Range: {parameters.FromDate?.ToString("yyyy-MM-dd") ?? "All"} - {parameters.UpDate?.ToString("yyyy-MM-dd") ?? "All"}");
                        });

                        content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
                        content.Item().Text($"From: {ToEthiopianDate(parameters.FromDate)}").FontSize(12);
                        content.Item().Text($"To: {ToEthiopianDate(parameters.UpDate)}").FontSize(12);

                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(2.5f, Unit.Centimetre);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Roll No");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("License ID");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Full Name");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Gender");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("License Type");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Payment Type");
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3).AlignCenter().Text("Created Date");
                            });

                            foreach (var item in data)
                            {
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(item.RollNumber.ToString());
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(item.LicenseId.ToString());
                                table.Cell().Border(1).Padding(5).AlignLeft().Text(item.FullName);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(item.Gender);
                                table.Cell().Border(1).Padding(5).AlignLeft().Text(item.LicenseType);
                                table.Cell().Border(1).Padding(5).AlignLeft().Text(item.PaymentOrderType);
                                table.Cell().Border(1).Padding(5).AlignCenter().Text(ToEthiopianDate(item.CreatedDate));
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.CurrentPageNumber().FontSize(10);
                            text.Span(" / ").FontSize(10);
                            text.TotalPages().FontSize(10);
                        });
                });
            });
        }
    }

    public class LicensePaymentReportParamDto
    {
        [Display(Name = "From Date")]
        public DateTime? FromDate { get; set; }
        [Display(Name = "Up Date")]
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int? FromYear { get; set; }

        [Display(Name = "License Type ID")]
        public int? LicenseTypeId { get; set; }
        public int? PaymentOrderTypeId { get; set; }

        [Display(Name = "Gender")]
        public Gender? Gender { get; set; }
        [Display(Name = "Payment Category")]
        public PaymentCategory? PaymentCategory { get; set; }

        [Display(Name = "Payment Sub-Category")]
        public PaymentSubCategory? PaymentSubCategory { get; set; }

        [Display(Name = "User Name")]
        public string? UserName { get; set; }
    }

    public class LicensePaymentReportReadDto
    {
        public int RollNumber { get; set; }
        public int? LicenseId { get; set; }
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public string? LicenseType { get; set; }
        public string? PaymentOrderType { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}