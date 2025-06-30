using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
//using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.PlateNumberDto;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.VMSServices.VMSSettingServices;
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
    public class PlateReportController : ControllerBase
    {
        private readonly IPlateNumberIssuanceService _PlateNumberService;
        private readonly IUserService _userService;
        private readonly IMajorService _majorService;

        public PlateReportController(IPlateNumberIssuanceService PlateNumberService, IUserService userService, IMajorService majorService)
        {
            _PlateNumberService = PlateNumberService;
            _userService = userService;
            _majorService=majorService;
        }
        [HttpPost("PlateIssuance-report")]
        public async Task<IActionResult> GetPlateReport(PlateNumberParamsDto parameterDto)
        {
            // Fetch all plates
            var allPlates = await _PlateNumberService.GetList();

            // Fetch MajorId if MajorCode is provided
            int? majorId = null;
            if (!string.IsNullOrEmpty(parameterDto.MajorCode))
            {
                majorId = await _majorService.GetMajorIdByCodeAsync(parameterDto.MajorCode);
            }

            // Filter plates based on criteria
            var filteredPlate = allPlates
     .Where(p => p.IsChanginingPlate == false) // Always filter by IsChanginingPlate = false
     .Where(p =>
         !parameterDto.TemporaryOrPermanent.HasValue ||
         p.IsTemporary == (parameterDto.TemporaryOrPermanent.Value == TemporaryOrPermanent.Temporary))
     .Where(p =>
         (parameterDto.FromDate.HasValue && parameterDto.UpToDate.HasValue
             ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
             : parameterDto.FromDate.HasValue
                 ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
                 : parameterDto.UpToDate.HasValue
                     ? p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
                     : true) &&
         (string.IsNullOrEmpty(parameterDto.UserName) ||
             string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&
         (!majorId.HasValue || p.MajorId == majorId.Value)) // Filter by MajorId if provided
     .OrderBy(p => p.VehicleRegistrationId)
     .ToList();
            // Handle empty results
            if (!filteredPlate.Any())
            {
                filteredPlate = new List<PlateNumberIssuanceDto>();
            }

            // Prepare the list of filtered vehicles
            List<PlateNumberReadModelDto> list = new();
            foreach (var vehicle in filteredPlate)
            {
                var orderRead = new PlateNumberReadModelDto
                {
                    UserName = vehicle.CreatedBy,
                    FullPlateNumber = vehicle.FullPlateNumber,
                    CreatedDate = vehicle.CreatedDate,
                    VehicleRegistrationId = vehicle.VehicleRegistrationId ?? 0,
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

        private static IDocument GenerateReportPdf(List<PlateNumberReadModelDto> vehicleReadModels, PlateNumberParamsDto request)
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
                        .Text("New Plate Number Issuance Report")
                        .FontSize(18)
                        .SemiBold()
                        .FontColor(Colors.BlueGrey.Lighten4);

                    page.Content().Column(content =>
                    {
                        string dateRangeText = GetDateRangeText(request.FromDate, request.UpToDate);
                        if (!string.IsNullOrEmpty(dateRangeText))
                        {
                            content.Item().Text(dateRangeText).FontSize(14).AlignCenter();
                        }

                        content.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").FontSize(12).Bold();
                        content.Item().Text($"From: {ToEthiopianDate(request.FromDate)}").FontSize(12);
                        content.Item().Text($"To: {ToEthiopianDate(request.UpToDate)}").FontSize(12);
                        content.Item().PaddingVertical(10).Text(
                            $"Temporary or permanent: {(request.TemporaryOrPermanent.HasValue ? request.TemporaryOrPermanent.ToString() : "All")}"
                        ).FontSize(14).Bold();

                        content.Item().PaddingVertical(10).Text("Plate Number Created By and Created Date Details").FontSize(14).Bold();
                        content.Item().PaddingVertical(10).Text($"Created By: {request.UserName}").FontSize(14).Bold();

                        if (!vehicleReadModels.Any())
                        {
                            content.Item().Text("No data found for the specified criteria.").FontSize(12).Italic();
                        }
                        else
                        {
                            content.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1); // Role Number
                                    columns.RelativeColumn(2); // Vehicle ID
                                    columns.RelativeColumn(2); // Plate Number
                                    columns.RelativeColumn(2); // Created By
                                    columns.RelativeColumn(2); // Created Date
                                });

                                // Table Header
                                table.Header(header =>
                                {
                                    header.Cell().Text("No.").FontSize(10).Bold();
                                    header.Cell().Text("Vehicle ID").FontSize(10).Bold();
                                    header.Cell().Text("Plate Number").FontSize(10).Bold();
                                    header.Cell().Text("Created By").FontSize(10).Bold();
                                    header.Cell().Text("Created Date").FontSize(10).Bold();
                                });

                                // Table Rows
                                int roleNumber = 1;
                                foreach (var vehicle in vehicleReadModels)
                                {
                                    table.Cell().Text(roleNumber.ToString()).FontSize(10); // Role Number
                                    table.Cell().Text(vehicle.VehicleRegistrationId.ToString()).FontSize(10);
                                    table.Cell().Text(vehicle.FullPlateNumber ?? "N/A").FontSize(7);
                                    table.Cell().Text(vehicle.UserName ?? "N/A").FontSize(10);
                                    table.Cell().Text(ToEthiopianDate(vehicle.CreatedDate)).FontSize(7);
                                    roleNumber++;
                                }
                            });
                        }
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