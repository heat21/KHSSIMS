using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
//using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.PlateNumberDto;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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
    public class VehicleServiceByIndividualParameterReportControlle : ControllerBase
    {
        private readonly IVehicleInspectionService _inspectionService;
        private readonly IUserService _userService;
        private readonly IMajorService _majorService;
        private readonly IVehicleModelService _modelService;
        private readonly IServiceTypeService _serviceService;
        public VehicleServiceByIndividualParameterReportControlle(IVehicleInspectionService inspectionService, IUserService userService, IMajorService majorService, IVehicleModelService vehicleModelService, IServiceTypeService serviceType)
        {
            _inspectionService = inspectionService;
            _userService = userService;
            _majorService = majorService;
            _modelService = vehicleModelService;
            _serviceService = serviceType;
        }
        [HttpPost("ByService-report")]
        public async Task<IActionResult> GetPlateReport(VehicleServiceParamsDto parameterDto)
        {
            // Fetch all plates, vehicle models, and service types
            var allPlates = await _inspectionService.GetList();
            var allVehicleModels = await _modelService.GetList();
            var allServiceTypes = await _serviceService.GetList();

            // Initialize lists to store filtered IDs
            var vehicleModelIds = new List<int>();
            var serviceTypeIds = new List<int>();

            // Filter vehicle models based on LoadAmount/LoadSize if provided
            if (parameterDto.LoadAmount.HasValue || parameterDto.ToLoadAmount.HasValue ||
                parameterDto.LoadSize.HasValue || parameterDto.ToLoadSize.HasValue)
            {
                vehicleModelIds = allVehicleModels
                    .Where(m =>
                        (parameterDto.LoadAmount.HasValue && !parameterDto.ToLoadAmount.HasValue
                            ? m.LoadSize == parameterDto.LoadAmount.Value
                            : (!parameterDto.LoadAmount.HasValue || m.LoadSize >= parameterDto.LoadAmount.Value)) &&
                        (!parameterDto.ToLoadAmount.HasValue || m.LoadSize <= parameterDto.ToLoadAmount.Value) &&
                        (parameterDto.LoadSize.HasValue && !parameterDto.ToLoadSize.HasValue
                            ? m.LoadAmount == parameterDto.LoadSize.Value
                            : (!parameterDto.LoadSize.HasValue || m.LoadAmount >= parameterDto.LoadSize.Value)) &&
                        (!parameterDto.ToLoadSize.HasValue || m.LoadAmount <= parameterDto.ToLoadSize.Value)
                    )
                    .Select(m => m.VehicleModelId)
                    .ToList();
            }

            // Filter service types if ServiceType is provided
            if (!string.IsNullOrEmpty(parameterDto.ServiceType))
            {
                serviceTypeIds = allServiceTypes
                    .Where(s => string.Equals(s.LocalLanguageDescription, parameterDto.ServiceType, StringComparison.OrdinalIgnoreCase))
                    .Select(s => s.ServiceTypeId)
                    .ToList();
            }

            // Get MajorId if MajorCode is provided
            int? majorId = null;
            if (!string.IsNullOrEmpty(parameterDto.MajorCode))
            {
                majorId = await _majorService.GetMajorIdByCodeAsync(parameterDto.MajorCode);
            }

            // Apply filters (automatically handles null parameters)
            var filteredPlate = allPlates
    .Where(p =>
         (parameterDto.FromDate.HasValue && parameterDto.UpToDate.HasValue
             ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
             : parameterDto.FromDate.HasValue
                 ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
                 : parameterDto.UpToDate.HasValue
                     ? p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
                     : true
         ) &&

        (string.IsNullOrEmpty(parameterDto.UserName) ||
            string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)) &&

        (!majorId.HasValue || p.MajorId == majorId.Value) &&

        (!vehicleModelIds.Any() || vehicleModelIds.Contains(p.VehicleModelId)) &&

        (!serviceTypeIds.Any() || serviceTypeIds.Contains(p.ServiceTypeId))
    )
    .OrderBy(p => p.VehicleRegistrationId)
    .ToList();

                

            // Handle no records found
            if (!filteredPlate.Any())
            {
                return NotFound("No records found matching the provided filters.");
            }

            // Generate PDF report
            List<VehicleServiceReadModelDto> list = filteredPlate.Select(vehicle => new VehicleServiceReadModelDto
            {
                UserName = vehicle.CreatedBy,
                CreatedDate = vehicle.CreatedDate,
                VehicleRegistrationId = vehicle.VehicleRegistrationId,
            }).ToList();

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


        private static IDocument GenerateReportPdf(List<VehicleServiceReadModelDto> vehicleReadModels, VehicleServiceParamsDto request)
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
                        .Text("Vehicle Service Report")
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

                        if (!string.IsNullOrEmpty(request.UserName))
                        {
                            content.Item().PaddingVertical(10).Text($"Created By: {request.UserName}").FontSize(14).Bold();
                        }

                        if (!string.IsNullOrEmpty(request.ServiceType))
                        {
                            content.Item().PaddingVertical(10).Text($"Service Type: {request.ServiceType}").FontSize(14).Bold();
                        }

                        if (!string.IsNullOrEmpty(request.MajorCode))
                        {
                            content.Item().PaddingVertical(10).Text($"By Major Code: {request.MajorCode}").FontSize(14).Bold();
                        }

                        if (request.LoadAmount!=0)
                        {
                            content.Item().PaddingVertical(10).Text($"From Load Amount: {request.LoadAmount} To {request.ToLoadAmount}").FontSize(14).Bold();
                        }

                        if (request.LoadSize!=0)
                        {
                            content.Item().PaddingVertical(10).Text($"from Load Size: {request.LoadSize} To {request.ToLoadSize}").FontSize(14).Bold();
                        }

                       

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
                                });

                                // Table Header
                                table.Header(header =>
                                {
                                    header.Cell().Text("No.").FontSize(10).Bold();
                                    header.Cell().Text("Vehicle ID").FontSize(10).Bold();
                                    header.Cell().Text("Created By").FontSize(10).Bold();
                                    header.Cell().Text("Created Date").FontSize(10).Bold();
                                });

                                // Table Rows
                                int roleNumber = 1;
                                foreach (var vehicle in vehicleReadModels)
                                {
                                    table.Cell().Text(roleNumber.ToString()).FontSize(10); // Role Number
                                    table.Cell().Text(vehicle.VehicleRegistrationId.ToString()).FontSize(10);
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