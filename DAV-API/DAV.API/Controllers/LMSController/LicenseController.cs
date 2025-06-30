using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using Microsoft.AspNetCore.StaticFiles;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using DAV.Application.Services.Settings;
using DAV.Domain.Common;
using Humanizer;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Infrastructure.Migrations;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS.VMSSetting;
using Microsoft.IdentityModel.Tokens;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.ApplicantRegistration;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/license")]
    [ApiController]
    public class LicenseController : BaseController
    {
        private readonly IPracticalExamService _PracticalExamService;
        private readonly ILicenseService _LicenseService;
        private readonly IApplicantDocumentService _ApplicantDocumentService;
        private readonly IPaymentOrderService _paymentOrderService;
        private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        private readonly ILicenseInjunctionService _LicenseInjunctionService;
        private readonly ILicenseInjunctionRepository _LicenseInjunctionRepository;
        public LicenseController(IPracticalExamService practicalExamService, ILicenseService LicenseService, IApplicantDocumentService applicantDocumentService, IPaymentOrderService paymentOrderService,
            ILogger<ApplicantDocumentController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService, ILicenseInjunctionService LicenseInjunctionService, ILicenseInjunctionRepository LiceneInjunctionRepository)
        {
            SetUserClaims();
            _PracticalExamService = practicalExamService;
            _LicenseInjunctionService = LicenseInjunctionService;
            _LicenseService = LicenseService;
            _paymentOrderService= paymentOrderService;
            _ApplicantDocumentService = applicantDocumentService ?? throw new ArgumentNullException(nameof(applicantDocumentService));
            _logger = logger;
            _log = globalOperationLogService;
            _user = user;
            _LicenseInjunctionRepository = LiceneInjunctionRepository;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _LicenseService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<LicenseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _LicenseService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _LicenseService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("temporary/{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseDto>), 200)]
        public async Task<IActionResult> PrintTempById(int id)
        {
            try
            {
                var response = await _LicenseService.GetById(id);
                if (response.Data != null)
                {
                    //check payment
                    if(response.Data.PaymentOrderId==null || response.Data.PaymentOrderId==0)
                    {
                        int paymentOderid = 0;
                        var paymentResponse = await _paymentOrderService.GetListByCategoryAndSourceId(PaymentCategory.License, id);
                        var paidList = paymentResponse.Where(p => p.IsPaid == true).OrderBy(x => x.PaymentOrderId);
                        foreach (var item in paidList)
                        {
                            var appSched = await _LicenseService.GetByPaymentId(item.PaymentOrderId);
                            if (appSched.Data == null)
                            {
                                paymentOderid = item.PaymentOrderId;
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }

                        if (paymentOderid == 0)
                        {
                            return BadRequest("Applicant has not paid for license.");
                        }
                        else
                        {
                            #region apply the paymentordr
                            var licenseResp =await _LicenseService.GetById(id);
                            LicenseDto license =licenseResp.Data;
                            license.PaymentOrderId = paymentOderid;
                            var updatelicenseDto = await _LicenseService.Edit(license);
                            #endregion

                        }
                    }
                   
                    LicenseDto licenseDto= response.Data;
                    if (licenseDto.ApplicantId != null)
                    {
                        var practicalresponse = await _PracticalExamService.GetPassByApplicantId((int)licenseDto.ApplicantId);
                        if (practicalresponse.Data != null)
                        {
                            licenseDto.IssueDay = practicalresponse.Data.ExamDay;
                            licenseDto.IssueMonth = practicalresponse.Data.ExamMonth;
                            licenseDto.IssueYear = practicalresponse.Data.ExamYear;

                            DateTime expire = XAPI.EthiopicDateTime.GetGregorianDate(licenseDto.IssueDay, licenseDto.IssueMonth, licenseDto.IssueYear).AddYears(2);
                            licenseDto.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expire.Day,expire.Month,expire.Year);
                            licenseDto.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expire.Day, expire.Month, expire.Year);
                            licenseDto.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expire.Day, expire.Month, expire.Year);
                            return Ok(licenseDto);
                        }
                    }
                    return Ok(licenseDto);
                }

                return BadRequest(new { message = "Practical exam not found." });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list-by-id/{id}")]
        [ProducesResponseType(typeof(List<LicenseDto>), 200)]
        public async Task<IActionResult> GetListById(int id)
        {
            try
            {
                var response = await _LicenseService.GetListById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("Recentlist")]
        [ProducesResponseType(typeof(List<LicenseDto>), 200)]
        public async Task<IActionResult> GetAllS()
        {
            var response = await _LicenseService.GetListS();
            return Ok(response);
        }
		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(LicenseDto), 200)]
		public async Task<IActionResult> Post([FromBody] LicenseDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			//if (dto.ApplicantId == null || dto.ApplicantId <= 0)
			//{
			//	return BadRequest("ApplicantId is required and must be greater than 0.");
			//}

			try
			{
				if (_LicenseService == null)
				{
					throw new InvalidOperationException("LicenseService is not initialized.");
				}

				// Check if a license already exists for the provided ApplicantId
				//var license = await _LicenseService.GetByApplicantId(dto.ApplicantId.Value);

				//if (license?.Data != null && license.Data.ApplicantId != null)
				//{
				//	return BadRequest($"ApplicantId {dto.ApplicantId} already exists.");
				//}

				// Ensure the ApplicantId exists in the database before proceeding
				//var applicantExists = await _user.CheckApplicantExists(dto.ApplicantId.Value);
				//if (!applicantExists)
				//{
				//    return BadRequest($"ApplicantId {dto.ApplicantId} does not exist.");
				//}

				// Process license creation or update
				var response = await _LicenseService.Edit(dto);

				string preparedUserName = User?.Identity?.Name ?? "Unknown";

				if (_user == null)
				{
					throw new InvalidOperationException("User service is not initialized.");
				}

				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = user?.UserName ?? "Unknown";

				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				if (_log == null)
				{
					throw new InvalidOperationException("Log service is not initialized.");
				}

				await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Applicant Registration with Id {dto.ApplicantId}",
					Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "License Registration Update in License Management"
				});

				response = await _LicenseService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				// Return error with detailed exception message for debugging
				return StatusCode(500, new { Message = "An error occurred while processing your request.", Details = ex.Message });
			}
		}




		[HttpGet("CheckUnique/{applicantId}")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CheckUnique(int? applicantId,int licenseType)
        {
            try
            {
                if (applicantId == null || applicantId <= 0)
                {
                    return BadRequest("Invalid or missing License Id.");
                }

                // Call the service to check if the registration number is unique
                bool isUnique = await _LicenseService.IsRegistrationNumberUniqueAsync(applicantId.Value,licenseType);

                // If not unique, return a bad request with a descriptive message
                if (!isUnique)
                {
                    return BadRequest("Applicant Id already exists.");
                }

                // Return the result as OK if the applicant ID is unique
                return Ok(true);
            }
            catch (Exception ex)
            {
                // Log the error message and return an internal server error response
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseDto), 200)]
        public async Task<IActionResult> Put([FromBody] LicenseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Set the ModifiedDate to the current date

                if (_LicenseService == null)
                {
                    throw new InvalidOperationException("ApplicantService is not initialized.");
                }

                var license = await _LicenseService.GetById(dto.LicenseId);

                //if (license.Data!= null)
                //{
                //    dto.FirstName= license.Data.FirstName;
                //    dto.MiddleName = license.Data.MiddleName;
                //    dto.LastName= license.Data.LastName;
                //    //dto.FirstNameEnglish= license.Data.FirstNameEnglish;
                //    //dto.MiddleNameEnglish=license.Data.MiddleNameEnglish;
                //    //dto.LastNameEnglish= license.Data.LastNameEnglish;
                //}
                if (license?.Data.IsTransfered == true)
                {
                    return BadRequest("እዚ መንጃ ፍቃድ አብ ትሕቲ እግድ ስለ ዝኮነ ምስትክካል ኮነ ትራንስፈር አይካልን!! /*This License is currently under an approved is allreadyTransfered and cannot be updated.*/");
                }

                // Step 3: Retrieve LicenseInjunction based on LicenseId
                var licenseInjunctions = await _LicenseInjunctionRepository.GetByLicenseIdAsync(license.Data.LicenseId);

                // Ensure there are records before sorting
                var latestInjunction = licenseInjunctions?.OrderByDescending(i => i.LicenseInjunctionId).FirstOrDefault();

                if (latestInjunction?.IsInjunctionApproved == true && latestInjunction.IsInjunctionLiftedApproved==false)
                {
                    return BadRequest("This License is currently under an approved injunction and cannot be updated.");
                }


                // Continue with the update operation if no active injunction is found

                var response = await _LicenseService.Edit(dto);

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

                 response = await _LicenseService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw;
            }
            var responseexpiraton = await _LicenseService.GetList();
            foreach( var item in responseexpiraton)
            {
                
            }
            return Ok(responseexpiraton);
        }
        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(ApiResponse<List<LicenseDto>>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetFiltered([FromQuery] LicenseSearchDto searchDto)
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
                var response = await _LicenseService.GetFiltered(searchDto);

                if (response == null || !response.Any())
                {
                    return Ok(new ApiResponse<object>
                    {
                        Success = true,
                        Message = "No records found matching the search criteria",
                        Data = new List<LicenseDto>()
                    });
                }

                return Ok(new ApiResponse<List<LicenseDto>>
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
                var response = await _LicenseService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("photo")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicensePhotoDto), 200)]
        public async Task<IActionResult> PostPhoto([FromForm] LicensePhotoDto dto)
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
                var uploadsFolder = Path.Combine(rootPath, $"uploads/license/{dto.LicenseId}");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                dto.FileName = dto.File.FileName;
                dto.FileSize = dto.File.Length;

                var filePath = Path.Combine(uploadsFolder, dto.FileName);
                filePath = RemoveRootPath(filePath);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }

                var getResponse = await _LicenseService.GetById(dto.LicenseId);
                if (getResponse == null || getResponse.Data == null)
                {
                    return NotFound("License not found.");
                }

                var licenseDto = getResponse.Data;
                licenseDto.Photo = filePath;

                var editResponse = await _LicenseService.Edit(licenseDto);
                if (editResponse == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error updating license.");
                }

                return CreatedAtRoute("", new { id = editResponse.Id }, editResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
            }
        }
        [HttpGet("information")]
        [ProducesResponseType(typeof(DriversInformationDto), 200)]
        [ProducesResponseType(404)] // To handle cases when no data is found
        public async Task<IActionResult> GetInfo([FromQuery] LicenseInfoDto searchingDto)
        {
            // Ensure that at least one search parameter is provided
            if (searchingDto.LicenseId == null || searchingDto.LicenseId <= 0)
            {
                return BadRequest("At least one search parameter (LicenseId or ApplicantId) must be provided.");
            }



            // Call the service to get vehicle information
            var response = await _LicenseService.GetDriversInfoAsync(searchingDto);

            // Return 404 if no data is found
            if (response == null)
            {
                return NotFound($"No license information found for the provided criteria.");
            }

            // Return the vehicle information
            return Ok(response);
        }

        [HttpGet("CheckUnique")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CheckUnique([FromQuery] string? phoneNumber, [FromQuery] string? fullName, [FromQuery] int licenseTypeId, [FromQuery] string oldLicence)
        {
            try
            {
                // Check uniqueness
                bool isUnique = await _LicenseService.IsTransferLicenseUniqueAsync(phoneNumber, fullName, licenseTypeId,  oldLicence);
                return Ok(isUnique);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error checking uniqueness: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to check uniqueness");
            }
        }


        [HttpGet("Update")]
        public async Task<IActionResult> Update()
        {
            var response = await _LicenseService.GetList();
            foreach (var r in response)
            {
                if (r.ExpirationDate != null && r.ExpirationDay==0)
                {
                    r.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(r.ExpirationDate.Value.Day, r.ExpirationDate.Value.Month, r.ExpirationDate.Value.Year);
                    r.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(r.ExpirationDate.Value.Day, r.ExpirationDate.Value.Month, r.ExpirationDate.Value.Year);
                    r.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(r.ExpirationDate.Value.Day, r.ExpirationDate.Value.Month, r.ExpirationDate.Value.Year);
                    var editResponse = await _LicenseService.Edit(r);
                }
            }
                return Ok("Done");
        }
        [HttpGet("Update-issue")]
        public async Task<IActionResult> UpdateIssue()
        {
            var response = await _LicenseService.GetList();
            foreach (var r in response)
            {
                if ( r.IssueDate!=null && r.IssueDay==0)
                {
                    r.IssueDay = XAPI.EthiopicDateTime.GetEthiopicDay(r.IssueDate.Day, r.IssueDate.Month, r.IssueDate.Year);
                    r.IssueMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(r.IssueDate.Day, r.IssueDate.Month, r.IssueDate.Year);
                    r.IssueYear = XAPI.EthiopicDateTime.GetEthiopicYear(r.IssueDate.Day, r.IssueDate.Month, r.IssueDate.Year);
                    var editResponse = await _LicenseService.Edit(r);
                }
            }
                return Ok("Done");
        }   
        [HttpGet("Update-birth")]
        public async Task<IActionResult> UpdateBirth()
        {
            var response = await _LicenseService.GetList();
            foreach (var r in response)
            {
                if (r.BirthDate != null && r.BirthDay==0)
                {
                    r.BirthDay = XAPI.EthiopicDateTime.GetEthiopicDay(r.BirthDate.Day, r.BirthDate.Month, r.BirthDate.Year);
                    r.BirthMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(r.BirthDate.Day, r.BirthDate.Month, r.BirthDate.Year);
                    r.BirthYear = XAPI.EthiopicDateTime.GetEthiopicYear(r.BirthDate.Day, r.BirthDate.Month, r.BirthDate.Year);
                   var editResponse = await _LicenseService.Edit(r);
                }
            }
                return Ok("Done");
        }
        [HttpGet("Update2")]
        public async Task<IActionResult> Update2()
        {
            var response = await _LicenseService.GetList();

            foreach (var r in response)
            {
                if ((r.ExpirationDate == DateTime.MinValue || r.ExpirationDate == null) && r.ExpirationDay != 0)
                {
                    r.ExpirationDate = XAPI.EthiopicDateTime.GetGregorianDate(r.ExpirationDay, r.ExpirationMonth,r.ExpirationYear);
                    var editResponse = await _LicenseService.Edit(r);
                }
            }

            return Ok("Done");
        }

        private string RemoveRootPath(string path)
        {
            string keyword = "uploads";
            int index = path.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                return path.Substring(index);
            }
            else
            {
                return path;
            }
        }
    }
}
