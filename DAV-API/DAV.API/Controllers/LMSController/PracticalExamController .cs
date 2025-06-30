using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging; // Ensure this namespace is included
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain.Models.VMS;
using System.Linq;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.Auth;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Serilog;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/practical-exam")]
    [ApiController]
    public class PracticalExamController : BaseController
    {
        private readonly IPracticalExamService _PracticalExamService;
        private readonly ILicenseService _LicenseService;
        private readonly ILicenseInjunctionService _LicenseInjunctionService;
        private readonly ILogger<PracticalExamController> _logger;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;// Add logger

        // Constructor with ILogger injected
        public PracticalExamController(IPracticalExamService PracticalExamService, ILicenseService LicenseService, ILicenseInjunctionService licenseInjunctionService, ILogger<PracticalExamController> logger, IUserService userService, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _PracticalExamService = PracticalExamService;
            _logger = logger;
            _LicenseService = LicenseService;// Initialize the logger
            _LicenseInjunctionService = licenseInjunctionService;
            _user = userService;
            _log = globalOperationLogService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<PracticalExamDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _PracticalExamService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<PracticalExamDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _PracticalExamService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<PracticalExamDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _PracticalExamService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching exam by ID."); // Log error
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(List<PracticalExamDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetFiltered([FromQuery] PracticaSearchDto searchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Log searchDto for debugging
                _logger.LogInformation("Search DTO: {@SearchDto}", searchDto);

                var response = await _PracticalExamService.GetFiltered(searchDto);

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
        [HttpGet("Recentlist")]
        [ProducesResponseType(typeof(List<PracticalExamDto>), 200)]
        public async Task<IActionResult> GetAllS()
        {
            var response = await _PracticalExamService.GetListS();
            return Ok(response);
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(PracticalExamDto), 200)]
        public async Task<IActionResult> Post([FromBody] PracticalExamDto dto)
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
                    Description = $"User created new Examiner with this place {dto.ExamDate}",
                    Module = Application.Dtos.VMS.Modules.Setting,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = " ExamPlace Registration in Setting"
                });

                var response = await _PracticalExamService.Create(dto);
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
        [ProducesResponseType(typeof(PracticalExamDto), 200)]
        public async Task<IActionResult> Put([FromBody] PracticalExamDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _PracticalExamService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating practical exam."); // Log error
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _PracticalExamService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting practical exam."); // Log error
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
