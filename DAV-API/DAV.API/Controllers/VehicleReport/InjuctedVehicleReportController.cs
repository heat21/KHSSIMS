using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Domain.ReadModel;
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
    [Route("api/reports")]
    [ApiController]
    public class InjunctionReportController : ControllerBase
    {
        private readonly IVehicleInjunctionService _injunctionService;
        private readonly IUserService _userService;

        public InjunctionReportController(IVehicleInjunctionService injunctionService, IUserService userService)
        {
            _injunctionService = injunctionService;
            _userService = userService;
        }
        [HttpPost("Injunction-report")]
        public async Task<IActionResult> GetPaymentReport(InunctionVehicleDto parameterDto)
        {
            // Validate input parameters
            if (parameterDto == null)
            {
                return BadRequest("Invalid request parameters.");
            }

            // Retrieve the vehicle list once
            var allVehicles = await _injunctionService.GetList();

            // Filter vehicles based on the criteria, including CreatedBy
            
     var filteredVehicles = allVehicles
    .Where(p =>
        (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
             ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
             : parameterDto.FromDate.HasValue
                 ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
                 : parameterDto.UpDate.HasValue
                     ? p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
                     : true
         ) &&
    (
            !parameterDto.InjunctionStatus.HasValue || // If no InjunctionStatus is set, we skip the filter for it.
            (p.InjunctionStatus.HasValue &&
             (InjunctionStatus)p.InjunctionStatus.Value == (InjunctionStatus)parameterDto.InjunctionStatus.Value)
        ) &&
        (string.IsNullOrEmpty(parameterDto.UserName) ||
         string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&
        (
            // At least one InjunctionStatus condition must match.
            (!parameterDto.InjunctionStatus.HasValue) || // If no InjunctionStatus is set, skip this check.
            (p.InjunctionStatus.HasValue &&
             ((InjunctionStatus)p.InjunctionStatus.Value == InjunctionStatus.Injunction && p.IsInjunctionApproved.GetValueOrDefault()) ||
              (InjunctionStatus)p.InjunctionStatus.Value == InjunctionStatus.InjunctionLifted && !p.IsInjunctionApproved.GetValueOrDefault())
        )
    )
    .OrderBy(p => p.VehicleInjunctionId)
    .ToList();




            // Check if any vehicles match the criteria
            if (!filteredVehicles.Any())
            {
                return NotFound("No vehicles found for the specified criteria.");
            }

            // Prepare the list of filtered vehicles
            List<InjuctedVehicleReadModel> list = new();
            foreach (var vehicle in filteredVehicles)
            {
                var orderRead = new InjuctedVehicleReadModel
                {
                    CreatedBy = vehicle.CreatedBy,
                    InjunctionLetter = vehicle.InjunctionLetterNumber,
                    InjunctionLiftedLetter = vehicle.InjunctionLiftedReferenceNumber,
                    CreatedDate = vehicle.CreatedDate,
                    VehicleId = vehicle.VehicleRegistrationId,
                    InjunctionStatus = (InjunctionStatus)vehicle.InjunctionStatus
                };
                list.Add(orderRead);
            }

            // Generate the PDF report
            var pdfDocument = GenerateReportPdf(list, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

            // Return the PDF as a file response
            return File(pdfStream, "application/pdf", "VehicleReport.pdf");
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

        private static IDocument GenerateReportPdf(List<InjuctedVehicleReadModel> vehicleReadModels, InunctionVehicleDto request)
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
                        .Text("Injunction Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.BlueGrey.Lighten4);

                    page.Content().Column(content =>
                    {
                        string dateRangeText = GetDateRangeText(request.FromDate, request.UpDate);
                        if (!string.IsNullOrEmpty(dateRangeText))
                        {
                            content.Item().Text(dateRangeText).FontSize(14).AlignCenter();
                        }

                        content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
                        content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
                        content.Item().Text($"To: {ToEthiopianDate(request.UpDate)}").FontSize(12);

                        content.Item().PaddingVertical(10).Text("Injunction Vehicle by Created By and Created Date Details").FontSize(14).Bold();
                        content.Item().PaddingVertical(10).Text($"Injunction Type: {request.InjunctionStatus}").FontSize(14).Bold();
                        content.Item().PaddingVertical(10).Text($"Created By: {request.UserName}").FontSize(14).Bold();

                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Role Number
                                columns.RelativeColumn(2); // Vehicle ID
                                columns.RelativeColumn(2); // Chassis Number
                                columns.RelativeColumn(2); // Engine Number
                                columns.RelativeColumn(2); // Created By
                                columns.RelativeColumn(2); // Created Date
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Text("No.").FontSize(10).Bold();
                                header.Cell().Text("Vehicle ID").FontSize(10).Bold();
                                header.Cell().Text("Letter Number").FontSize(10).Bold();
                                header.Cell().Text("Injunction Lifte Reference").FontSize(10).Bold();
                                header.Cell().Text("Created By").FontSize(10).Bold();
                                header.Cell().Text("Created Date").FontSize(10).Bold();
                            });

                            // Table Rows
                            int roleNumber = 1;
                            foreach (var vehicle in vehicleReadModels)
                            {
                                table.Cell().Text(roleNumber.ToString()).FontSize(10); // Role Number
                                table.Cell().Text(vehicle.VehicleId.ToString()).FontSize(10);
                                table.Cell().Text(vehicle.InjunctionLetter ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.InjunctionLiftedLetter ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.CreatedBy ?? "N/A").FontSize(10);
                                table.Cell().Text(ToEthiopianDate(vehicle.CreatedDate)).FontSize(7);
                                roleNumber++;
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated by Vehicle Management System ").FontSize(10);
                            text.CurrentPageNumber().FontSize(10);
                            text.Span(" / ");
                            text.TotalPages().FontSize(10);
                        });
                });
            });
        }
    }
}