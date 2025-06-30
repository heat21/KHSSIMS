using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.VMS;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
	[Route("api/exam")]
	[ApiController]
	public class ExamController : BaseController
	{
		private readonly IExamService _ExamService;
		private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public ExamController(IExamService ExamService, ILogger<ApplicantDocumentController> logger, IGlobalOperationLogService globalOperationLogService, IUserService user)
		{
			SetUserClaims();
			_ExamService = ExamService;
			_logger = logger;
            _log = globalOperationLogService;
            _user = user;
        }
		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<ExamDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _ExamService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<ExamDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _ExamService.GetRealExamList();
			return Ok(response);
		}
        [HttpGet("listrequestpending")]
        [ProducesResponseType(typeof(List<ExamDto>), 200)]
        public async Task<IActionResult> GetAllrequest()
        {
            var response = await _ExamService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<ExamDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _ExamService.GetById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		[HttpGet("approved-list")]
		public async Task<ActionResult<IReadOnlyList<ExamDto>>> GetApprovedExams()
		{
			// 1. Verify service injection
			if (_ExamService == null)
			{
				_logger.LogError("ExamService not injected");
				return StatusCode(500, "Service not available");
			}

			try
			{
				// 2. Log pre-service call
				_logger.LogInformation($"Fetching approved exams at {DateTime.UtcNow:O}");

				// 3. Get data
				var approvedExams = await _ExamService.GetApprovedList();

				// 4. Verify response
				if (approvedExams == null)
				{
					_logger.LogError("Service returned null");
					return StatusCode(500, "Service returned unexpected null");
				}

				if (!approvedExams.Any())
				{
					_logger.LogInformation("No approved exams found (empty collection)");
					return Ok(new List<ExamDto>()); // Return empty array instead of 404
				}

				// 5. Log sample data
				_logger.LogInformation($"First exam: {JsonSerializer.Serialize(approvedExams.First())}");

				return Ok(approvedExams);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Critical error in GetApprovedExams");
				return StatusCode(500, new
				{
					Error = "Internal server error",
					Details = ex.Message
				});
			}
		}
		
		//[HttpGet("approved-list")]
		//public async Task<ActionResult<IReadOnlyList<ExamDto>>> GetApprovedExam()
		//{
		//	// 1. Verify service injection
		//	if (_ExamService == null)
		//	{
		//		_logger.LogError("ExamService not injected");
		//		return StatusCode(500, "Service not available");
		//	}

		//	try
		//	{
		//		// 2. Log pre-service call
		//		_logger.LogInformation($"Fetching approved exams at {DateTime.UtcNow:O}");

		//		// 3. Get data
		//		var approvedExams = await _ExamService.GetApprovedList();

		//		// 4. Verify response
		//		if (approvedExams == null)
		//		{
		//			_logger.LogError("Service returned null");
		//			return StatusCode(500, "Service returned unexpected null");
		//		}

		//		if (!approvedExams.Any())
		//		{
		//			_logger.LogInformation("No approved exams found (empty collection)");
		//			return Ok(new List<ExamDto>()); // Return empty array instead of 404
		//		}

		//		// 5. Log sample data
		//		_logger.LogInformation($"First exam: {JsonSerializer.Serialize(approvedExams.First())}");

		//		return Ok(approvedExams);
		//	}
		//	catch (Exception ex)
		//	{
		//		_logger.LogError(ex, "Critical error in GetApprovedExams");
		//		return StatusCode(500, new
		//		{
		//			Error = "Internal server error",
		//			Details = ex.Message
		//		});
		//	}
		//}
		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ExamDto), 200)]
		public async Task<IActionResult> Post([FromBody] ExamDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _ExamService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    //MacAddress = macAddress,// populate the actual IP address if needed
                    Description = $"User created new Exam for this Applicant Id {dto.ApplicantId} ",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Exam Registration in LicenseManagment Managment"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception)
			{
				throw;
			}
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
		[ProducesResponseType(typeof(ExamDto), 200)]
		public async Task<IActionResult> Put([FromBody] ExamDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _ExamService.Edit(dto);

                

                return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
        [HttpGet("searchApplicant")]
        [ProducesResponseType(typeof(ApiResponse<List<ExamDto>>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetFiltered([FromQuery] ExamResultSearchDto searchDto)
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
                var response = await _ExamService.GetFiltered(searchDto);

                if (response == null || !response.Any())
                {
                    return Ok(new ApiResponse<object>
                    {
                        Success = true,
                        Message = "No records found matching the search criteria",
                        Data = new List<ExamDto>()
                    });
                }

                return Ok(new ApiResponse<List<ExamDto>>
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
				var response = await _ExamService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}