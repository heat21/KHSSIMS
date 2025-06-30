//using Microsoft.AspNetCore.Mvc;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Domain.Common.Pagination;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Services.Settings;
//using QuestPDF.Fluent;
//using QuestPDF.Infrastructure;
//using System.IO;
//using System.Threading.Tasks;
//using QuestPDF.Helpers;

//using QuestPDF.Drawing;
//using QuestPDF.Previewer;
//using System;
//using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
//using Microsoft.AspNetCore.StaticFiles;
//using DAV.Application.Dtos.VMS;
//using DAV.API.Controllers.LMSController;
//using DAV.Application.Dtos.VMS.VMSSetting;
//using DAV.Application.Services.AuthServices;
//using DAV.Application.Services.VMSServices;

//namespace DAV.API.Controllers.Settings
//{
//    [Route("api/Owner")]
//    [ApiController]
//    public class OwnerController : BaseController
//    {
//        private readonly IOwnerService _ownerService;
//        private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger
//		private readonly IGlobalOperationLogService _log;
//		private readonly IUserService _user;
//		public OwnerController(IOwnerService ownerService, ILogger<ApplicantDocumentController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService)
//        {
//            SetUserClaims();
//            _ownerService = ownerService;
//            _logger = logger;
//			_log = globalOperationLogService;
//			_user = user;
//		}

//        [HttpGet]
//        [ProducesResponseType(typeof(ApiItemResponse<OwnerDto>), 200)]
//        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
//        {
//            var response = await _ownerService.GetAll(pageable);
//            return Ok(response);
//        }

//        [HttpGet("list")]
//        [ProducesResponseType(typeof(List<OwnerDto>), 200)]
//        public async Task<IActionResult> GetAll()
//        {
//            var response = await _ownerService.GetList();
//            return Ok(response);
//        }
//        [HttpGet("listS")]
//        [ProducesResponseType(typeof(List<OwnerDto>), 200)]
//        public async Task<IActionResult> GetAllS()
//        {
//            var response = await _ownerService.GetListS();
//            return Ok(response);
//        }

//        [HttpGet("{id}")]
//        [ProducesResponseType(typeof(ApiItemResponse<OwnerDto>), 200)]
//        public async Task<IActionResult> GetById(int id)
//        {
//            try
//            {
//                var response = await _ownerService.GetById(id);
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }
//        [HttpGet("current-owner/{vehicleId}")]
//        [ProducesResponseType(typeof(ApiItemResponse<OwnerDto>), 200)]
//        public async Task<IActionResult> GetCurrentVehicleOwnerById(int vehicleId)
//        {
//            try
//            {
//                var response = await _ownerService.GetCurrentOwner(vehicleId);
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }
//        //[HttpGet("Previous-owner/{vehicleId}")]
//        //[ProducesResponseType(typeof(ApiItemResponse<OwnerDto>), 200)]
//        //public async Task<IActionResult> GetPreviousVehicleOwnerById(int vehicleId)
//        //{
//        //    try
//        //    {
//        //        var response = await _ownerService.GetPreviousRecentOwner(vehicleId);
//        //        return Ok(response);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//        //    }
//        //}
//        [HttpGet("Injucted-owner/{vehicleInjunctionId}")]
//        [ProducesResponseType(typeof(ApiItemResponse<OwnerDto>), 200)]
//        public async Task<IActionResult> GetVehicleOwnerById(int vehicleInjunctionId)
//        {
//            try
//            {
//                var response = await _ownerService.GetMaxInjectedOwner(vehicleInjunctionId);
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        } 
       
//        [HttpPost]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        [ProducesResponseType(typeof(OwnerDto), 200)]
//        public async Task<IActionResult> Post([FromBody] OwnerDto dto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
//            try
//            {
//                var response = await _ownerService.Create(dto);
//				string preparedUserName = User?.Identity?.Name ?? string.Empty;
//				var user = await _user.GetByUserName(preparedUserName);
//				preparedUserName = $"{user.UserName}";
//				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
//								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

//				var logRes = await _log.Create(new GlobalOperationLogDto
//				{
//					UserName = preparedUserName,
//					IpAddress = ipAddress,
//					Description = $"User create new Vehicle owner  for Vehicle id {dto.VehicleRegistrationId}",
//					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
//					Status = "Success",
//					TimeAccessed = DateTime.Now,
//					Type = "Vehicle owner  create in Vehicle Management"
//				});
//				return CreatedAtRoute("", new { id = response.Id }, response);

//			}
//			catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }

//        [HttpGet("CheckUnique/{vehicleRegistrationId}")]
//        [ProducesResponseType(typeof(bool), 200)]
//        public async Task<IActionResult> CheckUnique( int vehicleRegistrationId)
//        {
//            try
//            {
//                bool isUnique = await _ownerService.IsServiceNumberUniqueAsync( vehicleRegistrationId);
//                return Ok(isUnique);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }

