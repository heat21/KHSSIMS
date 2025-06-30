//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos.VMS;
//using DAV.Domain.Common.Pagination;
//using DAV.Application.Services.VMSServices;
//using Microsoft.AspNetCore.Mvc;
//using Modules = DAV.Domain.Models.VMS.Modules;
//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;
//using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
//using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
//using DAV.Application.Services.Settings;
//namespace DAV.API.Controllers.VMS
//{
//    [Route("api/global-OperationLog")]
//    [ApiController]
//    public class GlobalOperationLogController : BaseController
//    {
//        private readonly IGlobalOperationLogService _GlobalOperationLogService;
//        private readonly ILetterHeaderService _letterHeaderService;
//        private readonly IApplicantAdditionalLicenseService _applicantAdditionalLicenseService;

//        public GlobalOperationLogController(IGlobalOperationLogService GlobalOperationLogService, ILetterHeaderService letterHeaderService, IApplicantAdditionalLicenseService applicantAdditionalLicenseService)
//        {
//            SetUserClaims();
//            _GlobalOperationLogService = GlobalOperationLogService;
//            _letterHeaderService = letterHeaderService;
//            _applicantAdditionalLicenseService = applicantAdditionalLicenseService;
//        }



//        [HttpGet]
//        [ProducesResponseType(typeof(ApiItemResponse<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
//        {
//            var response = await _GlobalOperationLogService.GetAll(pageable);
//            return Ok(response);
//        }
//        [HttpGet("list")]
//        [ProducesResponseType(typeof(List<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> GetAll()
//        {
//            var response = await _GlobalOperationLogService.GetList();
//            return Ok(response);
//        }

//        [HttpGet("paged-list")]
//        [ProducesResponseType(typeof(ApiItemResponse<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> GetAllValues([FromQuery] Pageable pageable)
//        {
//            var response = await _GlobalOperationLogService.GetAll(pageable);
//            return Ok(response);
//        }
//        [HttpGet("list-by-source/{sourceId}")]
//        [ProducesResponseType(typeof(List<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> GetByCategoryAndSourceId(string sourceId)
//        {
//            var response = await _GlobalOperationLogService.GetListByCategoryAndSourceId(sourceId);
//            return Ok(response);
//        }

//        [HttpGet("paged-list-by-category/{category}")]
//        [ProducesResponseType(typeof(ApiItemResponse<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, Modules category, int? id, string? userName, DateTime? date, string? level, string? ipAddress)
//        {
//            var response = await _GlobalOperationLogService.GetAll(pageable, category, id, userName, date, level, ipAddress);
//            return Ok(response);
//        }

//        [HttpGet("{id}")]
//        [ProducesResponseType(typeof(ApiItemResponse<GlobalOperationLogDto>), 200)]
//        public async Task<IActionResult> GetById(int id)
//        {
//            try
//            {
//                var response = await _GlobalOperationLogService.GetById(id);

//                return Ok(response);
//            }
//            catch (Exception ex)
//            {

//                throw new Exception(ex.Message);
//            }
//        }


//        [HttpPost]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        [ProducesResponseType(typeof(GlobalOperationLogDto), 200)]
//        public async Task<IActionResult> Post([FromBody] GlobalOperationLogDto dto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
//            try
//            {
//                var response = await _GlobalOperationLogService.Create(dto);
//                return CreatedAtRoute("", new { id = response.Id }, response);
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }


//        [HttpPut]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        [ProducesResponseType(typeof(GlobalOperationLogDto), 200)]
//        public async Task<IActionResult> Put([FromBody] GlobalOperationLogDto dto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
//            try
//            {
//                var response = await _GlobalOperationLogService.Edit(dto);
//                return CreatedAtRoute("", new { id = response.Id }, response);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception(ex.Message);
//            }
//        }

//        [HttpPost("VehicleLog-report")]
//        public async Task<IActionResult> GetPaymentReport([FromBody] VehicleGlobalDto parameterDto)
//        {
//            // Validate input parameters
//            if (parameterDto == null)
//            {
//                return BadRequest("Invalid request parameters.");
//            }

//            // Retrieve the vehicle list once
//            var allVehicles = await _GlobalOperationLogService.GetList();

//            // Log available vehicles for debugging
//            Console.WriteLine($"Total Vehicles Retrieved: {allVehicles.Count}");
//            Console.WriteLine($"Filter Criteria - From: {parameterDto.FromDate}, To: {parameterDto.UpDate}, User: {parameterDto.UserName}");
//            var fromDateUtc = parameterDto.FromDate.ToUniversalTime();
//            var toDateUtc = parameterDto.UpDate.ToUniversalTime();

//            // Filter vehicles based on the criteria
//            var filteredVehicles = allVehicles
//    .Where(p => p.TimeAccessed.Date >= parameterDto.FromDate.Date &&
//                p.TimeAccessed.Date <= parameterDto.UpDate.Date &&
//                (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)p.Module
//                == DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules.VehicleManagment)
//    .OrderBy(p => p.GlobalOperationLogId)
//    .ToList();


