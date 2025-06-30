using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-injunction")]
    [ApiController]
    public class LicenseInjunctionController : BaseController
    {
        private readonly ILicenseInjunctionService _LicenseInjunctionService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public LicenseInjunctionController(ILicenseInjunctionService LicenseInjunctionService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
			_LicenseInjunctionService = LicenseInjunctionService;
            _user = user;
            _log = globalOperationLogService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseInjunctionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _LicenseInjunctionService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<LicenseInjunctionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _LicenseInjunctionService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseInjunctionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _LicenseInjunctionService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseInjunctionDto), 200)]
        public async Task<IActionResult> Post([FromBody] LicenseInjunctionDto dto)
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
                    Description = $"User created new ExamShift with this Id {dto.LicenseId}",
                    Module = Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " LicenseInjunction Registration in ExamSetting Managment"
                });
                var response = await _LicenseInjunctionService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseInjunctionDto), 200)]
        public async Task<IActionResult> Put([FromBody] LicenseInjunctionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                if (_LicenseInjunctionService == null)
                {
                    throw new InvalidOperationException("LicenseInjunction Service is not initialized.");
                }

                var response = await _LicenseInjunctionService.Edit(dto);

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
                    Description = $"User updated ExamShift Registration with Id {dto.LicenseInjunctionId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " LicenseInjunction  Registration Update in License Management"
                });
                 response = await _LicenseInjunctionService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _LicenseInjunctionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}