//        [HttpPut]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        [ProducesResponseType(typeof(OwnerDto), 200)]
//        public async Task<IActionResult> Put([FromBody] OwnerDto dto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
//            try
//            {
//                var response = await _ownerService.Edit(dto);
//				string preparedUserName = User?.Identity?.Name ?? string.Empty;
//				var user = await _user.GetByUserName(preparedUserName);
//				preparedUserName = $"{user.UserName}";
//				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
//								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

//				var logRes = await _log.Create(new GlobalOperationLogDto
//				{
//					UserName = preparedUserName,
//					IpAddress = ipAddress,
//					Description = $"User updated Vehicle Owner for Vehicle id {dto.VehicleRegistrationId}",
//					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
//					Status = "Success",
//					TimeAccessed = DateTime.Now,
//					Type = "Vehicle Owner   Update in Vehicle Management"
//				});
//				return CreatedAtRoute("", new { id = response.Id }, response);

//			}
//			catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }


//        [HttpGet("owner-by-estimation/{estimationId}")]
//        public async Task<IActionResult> GetOwnerByEstimation(int estimationId)
//        {
//            var owner = await _ownerService.GetOwnerByEstimationId(estimationId);

//            if (owner == null)
//                return NotFound("No owner found for this estimation.");

//            return Ok(owner);
//        }


//        [HttpDelete("{id}")]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var response = await _ownerService.Delete(id);
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//            }
//        }
//        [HttpPost("photo")]
//        [ProducesResponseType(typeof(ResultMessageDto), 201)]
//        [ProducesResponseType(typeof(FileAttachmentDto), 200)]
//        public async Task<IActionResult> PostPhoto([FromForm] FileAttachmentDto dto)
//        {
//            if (dto.File == null || dto.File.Length == 0)
//            {
//                return BadRequest("No file uploaded.");
//            }
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            try
//            {
//                var rootPath = Directory.GetCurrentDirectory();
//                var uploadsFolder = Path.Combine(rootPath, $"uploads\\owner\\{dto.OwnerId}");

//                // Create the uploads folder if it doesn't exist
//                if (!Directory.Exists(uploadsFolder))
//                {
//                    Directory.CreateDirectory(uploadsFolder);
//                }

//                // Construct the file path
//                var filePath = Path.Combine(uploadsFolder, dto.File.FileName);
//                filePath = removeRootPath(filePath);

//                // Save the uploaded file to the specified path
//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await dto.File.CopyToAsync(stream);
//                }

//                // Update the DTO with file details
//                var getresponse = await _ownerService.GetById(dto.OwnerId??0);
//                OwnerDto applicantDto = getresponse.Data;
//                applicantDto.OwnerPhoto = filePath;
//                var editresponse = await _ownerService.Edit(applicantDto);
//                return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);

//            }
//            catch (Exception ex)
//            {
//                // Log the exception using ILogger
//                _logger.LogError(ex, "Error uploading file: {Message}", ex.Message);

//                // Handle exceptions and return appropriate error response
//                return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
//            }
//        }

//        private string removeRootPath(string path)
//        {
//            string keyword = "uploads";
//            int index = path.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

//            if (index != -1)
//            {
//                return path.Substring(index);
//            }
//            else
//            {
//                return path; // Keyword not found, return the original path
//            }
//        }

//        private string GetContentType(string fileName)
//        {
//            var provider = new FileExtensionContentTypeProvider();
//            if (!provider.TryGetContentType(fileName, out var contentType))
//            {
//                contentType = "application/octet-stream";
//            }
//            return contentType;
//        }
//        [HttpGet("search")]
//        [ProducesResponseType(typeof(List<OwnerDto>), 200)]
//        [ProducesResponseType(400)]
//        public async Task<IActionResult> GetFiltered([FromQuery] VehicleRegistrationSearchDto searchDto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            try
//            {
//                // Log searchDto for debugging
//                _logger.LogInformation("Search DTO: {@SearchDto}", searchDto);

//                var response = await _ownerService.GetFiltered(searchDto);

//                // Check if response is empty
//                if (response == null || !response.Any())
//                {
//                    return NoContent();
//                }

//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error occurred while fetching filtered vehicle registrations.");
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }

//        //[HttpGet("GeneratePdf/{id}")]
//        //[ProducesResponseType(typeof(string), 200)]
//        //public async Task<IActionResult> GeneratePdf(int id)
//        //{
//        //    try
//        //    {
//        //        var response = await _ownerService.GetById(id);

