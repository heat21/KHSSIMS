using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Services.Settings;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.Settings;
using AutoMapper;
using DAV.Infrastructure.Migrations;
using Modules = DAV.Domain.Models.VMS.Modules;


namespace DAV.API.Controllers.Settings
{
	[Route("api/Country")]
	[ApiController]
	public class CountryController : BaseController
	{
		private readonly ICountryService _countryService;
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;
		private readonly IMapper _mapper;

		public CountryController(ICountryService countryService, IMapper mapper, IUserService user, IGlobalOperationLogService globalOperationLogService)
		{
			SetUserClaims();
			_countryService = countryService;
			_log = globalOperationLogService;
			_user = user;

		}


		// Controller actions


		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<CountryDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _countryService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<CountryDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _countryService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<CountryDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _countryService.GetById(id);

				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(CountryDto), 200)]
		public async Task<IActionResult> Post([FromBody] CountryDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _countryService.Create(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;

				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
						  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress, // populate the actual IP address if needed
					Description = $"User created Country new registration {dto.CountryLocalLanguageDescription}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Country in Setting"
				});

				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception)
			{
				throw;
			}
		}


		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(CountryDto), 200)]
		public async Task<IActionResult> Put([FromBody] CountryDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _countryService.Edit(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;

				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Country registration {dto.CountryLocalLanguageDescription}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Country Update in Setting"
				});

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
				var response = await _countryService.Delete(id);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;

				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User deleted Country with ID {id}",
					Module = (Application.Dtos.VMS.Modules)Modules.Setting,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Country Deletion in Setting"
				});

				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

	}
	}