//            // Log the count of filtered vehicles
//            Console.WriteLine($"Filtered Vehicles Count: {filteredVehicles.Count}");

//            // Check if any vehicles match the criteria
//            if (!filteredVehicles.Any())
//            {
//                return NotFound("No vehicles operations found for the specified criteria.");
//            }

//            // Prepare the list of filtered vehicles
//            List<LogVehicleReadModel> list = filteredVehicles.Select(vehicle => new LogVehicleReadModel
//            {
//                GlobalOperationLogId = vehicle.GlobalOperationLogId,
//                TimeAccessed = vehicle.TimeAccessed,
//                IpAddress = vehicle.IpAddress,
//                UserName = vehicle.UserName,
//                Type = vehicle.Type,
//                MacAddress = vehicle.MacAddress,
//                Status = vehicle.Status,
//                Module = (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)vehicle.Module, // Explicit conversion
//                Description = vehicle.Description,
//            }).ToList();


//            // Generate the PDF report
//            var pdfDocument = GenerateReportPdf(list, parameterDto);
//            var pdfStream = pdfDocument.GeneratePdf(); // Ensure GeneratePdf() returns correct type

//            return File(pdfStream, "application/pdf", "VehicleLog.pdf");
//        }




//        [HttpPost("exam-report")]
//        public async Task<IActionResult> GetExamGlobalReport([FromBody] VehicleGlobalDto parameterDto)
//        {
//            // Validate input parameters
//            if (parameterDto == null)
//            {
//                return BadRequest("Invalid request parameters.");
//            }

//            // Retrieve the vehicle list once
//            var allVehicles = await _GlobalOperationLogService.GetList();

//            // Log available vehicles for debugging
//            Console.WriteLine($"Total exam Retrieved: {allVehicles.Count}");
//            Console.WriteLine($"Filter Criteria - From: {parameterDto.FromDate}, To: {parameterDto.UpDate}, User: {parameterDto.UserName}");

//            var fromDateUtc = parameterDto.FromDate.ToUniversalTime();
//            var toDateUtc = parameterDto.UpDate.ToUniversalTime();

//            // Filter vehicles based on the criteria
//            var filteredVehicles = allVehicles
//    .Where(p => p.TimeAccessed.Date >= parameterDto.FromDate.Date &&
//                p.TimeAccessed.Date <= parameterDto.UpDate.Date &&
//                (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)p.Module
//                == DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules.TrafficManagment)
//    .OrderBy(p => p.GlobalOperationLogId)
//    .ToList();


//            // Log the count of filtered vehicles
//            Console.WriteLine($"Filtered Exam Count: {filteredVehicles.Count}");

//            // Check if any vehicles match the criteria
//            if (!filteredVehicles.Any())
//            {
//                return NotFound("No Exam operations found for the specified criteria.");
//            }

//            // Prepare the list of filtered vehicles
//            List<LogVehicleReadModel> list = filteredVehicles.Select(vehicle => new LogVehicleReadModel
//            {
//                GlobalOperationLogId = vehicle.GlobalOperationLogId,
//                TimeAccessed = vehicle.TimeAccessed,
//                IpAddress = vehicle.IpAddress,
//                UserName = vehicle.UserName,
//                Type = vehicle.Type,
//                MacAddress = vehicle.MacAddress,
//                Status = vehicle.Status,
//                Module = (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)vehicle.Module, // Explicit conversion
//                Description = vehicle.Description,
//            }).ToList();


//            // Generate the PDF report
//            var pdfDocument = GenerateReportPdf(list, parameterDto);
//            var pdfStream = pdfDocument.GeneratePdf(); // Ensure GeneratePdf() returns correct type

//            return File(pdfStream, "application/pdf", "Exam.pdf");
//        }

//        [HttpPost("DriverLog-report")]
//        public async Task<IActionResult> GetDriverGlobalReport([FromBody] VehicleGlobalDto parameterDto)
//        {
//            // Validate input parameters
//            if (parameterDto == null)
//            {
//                return BadRequest("Invalid request parameters.");
//            }

//            // Retrieve the vehicle list once
//            var allVehicles = await _GlobalOperationLogService.GetList();

//            // Log available vehicles for debugging
//            Console.WriteLine($"Total Vehicles Retrieved: {allVehicles.Count}");
//            Console.WriteLine($"Filter Criteria - From: {parameterDto.FromDate}, To: {parameterDto.UpDate}, User: {parameterDto.UserName}");

//            var fromDateUtc = parameterDto.FromDate.ToUniversalTime();
//            var toDateUtc = parameterDto.UpDate.ToUniversalTime();

//            // Filter vehicles based on the criteria
//            var filteredVehicles = allVehicles
//    .Where(p => p.TimeAccessed.Date >= parameterDto.FromDate.Date &&
//                p.TimeAccessed.Date <= parameterDto.UpDate.Date &&
//                (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)p.Module
//                == DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules.LicenseManagment)
//    .OrderBy(p => p.GlobalOperationLogId)
//    .ToList();


