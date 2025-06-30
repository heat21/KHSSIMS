using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Services.ApplicantServices;
using Microsoft.AspNetCore.StaticFiles;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.API.Controllers.VMS;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.Settings;
namespace DAV.API.Controllers.LMSController
{
    [Route("api/Applicant")]
    [ApiController]
    public class ApplicantController : BaseController
    {
        private readonly IApplicantService _ApplicantService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly IEducationLevelService _educatinonlevelService;

        private readonly IApplicantExamScheduleService _IApplicantExamScheduleService;
        private readonly IApplicantDocumentService _ApplicantDocumentService;
        private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger
              private readonly IGlobalOperationLogService _log;
               private readonly IUserService _user;

        public ApplicantController(IApplicantService ApplicantService, IApplicantExamScheduleService applicantExamScheduleService, IApplicantDocumentService applicantDocumentService, 
            ILogger<ApplicantDocumentController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService, ILicenseTypeService licenseType, IEducationLevelService educationLevel)
        {
            SetUserClaims();
            _ApplicantService = ApplicantService;
            _ApplicantDocumentService = applicantDocumentService;
            _IApplicantExamScheduleService=applicantExamScheduleService;
            _logger = logger;
            _log = globalOperationLogService;
            _user = user;
            _licenseTypeService = licenseType;
            _educatinonlevelService = educationLevel;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _ApplicantService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ApplicantDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _ApplicantService.GetList();
            return Ok(response);
        }

