using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.Settings;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.Settings;
using AutoMapper;

using Modules = DAV.Domain.Models.VMS.Modules;

namespace DAV.API.Controllers.Settings
{
	[Tags(" Assessment Type")]
	[Route("api/assessment-type")]
	[ApiController]
	public class AssessmentTypeController : BaseController
	{
		private readonly IAssessmentTypeService _AssessmentTypeService;
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;
		private readonly IMapper _mapper;

		public AssessmentTypeController(
			IAssessmentTypeService assessmentTypeService,
			IMapper mapper,
			IUserService user,
			IGlobalOperationLogService globalOperationLogService)
		{
			SetUserClaims();
			_AssessmentTypeService = assessmentTypeService;
			_log = globalOperationLogService;
			_user = user;
			_mapper = mapper; // You weren't assigning the mapper parameter
		}

		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<AssessmentTypeDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _AssessmentTypeService.GetAll(pageable);
			return Ok(response);
		}

		[HttpGet("list")]
		[ProducesResponseType(typeof(List<AssessmentTypeDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _AssessmentTypeService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<AssessmentTypeDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _AssessmentTypeService.GetById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(AssessmentTypeDto), 200)]
		public async Task<IActionResult> Post([FromBody] AssessmentTypeDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			try
			{
				var response = await _AssessmentTypeService.Create(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				// Map DTO to domain model
				var logDto = new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User created Assessment Type with ID {response.Id}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Assessment Type Creation in Setting"
				};

				await _log.Create(logDto);

				return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(AssessmentTypeDto), 200)]
		public async Task<IActionResult> Put([FromBody] AssessmentTypeDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			try
			{
				var response = await _AssessmentTypeService.Edit(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logDto = new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Assessment Type with ID {dto.AssessmentTypeId}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Assessment Type Update in Setting"
				};

				await _log.Create(logDto);

				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				var response = await _AssessmentTypeService.Delete(id);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logDto = new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User deleted Assessment Type with ID {id}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Assessment Type Deletion in Setting"
				};

				await _log.Create(logDto);

				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}
	}
}