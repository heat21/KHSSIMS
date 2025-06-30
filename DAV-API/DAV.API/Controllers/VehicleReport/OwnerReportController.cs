using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Domain.Models.LMS.Examination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.Settings;
using Autofac.Builder;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.PlateNumberDto;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Models.Settings;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.PlateNumberDto;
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
using DAV.Application.Dtos.VMS;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/owner-report")]
    [ApiController]
    public class OwnerInfoReportController : ControllerBase
    {
        private readonly IOwnerService _ownerService;
       
        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IZoneService _zoneService;
        private readonly IWeredaService _weredaService;
 
        private readonly IUserService _userService;

        public OwnerInfoReportController(
            IOwnerService ownerService,
            ICountryService countryService,
            IRegionService regionService,
            IZoneService zoneService,
            IWeredaService weredaService,

            IUserService userService
            )
        {
            _ownerService = ownerService;
            _countryService = countryService;
            _regionService = regionService;
            _zoneService = zoneService;
            _weredaService = weredaService;
      
            _userService = userService;
        }
        //[HttpGet("{id}")]
        //[ProducesResponseType(typeof(OwnerReportDto), 200)]

        //public async Task<IActionResult> GetAll(int id)
        //{
        //    var owners = await _ownerService.GetById(id);



        //    var country = await _countryService.GetById(owners.Data.CountryId);
        //    if (country == null || country.Data == null)
        //    {
        //        return NotFound("country not found.");
        //    }
        //    var region = await _regionService.GetById(owners.Data.RegionId);
        //    if (region == null || region.Data == null)
        //    {
        //        return NotFound("region  not found.");
        //    }
        //    var zone = await _zoneService.GetById(owners.Data.ZoneId);
        //    if (zone == null || zone.Data == null)
        //    {
        //        return NotFound("zone  not found.");
        //    }
        //    var wereda = await _weredaService.GetById(owners.Data.WeredaId);
        //    if (wereda == null || wereda.Data == null)
        //    {
        //        return NotFound("wereda not found.");
        //    }



        //    OwnerReportDto record = new()
        //    {

        //           Name = $"{owners.Data.FristName} {owners.Data.MiddleName} {owners.Data.LastName}",
        //           Region = region?.Data?.LocalLanguageDescription ?? "",
        //          Zone = zone?.Data?.LocalLanguageDescription ?? "",
        //          Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
        //        HouseNumber= owners.Data.HouseNumber,
        //        Kebele = owners.Data.KebeleName,
        //        Phone = owners.Data.PhoneNumber,
        //       OwnerStatus=owners.Data.IsOwnerChangining,
        //    };







        //    return Ok(record);
        //}


        [HttpPost("NewOwner-report")]
        public async Task<IActionResult> GetNewOwnerReport([FromBody] PlateNumberParamDto parameterDto)
        {
            
            // Retrieve the vehicle list
            var allPlates = await _ownerService.GetList();

            // Filter vehicles based on criteria
            var filteredPlate = allPlates
    .Where(p => !p.IsOwnerChangining && !p.IsOwnerTransfer) // Mandatory filter: IsOwnerChanging must be false
    .Where(p =>
         (parameterDto.FromDate.HasValue
            ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
            : true) &&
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
        (string.IsNullOrEmpty(parameterDto.ModifiedBY) ||
         string.Equals(p.ModifiedBy, parameterDto.ModifiedBY, StringComparison.OrdinalIgnoreCase)) // Optional filter: ModifiedBy
    )
    .OrderBy(p => p.VehicleRegistrationId)
    .ToList();

            if (!filteredPlate.Any())
            {
                filteredPlate = new List<OwnerDto>();
            }


            // Prepare the list of filtered vehicles
            List<OwnerReportDto> list = new();
            foreach (var vehicle in filteredPlate)
            {
                // Assuming the `Owner` object exists in `vehicle`

                var orderRead = new OwnerReportDto
                {
                    UserName = vehicle.CreatedBy,
                    vehicleId = vehicle.VehicleRegistrationId,
                    CreatedDate = vehicle.CreatedDate,
                    Name = vehicle?.OwnerType switch
                    {
                        Application.Dtos.Settings.OwnerType.Individual => $"{vehicle?.FristName} {vehicle?.MiddleName} {vehicle?.LastName}",
                        Application.Dtos.Settings.OwnerType.Government => $"{vehicle?.GovernmentBodyOwnerName}",
                        Application.Dtos.Settings.OwnerType.Company => $"{vehicle?.OrganizationName}",
                        Application.Dtos.Settings.OwnerType.Group => $"{vehicle?.GroupName}",
                        _ => "Unknown Owner"
                    }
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
        private static IDocument GenerateReportPdf(List<OwnerReportDto> vehicleReadModels, PlateNumberParamDto request)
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
                        .Text("New Owner Assign  Report")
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

                        content.Item().PaddingVertical(10).Text("New owner  Created By and Created Date Details").FontSize(14).Bold();
                        //content.Item().PaddingVertical(10).Text($"Vehicle Source Type: {request.VehicleSourceType}").FontSize(14).Bold();
                        content.Item().PaddingVertical(10).Text($"Created By: {request.UserName}").FontSize(14).Bold();

                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Role Number
                                columns.RelativeColumn(2); // Vehicle ID

                                columns.RelativeColumn(2); // Engine Number
                                columns.RelativeColumn(2); // Created By
                                columns.RelativeColumn(2); // Created Date
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Text("No.").FontSize(10).Bold();
                                header.Cell().Text("Vehicle ID").FontSize(10).Bold();
                                header.Cell().Text("Owner Name").FontSize(10).Bold();

                                header.Cell().Text("Created By").FontSize(10).Bold();
                                header.Cell().Text("Created Date").FontSize(10).Bold();
                            });

                            // Table Rows
                            int roleNumber = 1;
                            foreach (var vehicle in vehicleReadModels)
                            {
                                table.Cell().Text(roleNumber.ToString()).FontSize(10); // Role Number
                                table.Cell().Text(vehicle.vehicleId.ToString()).FontSize(10);
                                table.Cell().Text(vehicle.Name ?? "N/A").FontSize(7);
                                //table.Cell().Text(vehicle.EnginNumber ?? "N/A").FontSize(7);
                                table.Cell().Text(vehicle.UserName ?? "N/A").FontSize(10);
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