        [HttpGet("schedule-list/{id}")]
        [ProducesResponseType(typeof(List<ApplicantDto>), 200)]
        public async Task<IActionResult> GetScheduledApplicants(int id)
        {
            var scheduled=await _IApplicantExamScheduleService.GetScheduedList(id);
            
            var response = await _ApplicantService.GetScheduedList(scheduled.Select(x=>x.ApplicantId).ToList());
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _ApplicantService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet("list-by-id/{id}")]
        [ProducesResponseType(typeof(List<ApplicantDto>), 200)]
        public async Task<IActionResult> GetListById(int id)
        {
            try
            {
                var response = await _ApplicantService.GetListById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("Recentlist")]
        [ProducesResponseType(typeof(List<ApplicantDto>), 200)]
        public async Task<IActionResult> GetAllS()
        {
            var response = await _ApplicantService.GetListS();
            return Ok(response);
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ApplicantDto), 200)]
        public async Task<IActionResult> Post([FromBody] ApplicantDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Ensure the User object and Identity are not null
               

                var licenseType = await _licenseTypeService.GetById(dto.LicenseTypeId);
                if (licenseType?.Data == null)
                {
                    return BadRequest(new { Message = "License type not found." });
                }

                var educationLevel = await _educatinonlevelService.GetById(dto.EducationLevelId);
                if (educationLevel?.Data == null)
                {
                    return BadRequest(new { Message = "Education level not found." });
                }

                var requiredEducationLevel = await _educatinonlevelService.GetById(licenseType.Data.EducationLevelId);
                if (requiredEducationLevel?.Data == null)
                {
                    return BadRequest(new
                    { Message = "Required education level for the license type not found." });
                }

                if (educationLevel.Data.EducationLevelId == null)
                {
                    return BadRequest(new
                    
                    { Message = "The selected education level is not valid." });
                }

                if (educationLevel.Data.Index < requiredEducationLevel.Data.Index)
                {
                    return BadRequest(new
                    {
                        Message = $"The education level selected ({educationLevel.Data.Name}) is not sufficient for the license type ({licenseType.Data.Name})."
                    });
                }

                var response = await _ApplicantService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                if (user == null)
                {
                    return BadRequest(new { Message = "User not found." });
                }

                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"created new Applicant with this Id {dto.PhoneNumber}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Registration in License Managment"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging and return a friendly error message
                // _logger.LogError(ex, "An error occurred while processing the request."); (Optional: add a logger here)
                return StatusCode(500, new { Message = "An internal server error occurred. Please try again later." });
            }
        }


        [HttpGet("CheckUnique/{firstName}/{middleName}/{lastName}/{phoneNumber}")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CheckUnique(string firstName, string middleName, string lastName, string phoneNumber, int licenseTypeId)
        {
            try
            {
                // Call the service to check if the registration number is unique
                bool isUnique = await _ApplicantService.IsRegistrationNumberUniqueAsync(firstName, middleName, lastName, phoneNumber,licenseTypeId);

                // Return the result
                return Ok(isUnique);
            }
            catch (Exception ex)
            {
                // Log the error message and return an internal server error response
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ApplicantDto), 200)]
        public async Task<IActionResult> Put([FromBody] ApplicantDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Set the ModifiedDate to the current date

                if (_ApplicantService == null)
                {
                    throw new InvalidOperationException("ApplicantService is not initialized.");
                }

                var licenseType = await _licenseTypeService.GetById(dto.LicenseTypeId);
                if (licenseType?.Data == null)
                {
                    return BadRequest(new { Message = "License type not found." });
                }

                var educationLevel = await _educatinonlevelService.GetById(dto.EducationLevelId);
                if (educationLevel?.Data == null)
                {
                    return BadRequest(new { Message = "Education level not found." });
                }

                var requiredEducationLevel = await _educatinonlevelService.GetById(licenseType.Data.EducationLevelId);
                if (requiredEducationLevel?.Data == null)
                {
                    return BadRequest(new
                    { Message = "Required education level for the license type not found." });
                }

                if (educationLevel.Data.EducationLevelId == null)
                {
                    return BadRequest(new

                    { Message = "The selected education level is not valid." });
                };

                if (educationLevel.Data.Index < requiredEducationLevel.Data.Index)
                {
                    return BadRequest(new
                    {
                        Message = $"The education level selected {educationLevel.Data.Name} is not sufficient for the license type {licenseType.Data.Name}."
                    });
                }

                var response = await _ApplicantService.Edit(dto);

                string preparedUserName = User?.Identity?.Name ?? string.Empty;

                if (_user == null)
                {
                    throw new InvalidOperationException("User service is not initialized.");
                }

                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user?.UserName ?? "Unknown"}";

                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                if (_log == null)
                {
                    throw new InvalidOperationException("Log service is not initialized.");
                }

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User updated Applicant Registration with Id {dto.ApplicantId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "applicant Registration Update  in License Management"
                });

                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while updating vehicle registration.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(ApiResponse<List<ApplicantDto>>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetFiltered([FromQuery] ApplicantSearchDto searchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid request parameters",
                    Data = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            try
            {
                var response = await _ApplicantService.GetFiltered(searchDto);

                if (response == null || !response.Any())
                {
                    return Ok(new ApiResponse<object>
                    {
                        Success = true,
                        Message = "No records found matching the search criteria",
                        Data = new List<ApplicantDto>()
                    });
                }

                return Ok(new ApiResponse<List<ApplicantDto>>
                {
                    Success = true,
                    Message = "Records retrieved successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching filtered exams");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Data = ex.Message
                });
            }
        }

        // Add this DTO in your common project
        public class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public T Data { get; set; }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _ApplicantService.Delete(id);
                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost("photo")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ApplicantDocumentDto), 200)]
        public async Task<IActionResult> PostPhoto([FromForm] ApplicantDocumentDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var rootPath = Directory.GetCurrentDirectory();
                var uploadsFolder = Path.Combine(rootPath, $"uploads\\applicant\\{dto.ApplicantId}");

                // Create the uploads folder if it doesn't exist
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Construct the file path
                var filePath = Path.Combine(uploadsFolder, dto.File.FileName);
                filePath = removeRootPath(filePath);

                // Save the uploaded file to the specified path
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }

                // Update the DTO with file details
                var getresponse = await _ApplicantService.GetById(dto.ApplicantId);
                ApplicantDto applicantDto = getresponse.Data;
                applicantDto.ApplicantPhoto = filePath;
                var editresponse = await _ApplicantService.Edit(applicantDto);
                return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);

            }
            catch (Exception ex)
            {
                // Log the exception using ILogger
                _logger.LogError(ex, "Error uploading file: {Message}", ex.Message);

                // Handle exceptions and return appropriate error response
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
            }
        }

        private string removeRootPath(string path)
        {
            string keyword = "uploads";
            int index = path.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                return path.Substring(index);
            }
            else
            {
                return path; // Keyword not found, return the original path
            }
        }

        private string GetContentType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }
    }
}