//        //        if (!response.Success)
//        //        {
//        //            return NotFound("Owner not found");
//        //        }

//        //        var owner = response.Data;

//        //        using var pdfStream = new MemoryStream();
//        //        var document = CreateOwnerPdf(owner);

//        //        // Generate the PDF document and write it to the stream
//        //        document.GeneratePdf(pdfStream);
//        //        pdfStream.Position = 0;

//        //        // Assuming you want to return the file directly, uncomment the following line if needed
//        //        // return File(pdfStream, "application/pdf", "OwnerDetails.pdf");

//        //        // If you need to upload to cloud storage and return the URL, use this:
//        //        var pdfUrl = UploadToCloudStorage(pdfStream);
//        //        return Ok(pdfUrl);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
//        //    }
//        //}

//        //private Document CreateOwnerPdf(OwnerDto owner)
//        //{
//        //    return Document.Create(container =>
//        //    {
//        //        container.Page(page =>
//        //        {
//        //            page.Margin(1, Unit.Inch);
//        //            page.Size(PageSizes.A4);
//        //            page.Content()
//        //                .Column(column =>
//        //                {
//        //                    column.Spacing(10);

//        //                    column.Item().Text("Owner Details").Bold().FontSize(16);
//        //                    column.Item().Text($"Registration Number: {owner.ServiceNumber}");
//        //                    column.Item().Text($"Owner Type: {owner.OwnerType}");

//        //                    // Add conditional fields based on OwnerType
//        //                    if (owner.OwnerType == OwnerType.Individual)
//        //                    {
//        //                        column.Item().Text($"First Name: {owner.FristName}");
//        //                        column.Item().Text($"Middle Name: {owner.MiddleName}");
//        //                        column.Item().Text($"Last Name: {owner.LastName}");
//        //                        column.Item().Text($"Local First Name: {owner.LocalLanguageFristName}");
//        //                        column.Item().Text($"Local Middle Name: {owner.LocalLanguageMiddleName}");
//        //                        column.Item().Text($"Local Last Name: {owner.LocalLanguageLastName}");
//        //                        column.Item().Text($"Gender: {owner.Gender}");
//        //                        column.Item().Text($"Profession: {owner.Profession}");
//        //                    }
//        //                    else if (owner.OwnerType == OwnerType.Government)
//        //                    {
//        //                        column.Item().Text($"Government Body Name: {owner.GovernmentBodyOwnerName}");
//        //                        column.Item().Text($"Government Body Local Name: {owner.GovernmentBodyOwnerLocalName}");
//        //                    }
//        //                    else if (owner.OwnerType == OwnerType.Company)
//        //                    {
//        //                        column.Item().Text($"Organization Name: {owner.OrganizationName}");
//        //                        column.Item().Text($"Organization Local Name: {owner.OrganizationLocalName}");
//        //                    }
//        //                    else if (owner.OwnerType == OwnerType.Group)
//        //                    {
//        //                        column.Item().Text($"Group Name: {owner.GroupName}");
//        //                        column.Item().Text($"Group Local Name: {owner.GroupLocalName}");
//        //                    }

//        //                    // Add common fields
//        //                    if (owner.OwnerType == OwnerType.Government || owner.OwnerType == OwnerType.Company)
//        //                    {
//        //                        column.Item().Text($"Website: {owner.Website}");
//        //                        column.Item().Text($"POBox: {owner.POBox}");
//        //                        column.Item().Text($"Fax: {owner.Fax}");
//        //                        column.Item().Text($"Tin Number: {owner.TinNo}");
//        //                    }

//        //                    column.Item().Text($"House Number: {owner.HouseNumber}");
//        //                    column.Item().Text($"Phone Number: {owner.PhoneNumber}");
//        //                    column.Item().Text($"Secondary Phone Number: {owner.SecondaryPhoneNumber}");
//        //                    column.Item().Text($"Email Address: {owner.EmailAddress}");
//        //                    column.Item().Text($"Country: {owner.CountryId}");
//        //                    column.Item().Text($"Region: {owner.RegionId}");
//        //                    column.Item().Text($"Zone: {owner.ZoneId}");
//        //                    column.Item().Text($"Wereda: {owner.WeredaId}");
//        //                    column.Item().Text($"Kebele: {owner.KebeleId}");
//        //                    column.Item().Text($"Remark: {owner.Remark}");
//        //                });
//        //        });
//        //    });
//        //}

//        //private string UploadToCloudStorage(Stream pdfStream)
//        //{
//        //    // Implement your logic to upload the PDF to cloud storage and return the URL
//        //    // For example, you might use Azure Blob Storage or AWS S3
//        //    // Return the URL to the uploaded PDF
//        //    return "https://example.com/path/to/pdf";
//        //}

//    }
//}