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
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/additional-license")]
    [ApiController]
    public class AdditionalLicenseController : BaseController
    {
        private readonly IAdditionalLicenseService _AdditionalLicenseService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public AdditionalLicenseController(IAdditionalLicenseService AdditionalLicenseService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _AdditionalLicenseService = AdditionalLicenseService;
            _user = user; 
        _log = globalOperationLogService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AdditionalLicenseDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _AdditionalLicenseService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AdditionalLicenseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _AdditionalLicenseService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantAdditionalLicenseDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _AdditionalLicenseService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AdditionalLicenseDto), 200)]
        public async Task<IActionResult> Post([FromBody] AdditionalLicenseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = user.UserName;

                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User created new Addititiona lLicense with this Id {dto.AdditionalLicenseId}",
                    Module = Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Addititiona lLicense Registration in License Managment"
                });

                var response = await _AdditionalLicenseService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AdditionalLicenseDto), 200)]
        public async Task<IActionResult> Put([FromBody] AdditionalLicenseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Set the ModifiedDate to the current date
                if (_AdditionalLicenseService == null)
                {
                    throw new InvalidOperationException("AdditionalLicenseService is not initialized.");
                }

                var response = await _AdditionalLicenseService.Edit(dto);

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
                    Description = $"User updated AdditionalLicense Registration with Id {dto.AdditionalLicenseId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Additional License  Registration Update in License Management"
                });

                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                // Log the error
                // _logger.LogError(ex, "An error occurred while updating vehicle registration.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _AdditionalLicenseService.Delete(id);
                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}