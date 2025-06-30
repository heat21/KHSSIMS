using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/Exam-Setting")]
    [ApiController]
    public class ExamSettingController : BaseController
    {
        private readonly IExamSettingService _ExamSettingService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public ExamSettingController(IExamSettingService ExamSettingService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _ExamSettingService = ExamSettingService;
            _user = user;
            _log = globalOperationLogService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ExamSettingDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _ExamSettingService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ExamSettingDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _ExamSettingService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ExamSettingDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _ExamSettingService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamSettingDto), 200)]
        public async Task<IActionResult> Post([FromBody] ExamSettingDto dto)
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
                    Description = $"User created new ExamSetting with this Id {dto.ExamSettingId}",
                    Module = Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " ExamSetting Registration in License Managment"
                });
                var response = await _ExamSettingService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception )
            {
                throw;
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamSettingDto), 200)]
        public async Task<IActionResult> Put([FromBody] ExamSettingDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                if (_ExamSettingService == null)
                {
                    throw new InvalidOperationException("ExamSettingCategoryService is not initialized.");
                }

                var response = await _ExamSettingService.Edit(dto);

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
                    Description = $"User updated ExamSetting Registration with Id {dto.ExamSettingId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " ExamSetting  Registration Update in License Management"
                });
                 response = await _ExamSettingService.Edit(dto);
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
                var response = await _ExamSettingService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}