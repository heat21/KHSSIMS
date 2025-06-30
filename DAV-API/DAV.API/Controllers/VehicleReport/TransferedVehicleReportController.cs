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
    public class TransferedReportController : ControllerBase
    {
        private readonly IVehicleRegistrationService _vehicleService;
        private readonly IUserService _userService;

        public TransferedReportController(IVehicleRegistrationService vehicleService, IUserService userService)
        {
            _vehicleService = vehicleService;
            _userService = userService;
        }
        [HttpPost("vehicleTransfer-report")]
        public async Task<IActionResult> GetPaymentReport(NewVehicleDto parameterDto)
        {
           

            var allVehicles = await _vehicleService.GetList();

            var filteredVehicles = allVehicles
       .Where(p => p.IsTransfered.HasValue && p.IsTransfered == true) // Handle nullable bool properly
       .Where(p =>
           (!parameterDto.VehicleSourceType.HasValue || p.VehicleSourceType.Equals(parameterDto.VehicleSourceType.Value)) // Fix enum comparison
           &&
           (
               (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
                   ? p.TransferedDate >= parameterDto.FromDate.Value.Date && p.TransferedDate<= parameterDto.UpDate.Value.Date
                   : parameterDto.FromDate.HasValue
                       ? p.TransferedDate == parameterDto.FromDate.Value.Date
                       : parameterDto.UpDate.HasValue
                           ? p.TransferedDate <= parameterDto.UpDate.Value.Date
                           : true
               )
           ) &&
           (string.IsNullOrEmpty(parameterDto.UserName) ||
               string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase))
       )
       .OrderBy(p => p.VehicleRegistrationId)
       .ToList();


            if (!filteredVehicles.Any())
            {
                return NotFound("No vehicles found for the specified criteria.");
            }

            List<NewVehicleReadModel> list = new();
            foreach (var vehicle in filteredVehicles)
            {
                var orderRead = new NewVehicleReadModel
                {
                    CreatedBy = vehicle.CreatedBy,
                    ChasisNumber = vehicle.ChassisNumber,
                    EnginNumber = vehicle.EngineNumber,
                    CreatedDate = vehicle.TransferedDate,
                    VehicleId = vehicle.VehicleRegistrationId,
                };
                list.Add(orderRead);
            }

            var pdfDocument = GenerateReportPdf(list, parameterDto);
            var pdfStream = pdfDocument.GeneratePdf();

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

        private static IDocument GenerateReportPdf(List<NewVehicleReadModel> vehicleReadModels, NewVehicleDto request)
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
                        .Text("Vehicle Transfer Report")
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

                        content.Item().PaddingVertical(10).Text("Transfered Vehicle by Created By and Created Date Details").FontSize(14).Bold();
                        //content.Item().PaddingVertical(10).Text($"Vehicle Source Type: {request.VehicleSourceType}").FontSize(14).Bold();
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
                                header.Cell().Text("Chassis Number").FontSize(10).Bold();
                                header.Cell().Text("Engine Number").FontSize(10).Bold();
                                header.Cell().Text("Created By").FontSize(10).Bold();
                                header.Cell().Text("Created Date").FontSize(10).Bold();
                            });

                            // Table Rows
                            int roleNumber = 1;
                            foreach (var vehicle in vehicleReadModels)
                            {
                                table.Cell().Text(roleNumber.ToString()).FontSize(10); // Role Number
                                table.Cell().Text(vehicle.VehicleId.ToString()).FontSize(10);
                                table.Cell().Text(vehicle.ChasisNumber ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.EnginNumber ?? "N/A").FontSize(7);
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