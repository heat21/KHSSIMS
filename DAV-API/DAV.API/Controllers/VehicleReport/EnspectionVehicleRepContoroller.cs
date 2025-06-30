using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
using DAV.Application.Dtos.Settings;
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
    public class EnspectionVehicleRepController : ControllerBase
    {
        private readonly IVehicleInspectionService _VehicleInspectionService;
        private readonly IVehicleInspectionReasonService _VehicleInspectionReasonService;

        public EnspectionVehicleRepController(IVehicleInspectionService vehicleInspectionService, IVehicleInspectionReasonService vehicleInspectionReasonService)
        {
            _VehicleInspectionService = vehicleInspectionService;
            _VehicleInspectionReasonService = vehicleInspectionReasonService;
        }

        [HttpPost("inspection-report")]
        public async Task<IActionResult> GetInspectionReport(EnspectionParamDto parameterDto)
        {
            
            // Retrieve the list of all inspected vehicles
            var allInspected = await _VehicleInspectionService.GetList();
    var filteredVehicles = allInspected
    .Where(p =>
        (parameterDto.FromDate.HasValue && parameterDto.UpToDate.HasValue
             ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
             : parameterDto.FromDate.HasValue
                 ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
                 : parameterDto.UpToDate.HasValue
                     ? p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
                     : true
         ) 
    )
    .ToList();

            // Filter vehicles based on the provided date range


            if (!filteredVehicles.Any())
            {
                return BadRequest("No vehicles found for the specified criteria.");
            }

            // Define constants for inspection reason IDs
            const int NewPlateAssignedId = 166;
            const int CodeChangeId = 167;
            const int PlateChangeId = 168;
            const int EngineChangeId = 169;
            const int BodyChangeId = 258;

            // Count occurrences of each inspection reason ID
            var inspectionCounts = new
            {
                NewPlateAssignedCount = filteredVehicles.Count(v => v.VehicleInspectionReasonId == NewPlateAssignedId),
                CodeChangeCount = filteredVehicles.Count(v => v.VehicleInspectionReasonId == CodeChangeId),
                PlateChangeCount = filteredVehicles.Count(v => v.VehicleInspectionReasonId == PlateChangeId),
                EngineChangeCount = filteredVehicles.Count(v => v.VehicleInspectionReasonId == EngineChangeId),
                BodyChangeCount = filteredVehicles.Count(v => v.VehicleInspectionReasonId == BodyChangeId)
            };

            // Create a detailed report for each vehicle
            var reportList = filteredVehicles.Select(v => new EnspectionReadModelDto
            {
                NewPlateAssigned = v.VehicleInspectionReasonId == NewPlateAssignedId ? "Yes" : "No",
                CodeChange = v.VehicleInspectionReasonId == CodeChangeId ? "Yes" : "No",
                PlateChange = v.VehicleInspectionReasonId == PlateChangeId ? "Yes" : "No",
                EngineChange = v.VehicleInspectionReasonId == EngineChangeId ? "Yes" : "No",
                BodyChange = v.VehicleInspectionReasonId == BodyChangeId ? "Yes" : "No",
                VehicleInspectionReason = _VehicleInspectionReasonService.GetList()
                    .Result.FirstOrDefault(r => r.VehicleInspectionReasonId == v.VehicleInspectionReasonId)?.LocalLanguageDescription ?? "N/A",
                UserName = v.CreatedBy,
                CreatedDate = v.CreatedDate
            }).ToList();

            var pdfDocument = GenerateReportPdf(reportList, parameterDto, inspectionCounts);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", "InspectionReport.pdf");
        }

        private static string ToEthiopianDate(DateTime? gregorianDate)
        {
            if (!gregorianDate.HasValue)
                return "N/A"; // Placeholder for null dates
            return XAPI.EthiopicDateTime.GetEthiopicDate(gregorianDate.Value.Day, gregorianDate.Value.Month, gregorianDate.Value.Year);
        }


        private IDocument GenerateReportPdf(List<EnspectionReadModelDto> reportList, EnspectionParamDto parameterDto, dynamic inspectionCounts)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);

                    page.Content().Column(col =>
                    {
                        col.Item().Text("Inspection Report").FontSize(20).Bold().AlignCenter();

                        // Build date range text based on provided parameters
                        string dateRangeText = GetDateRangeText(parameterDto.FromDate, parameterDto.UpToDate);
                        if (!string.IsNullOrEmpty(dateRangeText))
                        {
                            col.Item().Text(dateRangeText).FontSize(14).AlignCenter();
                        }

                        col.Item().Text($"Generated on: {ToEthiopianDate(DateTime.Now)}").FontSize(10).AlignCenter();
                        col.Spacing(10);

                        // Rest of the PDF content remains the same
                        col.Item().Text("Detailed Report").FontSize(16).Bold();
                        col.Item().Table(table =>
                        {
                            // Define table columns
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Roll Number
                                columns.RelativeColumn(3); // Inspection Reason
                                columns.RelativeColumn(1); // Amount
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text("Roll Number").FontSize(12).Bold();
                                header.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text("Inspection Reason").FontSize(12).Bold();
                                header.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text("Amount").FontSize(12).Bold();
                            });

                            // Add table rows with borders
                            AddTableRow(table, "1", "New Plates Assigned / ሓድሽ ታርጋ", inspectionCounts.NewPlateAssignedCount);
                            AddTableRow(table, "2", "Code Changes / ኣገልግሎት ለውጢ", inspectionCounts.CodeChangeCount);
                            AddTableRow(table, "3", "Plate Changes / ሰሊዳ ለውጢ", inspectionCounts.PlateChangeCount);
                            AddTableRow(table, "4", "Engine Changes / ሞተር ለውጢ", inspectionCounts.EngineChangeCount);
                            AddTableRow(table, "5", "Body Changes / ኣካል ለውጢ", inspectionCounts.BodyChangeCount);

                            // Add total row with borders
                            table.Cell().ColumnSpan(2).Border(1).BorderColor(Colors.Black).AlignRight().Text("Total Amount").FontSize(12).Bold();
                            table.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text($"{inspectionCounts.NewPlateAssignedCount + inspectionCounts.CodeChangeCount + inspectionCounts.PlateChangeCount + inspectionCounts.EngineChangeCount + inspectionCounts.BodyChangeCount}").FontSize(12).Bold();
                        });
                    });
                });
            });
        }
        private string GetDateRangeText(DateTime? fromDate, DateTime? upToDate)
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
        private static void AddTableRow(TableDescriptor table, string rollNumber, string description, decimal amount)
        {
            table.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text(rollNumber);
            table.Cell().Border(1).BorderColor(Colors.Black).Text(description);
            table.Cell().Border(1).BorderColor(Colors.Black).AlignCenter().Text($"{amount}");
        }
    }
}