//            // Log the count of filtered vehicles
//            Console.WriteLine($"Filtered Vehicles Count: {filteredVehicles.Count}");

//            // Check if any vehicles match the criteria
//            if (!filteredVehicles.Any())
//            {
//                return NotFound("No vehicles operations found for the specified criteria.");
//            }

//            // Prepare the list of filtered vehicles
//            List<LogVehicleReadModel> list = filteredVehicles.Select(vehicle => new LogVehicleReadModel
//            {
//                GlobalOperationLogId = vehicle.GlobalOperationLogId,
//                TimeAccessed = vehicle.TimeAccessed,
//                IpAddress = vehicle.IpAddress,
//                UserName = vehicle.UserName,
//                Type = vehicle.Type,
//                MacAddress = vehicle.MacAddress,
//                Status = vehicle.Status,
//                Module = (DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.Modules)vehicle.Module, // Explicit conversion
//                Description = vehicle.Description,
//            }).ToList();


//            // Generate the PDF report
//            var pdfDocument = GenerateReportPdf(list, parameterDto);
//            var pdfStream = pdfDocument.GeneratePdf(); // Ensure GeneratePdf() returns correct type

//            return File(pdfStream, "application/pdf", "DriverLogLog.pdf");
//        }



//        private static IDocument GenerateReportPdf(List<LogVehicleReadModel> vehicleReadModels, VehicleGlobalDto request)
//			{
//				return Document.Create(container =>
//				{
//					container.Page(page =>
//					{
//						page.Size(PageSizes.A4);
//						page.Margin(2, Unit.Centimetre);
//						page.PageColor(Colors.White);
//						page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

//						page.Header()
//							.AlignCenter()
//							.Text("Log Operation Report")
//							.FontSize(18)
//							.SemiBold()
//							.FontColor(Colors.BlueGrey.Lighten4);

//						page.Content().Column(content =>
//						{
//							content.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}").FontSize(12).Bold();
//							content.Item().Text($"From: {request.FromDate:yyyy-MM-dd}").FontSize(12);
//							content.Item().Text($"To: {request.UpDate:yyyy-MM-dd}").FontSize(12);

//							content.Item().PaddingVertical(10).Text("Log Operations   Created Date Details").FontSize(14).Bold();

//							content.Item().Table(table =>
//							{
//								table.ColumnsDefinition(columns =>
//								{
//									columns.RelativeColumn(2); // CreatedBy
//									//columns.RelativeColumn(2); // VehicleId
//									columns.RelativeColumn(2); // CreatedDate
//									columns.RelativeColumn(2); // ChasisNumber
//									columns.RelativeColumn(2); // EnginNumber
//									columns.RelativeColumn(2); // EnginNumber
//									columns.RelativeColumn(2);
//                                    columns.RelativeColumn(2); // EnginNumber
//								});

//								// Table Header
//								table.Header(header =>
//								{

//									header.Cell().Text("Global ID").FontSize(10).Bold();
//									header.Cell().Text("Description").FontSize(10).Bold();
//									header.Cell().Text("Ip Address").FontSize(10).Bold();
//									//header.Cell().Text("Mac Address").FontSize(10).Bold();
//                                    header.Cell().Text("Type").FontSize(10).Bold();
//                                    header.Cell().Text("Status").FontSize(10).Bold();
//                                    header.Cell().Text("Created By").FontSize(10).Bold();
//									header.Cell().Text("Created Date").FontSize(10).Bold();
									
//								});

//								// Table Rows
//								foreach (var vehicle in vehicleReadModels)
//								{
//									table.Cell().Text(vehicle.GlobalOperationLogId.ToString()).FontSize(10);
//									table.Cell().Text(vehicle.Description ?? "N/A").FontSize(7);
//									table.Cell().Text(vehicle.IpAddress ?? "N/A").FontSize(7);
//									//table.Cell().Text(vehicle.MacAddress ?? "N/A").FontSize(7);
//									table.Cell().Text(vehicle.Type ?? "N/A").FontSize(7);
//									table.Cell().Text(vehicle.Status ?? "N/A").FontSize(7);

//									table.Cell().Text(vehicle.UserName ?? "N/A").FontSize(10);
//									table.Cell().Text(vehicle.TimeAccessed.ToString("yyyy-MM-dd")).FontSize(7);
//								}
//							});
//						});

//						page.Footer()
//							.AlignCenter()
//							.Text(text =>
//							{
//								text.Span("Generated by Vehicle and Driver Management System ").FontSize(10);
//								text.CurrentPageNumber().FontSize(10);
//								text.Span(" / ");
//								text.TotalPages().FontSize(10);
//							});
//					});
//				});
//			}
		





//		[HttpDelete]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var response = await _GlobalOperationLogService.Delete(id);
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception(ex.Message);
//            }

//        }
//    }
//}