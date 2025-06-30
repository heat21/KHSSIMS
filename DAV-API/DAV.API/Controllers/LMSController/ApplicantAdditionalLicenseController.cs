using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using Microsoft.Extensions.Logging;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
namespace DAV.API.Controllers.LMSController
{
    [Route("api/applicant-additional-license")]
    [ApiController]
    public class ApplicantAdditionalLicenseController : BaseController
    {
        private readonly IApplicantAdditionalLicenseService _ApplicantAdditionalLicenseService;
        private readonly ILogger<ApplicantAdditionalLicenseController> _logger; // Inject ILogger
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly IAdditionalLicenseService _additionalLicenseService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _practicalExamService;
        public ApplicantAdditionalLicenseController(IApplicantAdditionalLicenseService ApplicantAdditionalLicenseService, ILogger<ApplicantAdditionalLicenseController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService,
            ILicenseService licenseService, 
            ILicenseTypeService licenseTypeService,
            IAdditionalLicenseService additionalLicenseService,
            IExamService examService,
            IPracticalExamService practicalExamService
            )
        {
            SetUserClaims();
            _ApplicantAdditionalLicenseService = ApplicantAdditionalLicenseService;
            _logger = logger;// Initialize logger
            _user = user; ;
            _log = globalOperationLogService;
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _additionalLicenseService = additionalLicenseService;
            _examService = examService;
            _practicalExamService = practicalExamService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantAdditionalLicenseDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _ApplicantAdditionalLicenseService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ApplicantAdditionalLicenseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _ApplicantAdditionalLicenseService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantAdditionalLicenseDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _ApplicantAdditionalLicenseService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
		[HttpGet("Recentlist")]
		[ProducesResponseType(typeof(List<ApplicantAdditionalLicenseDto>), 200)]
		public async Task<IActionResult> GetAllS()
		{
			var response = await _ApplicantAdditionalLicenseService.GetListS();
			return Ok(response);
		}

       [HttpPost]
[ProducesResponseType(typeof(ResultMessageDto), 201)]
[ProducesResponseType(typeof(ApplicantAdditionalLicenseDto), 200)]
public async Task<IActionResult> Post([FromBody] ApplicantAdditionalLicenseDto dto)
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    try
    {
       

        // Check if license type has a prerequisite
        var licenseType = await _licenseTypeService.GetById(dto.LicenseTypeId);

                // If there is no prerequisite, allow saving
                if (licenseType.Data == null || licenseType.Data.PreRequest == null || licenseType.Data.PreRequest == 0)
                {
                    var createResponse = await _ApplicantAdditionalLicenseService.Create(dto);


                    string preparedUserName = User?.Identity?.Name ?? string.Empty;
                    var user = await _user.GetByUserName(preparedUserName);
                    preparedUserName = user.UserName;

                    string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                       ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                    await _log.Create(new GlobalOperationLogDto
                    {
                        UserName = preparedUserName,
                        IpAddress = ipAddress,
                        Description = $"User created new Applicant Additional License with this Applicant Id {dto.ApplicantId}",
                        Module = Modules.LicenseManagment,
                        Status = "Success",
                        TimeAccessed = DateTime.Now,
                        Type = "Applicant Additional License Registration in License Management"
                    });


                    return CreatedAtRoute("", new { id = createResponse.Id }, createResponse);
                }


                var preqlicenseType = await _licenseTypeService.GetById((int)licenseType.Data.PreRequest);

        if (preqlicenseType.Data == null)
        {
            return BadRequest(new { message = "The prerequisite license is not found." });
        }

        var license = await _licenseService.GetByApplicantId(dto.ApplicantId);
        if (license.Data != null)
        {
            if (license.Data.LicenseTypeId == licenseType.Data.PreRequest)
            {
                if (license.Data.IssueDate.AddYears(2) > DateTime.Now)
                {
                    return BadRequest("The applicant does not fulfill the requirement for this type of license due to the 2-year prerequisite.");
                }
            }
            else
            {
                // Search in additional licenses
                var additionalLicense = await _additionalLicenseService.GetByLicenseAndLicenseTypeId(license.Data.LicenseId, (int)licenseType.Data.PreRequest);
                if (additionalLicense.Data != null)
                {
                    var exam = await _examService.GetPassExamByLicenseTypeId(dto.ApplicantId, (int)licenseType.Data.PreRequest);
                    var practicalExam = await _practicalExamService.GetPassExamByLicenseTypeId(dto.ApplicantId, (int)licenseType.Data.PreRequest);

                    if (exam.Data == null)
                    {
                        return BadRequest(new { message = $"The prerequisite license {preqlicenseType.Data.Name} theory exam is not found." });
                    }

                    if (practicalExam.Data == null)
                    {
                        return BadRequest(new { message = $"The prerequisite license {preqlicenseType.Data.Name} practical exam is not found." });
                    }

                    // If both exams are not null, check the most recent date of either and ensure it is within 2 years
                    if (exam.Data != null && practicalExam.Data != null)
                    {
                        DateTime issueDate = exam.Data.ExamDate > practicalExam.Data.ExamDate ? exam.Data.ExamDate : practicalExam.Data.ExamDate;
                        if (issueDate.AddYears(2) > DateTime.Now)
                        {
                            return BadRequest(new { message = "The applicant does not fulfill the requirement for this additional type of license due to the 2-year prerequisite." });
                        }
                    }
                }
                else
                {
                    return BadRequest(new { message = $"The prerequisite license {preqlicenseType.Data.Name} is not found." });
                }
            }
        }
        else
        {
            return BadRequest(new { message = "The applicant license is not found." });
        }

        var response = await _ApplicantAdditionalLicenseService.Create(dto);
        return CreatedAtRoute("", new { id = response.Id }, response);
    }
    catch (Exception ex)
    {
        throw new Exception(ex.Message);
    }
}



        [HttpGet("CheckUnique/{applicantId}/{licenseTypeId}")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CheckUnique(int applicantId, int licenseTypeId)
        {
            try
            {
                // Call the service to check if the registration number is unique
                bool isUnique = await _ApplicantAdditionalLicenseService.IsRegistrationNumberUniqueAsync(applicantId, licenseTypeId);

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
        [ProducesResponseType(typeof(ApplicantAdditionalLicenseDto), 200)]
        public async Task<IActionResult> Put([FromBody] ApplicantAdditionalLicenseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _ApplicantAdditionalLicenseService.Edit(dto);

                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = user.UserName;

                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User update Applicant Additional License with this Applicant Id {dto.ApplicantAdditionalLicenseId}",
                    Module = Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Additional License Registration in License Management"
                });

                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(List<ApplicantAdditionalLicenseDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetFiltered([FromQuery] ApplicantAddLicenseSearchDto searchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Log searchDto for debugging
                _logger.LogInformation("Search DTO: {@SearchDto}", searchDto);

                var response = await _ApplicantAdditionalLicenseService.GetFiltered(searchDto);

                // Check if response is empty
                if (response == null || !response.Any())
                {
                    return NoContent();
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching filtered.");
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _ApplicantAdditionalLicenseService.Delete(id);
                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}