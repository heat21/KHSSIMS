using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using Humanizer;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using DAV.Domain.Models.LMS.Examination;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/exam-schedule")]
    [ApiController]
    public class ExamScheduleController : BaseController
    {
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleService _examApplicantScheduleService;
        private readonly IExamShiftService _examShiftService;
        private readonly IApplicantService _applicantService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;

        public ExamScheduleController(
            IExamScheduleService examScheduleService,
            IExamShiftService examShiftService,
            IApplicantExamScheduleService examApplicantScheduleService,
            IApplicantService applicantService,
            IUserService user,
            IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _examScheduleService = examScheduleService;
            _examShiftService = examShiftService;
            _examApplicantScheduleService = examApplicantScheduleService;
            _applicantService = applicantService;
            _log = globalOperationLogService;
            _user = user;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ExamScheduleDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _examScheduleService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ExamScheduleDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var oldSchedules = await _examApplicantScheduleService.GetNoNameList();
            foreach (var oldSchedule in oldSchedules)
            {
                var applicantResponse = await _applicantService.GetById(oldSchedule.ApplicantId);
                oldSchedule.FullName = $"{applicantResponse.Data.FirstName} {applicantResponse.Data.MiddleName} {applicantResponse.Data.LastName}";
                await _examApplicantScheduleService.Edit(oldSchedule);
            }
            var response = await _examScheduleService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ExamScheduleDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _examScheduleService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamScheduleDto), 200)]
        public async Task<IActionResult> Post([FromBody] ExamScheduleDto dto)
        {
            var shiftResponse = await _examShiftService.GetById(dto.ExamShiftId);
            dto.StartTime = shiftResponse.Data.StartTime;
            dto.EndTime = shiftResponse.Data.EndTime;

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
                    Description = $"User created new Schedule with this Exam TYpe {dto.ExamType}",
                    Module = Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Schedule Registration in License Managment"
                });

                var response = await _examScheduleService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
        [ProducesResponseType(typeof(ExamScheduleDto), 200)]
        public async Task<IActionResult> Put([FromBody] ExamScheduleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Set the ModifiedDate to the current date
                if (_examScheduleService == null)
                {
                    throw new InvalidOperationException("ExamScheduleService is not initialized.");
                }

                var response = await _examScheduleService.Edit(dto);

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
                    Description = $"User updated Schedule Registration with Id {dto.ExamScheduleId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Schedule  Registration Update in License Management"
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
                var response = await _examScheduleService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(List<ExamScheduleDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetFiltered([FromQuery] ExamScheduleSearchDto searchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Log searchDto for debugging
               // _logger.LogInformation("Search DTO: {@SearchDto}", searchDto);

                var response = await _examScheduleService.GetFiltered(searchDto);

                // Check if response is empty
                if (response == null || !response.Any())
                {
                    return NoContent();
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error occurred while fetching filtered.");
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
