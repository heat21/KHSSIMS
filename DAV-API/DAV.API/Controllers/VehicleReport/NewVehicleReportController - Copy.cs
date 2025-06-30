//// Header A: Namespaces
//using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Services.AuthServices;
//using DAV.Application.Services.Settings;
//using DAV.Application.Services.VMSServices;
//using DAV.Domain.ReadModel;
//using Microsoft.AspNetCore.Mvc;
//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//// Header B: Controller Declaration
//namespace DAV.API.Controllers.LMSController
//{
//    [Route("api/reports")]
//    [ApiController]
//    public class ReportController : ControllerBase
//    {
//        // Header C: Dependencies and Constructor
//        private readonly IVehicleRegistrationService _vehicleService;
//        private readonly IUserService _userService;
//        private readonly ILetterHeaderService _letterHeaderService;

//        public ReportController(
//            IVehicleRegistrationService vehicleService,
//            IUserService userService,
//            ILetterHeaderService letterHeaderService)
//        {
//            _vehicleService = vehicleService;
//            _userService = userService;
//            _letterHeaderService = letterHeaderService;
//        }

//        // Header D: Main API Endpoint
//        [HttpPost("Quest-report")]
//        public async Task<IActionResult> GetPaymentReport(NewVehicleDto parameterDto)
//        {
//            var allVehicles = await _vehicleService.GetList();

//            var filteredVehicles = allVehicles
//                .Where(p => !p.IsTransfered.HasValue || p.IsTransfered != true)
//                .Where(p => (!parameterDto.VehicleSourceType.HasValue ||
//                            (int)p.VehicleSourceType == (int)parameterDto.VehicleSourceType.Value) &&
//                            (parameterDto.FromDate.HasValue && parameterDto.UpDate.HasValue
//                                ? p.CreatedDate.Date >= parameterDto.FromDate.Value.Date &&
//                                  p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
//                                : parameterDto.FromDate.HasValue
//                                    ? p.CreatedDate.Date == parameterDto.FromDate.Value.Date
//                                    : parameterDto.UpDate.HasValue
//                                        ? p.CreatedDate.Date <= parameterDto.UpDate.Value.Date
//                                        : true) &&
//                            (string.IsNullOrEmpty(parameterDto.UserName) ||
//                                string.Equals(p.CreatedBy, parameterDto.UserName, StringComparison.OrdinalIgnoreCase)))
//                .OrderBy(p => p.VehicleRegistrationId)
//                .ToList();

//            if (!filteredVehicles.Any())
//                return NotFound("No vehicles found for the specified criteria.");

//            var header = (await _letterHeaderService.GetList()).FirstOrDefault();
//            var headerRead = new LetterHeadReadModel
//            {
//                LocalLanguageTitle = header?.LocalLanguageTitle ?? string.Empty,
//                Title = header?.Title ?? string.Empty,
//                EmailAddress = header?.EmailAddress ?? string.Empty,
//                Fax = header?.Fax ?? string.Empty,
//                PhoneNumber = header?.PhoneNumber ?? string.Empty,
//                PhysicalAddress = header?.PhysicalAddress ?? string.Empty,
//                WebsiteUrl = header?.WebsiteUrl ?? string.Empty,
//                ZipCode = header?.ZipCode ?? string.Empty,
//            };

//            var list = filteredVehicles.Select(vehicle => new NewVehicleReadModel
//            {
//                CreatedBy = vehicle.CreatedBy,
//                ChasisNumber = vehicle.ChassisNumber,
//                EnginNumber = vehicle.EngineNumber,
//                CreatedDate = vehicle.CreatedDate,
//                VehicleId = vehicle.VehicleRegistrationId,
//                VehicleSourceType = (VehicleSourceType)vehicle.VehicleSourceType,
//            }).ToList();

//            var pdfDocument = PaymentInvoiceDocument.GenerateReportPdf(list, parameterDto, headerRead);
//            return File(pdfDocument.GeneratePdf(), "application/pdf", "VehicleReport.pdf");
//        }

//        // Header E: Helper Methods
//        private static string ToEthiopianDate(DateTime? gregorianDate)
//        {
//            return gregorianDate.HasValue
//                ? XAPI.EthiopicDateTime.GetEthiopicDate(
//                    gregorianDate.Value.Day,
//                    gregorianDate.Value.Month,
//                    gregorianDate.Value.Year)
//                : " ";
//        }

//        private static string GetDateRangeText(DateTime? fromDate, DateTime? upToDate)
//        {
//            return (fromDate.HasValue, upToDate.HasValue) switch
//            {
//                (true, true) => $"From {ToEthiopianDate(fromDate)} to {ToEthiopianDate(upToDate)}",
//                (true, false) => $"From {ToEthiopianDate(fromDate)}",
//                (false, true) => $"Up to {ToEthiopianDate(upToDate)}",
//                _ => "All Dates"
//            };
//        }

