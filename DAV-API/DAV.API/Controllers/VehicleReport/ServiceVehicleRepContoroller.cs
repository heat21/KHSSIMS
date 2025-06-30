using DAV.Application.Dtos.ReportDtos.LicenseReports;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    public class ServiceVehicleRepController : ControllerBase
    {
        private readonly IVehicleInspectionService _VehicleInspectionService;
        private readonly IVehicleInspectionReasonService _VehicleInspectionReasonService;
        private readonly IServiceTypeService _VehicleService;

        public ServiceVehicleRepController(IVehicleInspectionService vehicleInspectionService, IVehicleInspectionReasonService vehicleInspectionReasonService, IServiceTypeService serviceTypeService)
        {
            _VehicleInspectionService = vehicleInspectionService;
            _VehicleInspectionReasonService = vehicleInspectionReasonService;
            _VehicleService = serviceTypeService;
        }

        [HttpPost("Service-report")]
        public async Task<IActionResult> GetInspectionReport(ServiceParamDto parameterDto)
        {
           

            // Retrieve the list of all inspected vehicles
            var allInspected = await _VehicleInspectionService.GetList();

          
     
            var filteredVehicles = allInspected
                           // Always filter by IsChanginingPlate = false
                          .Where(p =>
                               (parameterDto.FromDate.HasValue && parameterDto.UpToDate.HasValue
             ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date && p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
             : parameterDto.FromDate.HasValue
                 ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
                 : parameterDto.UpToDate.HasValue
                     ? p.CreatedDate.Date <= parameterDto.UpToDate.Value.Date
                     : true
         ) // Filter by MajorId if provided
            )
                          .OrderBy(p => p.VehicleInspectionId)
                          .ToList();


            if (!filteredVehicles.Any())
            {
                return BadRequest("No vehicles found for the specified criteria.");
            }

            // Define constants for inspection reason IDs
            //const int NewPlateAssignedId = 166;
            //const int CodeChangeId = 167;
            //const int PlateChangeId = 168;
            //const int EngineChangeId = 169;
            //const int BodyChangeId = 258;
            const int Loadgreater11seatId = 1;
            const int DryLoadabove10KgId = 7;
            const int MotroCycleId = 13;
            const int Loadglessthan12seatId = 14;
            const int DryLoadbelow11KgId = 15;
            const int AuthoMobileId = 16;
            const int UmbulanceId = 26;
            const int UniquePullerId = 48;
            const int PullerId = 51;
            const int LiquidPullerId = 55;
            const int BajajId = 25;
            const int OtherId = 56;
            const int GoveId = 50;
            const int DoubleServiceId = 6;
            const int Leg3Id = 30;

            // Count occurrences of each inspection reason ID
            var inspectionCounts = new
            {
                Loadgreater11seat = filteredVehicles.Count(v => v.ServiceTypeId == Loadgreater11seatId),
                DryLoadabove10Kg = filteredVehicles.Count(v => v.ServiceTypeId == DryLoadabove10KgId),
                MotroCycle = filteredVehicles.Count(v => v.ServiceTypeId == MotroCycleId),
                DryLoadbelow11Kg = filteredVehicles.Count(v => v.ServiceTypeId == DryLoadbelow11KgId),
                AuthoMobile = filteredVehicles.Count(v => v.ServiceTypeId == AuthoMobileId),
                Loadglessthan12seat = filteredVehicles.Count(v => v.ServiceTypeId == Loadglessthan12seatId),
                Umbulance = filteredVehicles.Count(v => v.ServiceTypeId == UmbulanceId || v.ServiceTypeId == GoveId),
                UniquePuller = filteredVehicles.Count(v => v.ServiceTypeId == UniquePullerId),
                LiquidPuller = filteredVehicles.Count(v => v.ServiceTypeId == LiquidPullerId),
                Puller = filteredVehicles.Count(v => v.ServiceTypeId == PullerId),
                LiquidPullerId = filteredVehicles.Count(v => v.ServiceTypeId == LiquidPullerId),
                Bajaj = filteredVehicles.Count(v => v.ServiceTypeId == BajajId),
                DoubleService = filteredVehicles.Count(v => v.ServiceTypeId == DoubleServiceId),
                other = filteredVehicles.Count(v => v.ServiceTypeId == OtherId),
                With3legDary = filteredVehicles.Count(v => v.ServiceTypeId == Leg3Id),
            };

            // Create a detailed report for each vehicle
            var reportList = filteredVehicles.Select(v => new ServiceReadModelDto
            {
                Loadgreater11seat = v.ServiceTypeId == Loadgreater11seatId ? "Yes" : "No",
                DryLoadabove10Kg = v.ServiceTypeId == DryLoadabove10KgId ? "Yes" : "No",
                MotroCycle = v.ServiceTypeId == MotroCycleId ? "Yes" : "No",
                DryLoadbelow11Kg = v.ServiceTypeId == DryLoadbelow11KgId ? "Yes" : "No",
                AuthoMobile = v.ServiceTypeId == AuthoMobileId ? "Yes" : "No",
                Loadglessthan12seat = v.ServiceTypeId == Loadglessthan12seatId ? "Yes" : "No",
                Umbulance = v.ServiceTypeId == UmbulanceId ? "Yes" : "No",
                LiquidPuller = v.ServiceTypeId == LiquidPullerId ? "Yes" : "No",
                Puller = v.ServiceTypeId == PullerId ? "Yes" : "No",
                UniquePuller = v.ServiceTypeId == UniquePullerId ? "Yes" : "No",
                DoubleService = v.ServiceTypeId == DoubleServiceId ? "Yes" : "No",
                Bajaj = v.ServiceTypeId == BajajId ? "Yes" : "No",
                other = v.ServiceTypeId == OtherId ? "Yes" : "No",
                With3legDary = v.ServiceTypeId == Leg3Id ? "Yes" : "No",
                //Servicetype = _VehicleInspectionReasonService.GetList()
                //    .Result.FirstOrDefault(r => r.VehicleInspectionReasonId == v.VehicleInspectionReasonId)?.LocalLanguageDescription ?? "N/A",
                UserName = v.CreatedBy,
                CreatedDate = v.CreatedDate
            }).ToList();

            var pdfDocument = GenerateReportPdf(reportList, parameterDto, inspectionCounts);
            var pdfStream = pdfDocument.GeneratePdf();

            return File(pdfStream, "application/pdf", "InspectionReport.pdf");
        }

        private static string ToEthiopianDate(DateTime gregorianDate)
        {
            return XAPI.EthiopicDateTime.GetEthiopicDate(gregorianDate.Day, gregorianDate.Month, gregorianDate.Year);
        }
        private IDocument GenerateReportPdf(List<ServiceReadModelDto> reportList, ServiceParamDto parameterDto, dynamic inspectionCounts)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Content().Column(col =>
                    {
                        // Ministry Header
                        col.Item().AlignCenter().Column(header =>
                        {
                            header.Spacing(5);
                            header.Item().Text("በትራንስፖርትና ሎጂስቲክስ ሚንስቴር በውክልና ለክልሎች የተሰጠው")
                                .FontSize(16).Bold();
                            header.Item().Text("ተግባራት ያሉበትን ደረጃ ለመለየት የተዘጋጀ ቸክሊስት")
                                .FontSize(16).Bold();
                        });

                        // Report Container
                        col.Item().Border(1).Padding(15).Column(report =>
                        {
                            report.Spacing(15); // ← Controls space between ALL child items

                            // Region/City Header
                            report.Item().Column(region =>
                            {
                                region.Spacing(3); // ← Space between region text elements
                                region.Item().Text("የክልሉ/የከተማ አስተዳድሩ ስም ትግራይ/መቀለ ").FontSize(12);
                                region.Item().Text("የተሽከርካሪን መረጃ በተመለከተ")
                                    .Bold().AlignCenter();
                            });

                            // Add more space before next section
                            report.Item().PaddingTop(10); // ← Specific top padding
                        
                        // Vehicles Overview
                        report.Item().Column(vehicles =>
                            {
                                vehicles.Item().Text("በክልሉ የተመዘገቡ ተሽከርካሪዎች አይነትና ብዛት")
                                    .AlignCenter();
                                vehicles.Item().PaddingVertical(5).Column(publicTransport =>
                                {
                                    publicTransport.Item().Text("የሕዝብ ትራንስፖርት").Bold().AlignCenter(); ;
                                    publicTransport.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(1.5f); // Label column
                                            columns.RelativeColumn(1);    // Motorcycle
                                            columns.RelativeColumn(1);    // Bajaj
                                            columns.RelativeColumn(1);    // Government - Sub-column 1
                                            columns.RelativeColumn(1);    // Government - Sub-column 2
                                        });

                                        // First row - Headers
                                        table.Cell().RowSpan(2).Border(1).Padding(5)
                                            .Text("የተሽከርካሪው የአገልግሎት አይነትና ብዛት:").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ሞተር ሳይክል").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ባጃጅ").FontSize(10);

                                        table.Cell().ColumnSpan(2).Border(1).Padding(5).AlignCenter()
                                            .Text("ኣውቶሞቢል፣ የግል፣ የመንግስት").FontSize(10);

                                        // Second row - Sub-column headers
                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.MotroCycle}").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.Bajaj}").FontSize(10);

                                        // Third row - Capacity Rows
                                        table.Cell().Border(1).Padding(5).Column(col =>
                                        {
                                            col.Item().Text("የግል").FontSize(10);
                                            col.Item().Text($"ብዛት: {inspectionCounts.AuthoMobile}").FontSize(10);
                                        });

                                        table.Cell().Border(1).Padding(5).Column(col =>
                                        {
                                            col.Item().Text("የመንግስት").FontSize(10);
                                            col.Item().Text($"ብዛት: {inspectionCounts.Umbulance}").FontSize(10);
                                        });

                                        // Government sub-columns properly aligned
                                      
                                    });
                                    
                                });
                                report.Item().PaddingTop(10);
                                // Public Transport Section
                                vehicles.Item().PaddingVertical(5).Column(publicTransport =>
                                {
                                    publicTransport.Item().Text("ለሕዝብ ኣገልግሎት/በንግድ የተመዘገቡ").Bold().AlignCenter(); ;
                                    publicTransport.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(1.5f); // Service Type Column
                                            columns.RelativeColumn(1);    // Capacity Column 1
                                            columns.RelativeColumn(1);    // Capacity Column 2
                                            columns.RelativeColumn(1);    // Capacity Column 3
                                        });

                                        // First row - Common Topic Header
                                        table.Cell().ColumnSpan(4).Border(1).Padding(5).AlignCenter()
                                            .Text("የመቀመጫ ብዛት").FontSize(12).Bold();

                                        // Second row - Service Type (spanning 2 rows) & Capacity Headers
                                        table.Cell().RowSpan(2).Border(1).Padding(5)
                                            .Text("የተሽከርካሪው በአገልግሎት አይነትና ብዛት:").FontSize(10).Bold();

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("እስከ 25 ወንበር").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ከ 26 እስከ 45 ወንበር").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ከ 45 ወንበር በላይ").FontSize(10);

                                        // Third row - Capacity Values
                                        table.Cell().Border(1).Padding(5)
                                            .Text($"ብዛት: {inspectionCounts.Loadglessthan12seat}").FontSize(10);
                                        int total1 = inspectionCounts.Loadgreater11seat + inspectionCounts.DoubleService;

                                        table.Cell().Border(1).Padding(5)
                                            .Text($"ብዛት: {total1}").FontSize(10);

                                        table.Cell().Border(1).Padding(5)
                                            .Text($"ብዛት: {inspectionCounts.Loadgreater11seat}").FontSize(10);
                                    });
                                   
                                });
                                report.Item().PaddingTop(10);
                                // Dry Freight Section
                                vehicles.Item().PaddingVertical(5).Column(dryFreight =>
                                {
                                    dryFreight.Item().Text("በደረቅ ጭነት አገልግሎት የተመዘገቡ").Bold().AlignCenter(); ;
                                    dryFreight.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(1.5f); // First column for vehicle load capacity title
                                            columns.RelativeColumn(1);    // Load Capacity ≤ 15 Quintal
                                            columns.RelativeColumn(1);    // Load Capacity 16-40 Quintal
                                            columns.RelativeColumn(1);    // Load Capacity 41-70 Quintal
                                            columns.RelativeColumn(1);    // Load Capacity >70 Quintal
                                        });

                                        // First row - Title in first column, Headers in other columns
                                        table.Cell().RowSpan(2).Border(1).Padding(5).AlignCenter()
                                            .Text("የተሽከርካሪው የመጫን ኣቅም").FontSize(12).Bold();

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("እስከ 15 ኩንታል").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ከ 16 እስከ 40 ኩንታል").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ከ 41 እስከ 70 ኩንታል").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ከ 70 ኩንታል በላይ").FontSize(10);

                                        // Second row - Values for each column
                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.DryLoadbelow11Kg}").FontSize(10);

                                           int total = inspectionCounts.With3legDary + inspectionCounts.DryLoadabove10Kg;

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {total}").FontSize(10);


                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.DryLoadabove10Kg}").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.other}").FontSize(10);
                                    });
                                    
                                });
                                report.Item().PaddingTop(10);
                                vehicles.Item().PaddingVertical(5).Column(dryFreight =>
                                {
                                    dryFreight.Item().Text("በፈሳሽ ጭነት አገልግሎት የተመዘገቡ ").Bold().AlignCenter(); ;
                                    dryFreight.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(1.5f); // First column for vehicle load capacity title
                                            columns.RelativeColumn(1);    // Load Capacity ≤ 15 Quintal
                                            columns.RelativeColumn(1);    // Load Capacity 16-40 Quintal
                                            columns.RelativeColumn(1);    // Load Capacity 41-70 Quintal
                                               // Load Capacity >70 Quintal
                                        });

                                        // First row - Title in first column, Headers in other columns
                                        table.Cell().RowSpan(2).Border(1).Padding(5).AlignCenter()
                                            .Text("የተሽከርካሪው የመጫን ኣቅም").FontSize(12).Bold();

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ፓወር/ጎታች").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ተሳቢ").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text("ሎቢድ").FontSize(10);

                                        

                                        // Second row - Values for each column
                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.LiquidPuller}").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.Puller}").FontSize(10);

                                        table.Cell().Border(1).Padding(5).AlignCenter()
                                            .Text($"ብዛት: {inspectionCounts.UniquePuller}").FontSize(10);

                                    });
                                });
                               
                                // Liquid Transport Section

                            });
                            report.Item().PaddingTop(10);

                            // Driver Info Section
                            report.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(driver =>
                            {
                                driver.Item().Text("➢ በሁሉም ብቃት ማረጋገጫ ካታጎሪ መሰረት በክልሉ በዓመት እስከ ስንት መንጃ ፈቃድ ይሰጣል?/እየተሰጠ ነው?/ _______________________");
                                driver.Item().Text(" "); // Empty placeholder
                            });
                            report.Item().PaddingTop(13);
                        });

                        // Footer
                        col.Item().PaddingTop(20).AlignCenter()
                            .Text($"የሪፖርት ቀን: {ToEthiopianDate(DateTime.Now)}")
                            .FontSize(10);
                        // Footer
                        page.Footer().AlignCenter().Background(Colors.Grey.Lighten3)
                            .Text("Powered by Exceed IT Systems.")
                            .FontSize(10)
                            .Italic();
                           

                    });

                });

            });
            
        }


        // Helper method to create capacity items
        private void AddCapacityGridItem(GridDescriptor grid, string title, decimal count)
        {
            grid.Item().Border(1).Padding(5).Column(col =>
            {
                col.Item().Text(title).FontSize(10);
                col.Item().Text($"ብዛት: {count}").FontSize(10);
            });
        }
    }
}