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
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/exam-place")]
    [ApiController]
    public class ExamPlaceController : BaseController
    {
        private readonly IExamPlaceService _ExamPlaceService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public ExamPlaceController(IExamPlaceService ExamPlaceService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _ExamPlaceService = ExamPlaceService;
            _user = user;
            _log = globalOperationLogService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ExamPlaceDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _ExamPlaceService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ExamPlaceDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _ExamPlaceService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ExamPlaceDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _ExamPlaceService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamPlaceDto), 200)]
        public async Task<IActionResult> Post([FromBody] ExamPlaceDto dto)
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

                string ipAddress = GetLocalIPAddress();
                string macAddress = GetMacAddress();
                await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    MacAddress = macAddress,
                    Description = $"User created new Examiner with this place {dto.Place}",
                    Module = Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " ExamPlace Registration in Setting"
                });

                var response = await _ExamPlaceService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }



        private string GetMacAddress()
        {
            string localIp = GetLocalIPAddress(); // Get valid IPv4 address

            foreach (var netInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                var ipProperties = netInterface.GetIPProperties();
                foreach (var unicast in ipProperties.UnicastAddresses)
                {
                    if (unicast.Address.ToString() == localIp)
                    {
                        return netInterface.GetPhysicalAddress().ToString();
                    }
                }
            }
            return "MAC Address Not Found";
        }



        private string GetLocalIPAddress()
        {
            foreach (var netInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                var ipProperties = netInterface.GetIPProperties();
                foreach (var unicast in ipProperties.UnicastAddresses)
                {
                    if (unicast.Address.AddressFamily == AddressFamily.InterNetwork // IPv4 Only
                        && !IPAddress.IsLoopback(unicast.Address) // Exclude 127.0.0.1
                        && !unicast.Address.ToString().StartsWith("169.254")) // Exclude APIPA
                    {
                        return unicast.Address.ToString();
                    }
                }
            }
            return "IP Not Found";
        }



        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamPlaceDto), 200)]
        public async Task<IActionResult> Put([FromBody] ExamPlaceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                if (_ExamPlaceService == null)
                {
                    throw new InvalidOperationException("ExamPlaceService is not initialized.");
                }

                var response = await _ExamPlaceService.Edit(dto);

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
                    Description = $"User updated   ExamPlace Registration with Id {dto.ExamPlaceId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " ExamPlace  Registration Update in License Management"
                });
                 response = await _ExamPlaceService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _ExamPlaceService.Delete(id);
                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}