//        private class PaymentInvoiceDocument : IDocument
//        {
//            private readonly List<NewVehicleReadModel> _vehicles;
//            private readonly NewVehicleDto _request;
//            private readonly LetterHeadReadModel _letterHeader;

//            public PaymentInvoiceDocument(List<NewVehicleReadModel> vehicles, NewVehicleDto request, LetterHeadReadModel letterHeader)
//            {
//                _vehicles = vehicles;
//                _request = request;
//                _letterHeader = letterHeader;
//            }
//            public static IDocument GenerateReportPdf(
//             List<NewVehicleReadModel> vehicles,
//             NewVehicleDto request,
//             LetterHeadReadModel letterHeaderModel)
//            {
//                return new PaymentInvoiceDocument(vehicles, request, letterHeaderModel);
//            }
//            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
//            public DocumentSettings GetSettings() => DocumentSettings.Default;

//            public void Compose(IDocumentContainer container)
//            {
//                container.Page(page =>
//                {
//                    page.Size(PageSizes.A4);
//                    page.Margin(2, Unit.Centimetre);
//                    page.PageColor(Colors.White);
//                    page.DefaultTextStyle(x => x.FontSize(11));

//                    page.Header().Element(ComposeHeader);
//                    page.Content().Element(ComposeContent);
//                    page.Footer().Element(ComposeFooter);
//                });
//            }

//            void ComposeHeader(IContainer container)
//            {
//                var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//                container.Row(row =>
//                {
//                    row.RelativeItem().Column(column =>
//                    {
//                        column.Item().Text($"{_letterHeader.LocalLanguageTitle}").Style(titleStyle).AlignCenter();

//                        column.Item().Text(_letterHeader.Title).SemiBold().AlignCenter();
//                        column.Item().Text("New Vehicle Registration Report").SemiBold().AlignCenter();
//                        column.Item().Text($"Report Date: {ToEthiopianDate(DateTime.Now)}").Style(titleStyle).AlignCenter().Underline();

//                    });
//                });
//            }

//            void ComposeContent(IContainer container)
//            {
//                container.Column(column =>
//                {
//                    // Report metadata
//                    column.Item().Text(GetDateRangeText(_request.FromDate, _request.UpDate)).FontSize(12);
//                    column.Item().PaddingBottom(10);

//                    // Main table
//                    column.Item().Table(table =>
//                    {
//                        // 1. Column definitions
//                        table.ColumnsDefinition(columns =>
//                        {
//                            columns.ConstantColumn(25);        // No.
//                            columns.RelativeColumn(2);         // Vehicle ID
//                            columns.RelativeColumn(3);         // Chassis
//                            columns.RelativeColumn(3);         // Engine
//                            columns.RelativeColumn(2);         // Created By
//                            columns.RelativeColumn(2);         // Created Date
//                        });

//                        // 2. Header row
//                        table.Header(header =>
//                        {
//                            header.Cell().Element(CellStyle).Text("No.").Bold();
//                            header.Cell().Element(CellStyle).Text("Vehicle ID").Bold();
//                            header.Cell().Element(CellStyle).Text("Chassis").Bold();
//                            header.Cell().Element(CellStyle).Text("Engine").Bold();
//                            header.Cell().Element(CellStyle).Text("Created By").Bold();
//                            header.Cell().Element(CellStyle).Text("Created Date").Bold();

//                            static IContainer CellStyle(IContainer container)
//                            {
//                                return container
//                                    .Border(1)
//                                    .BorderColor(Colors.Grey.Lighten1)
//                                    .PaddingVertical(5)
//                                    .PaddingHorizontal(2)
//                                    .AlignCenter();
//                            }
//                        });

//                        // 3. Data rows
//                        foreach (var (vehicle, index) in _vehicles.Select((v, i) => (v, i + 1)))
//                        {
//                            table.Cell().Element(CellStyle).Text(index.ToString());
//                            table.Cell().Element(CellStyle).Text(vehicle.VehicleId.ToString());
//                            table.Cell().Element(CellStyle).Text(vehicle.ChasisNumber ?? "N/A");
//                            table.Cell().Element(CellStyle).Text(vehicle.EnginNumber ?? "N/A");
//                            table.Cell().Element(CellStyle).Text(vehicle.CreatedBy ?? "N/A");
//                            table.Cell().Element(CellStyle).Text(ToEthiopianDate(vehicle.CreatedDate));
//                        }

//                        static IContainer CellStyle(IContainer container)
//                        {
//                            return container
//                                .Border(1)
//                                .BorderColor(Colors.Grey.Lighten1)
//                                .PaddingVertical(5)
//                                .PaddingHorizontal(2);
//                        }
//                    });
//                });
//            }

//            void ComposeFooter(IContainer container)
//            {
//                container.AlignCenter().Text(text =>
//                {
//                    text.Span("Page ");
//                    text.CurrentPageNumber();
//                    text.Span(" of ");
//                    text.TotalPages();
//                });
//            }
//        }
//    }
//        }
    
