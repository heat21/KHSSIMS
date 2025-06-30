using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Models.Auth;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.API.Controllers.VMS
{
	[Route("api/PlateNumber-Issuance")]
	[ApiController]
	public class PlateNumberIssuanceController : BaseController
	{
		private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;

		public PlateNumberIssuanceController(IPlateNumberIssuanceService plateNumberIssuanceService, IUserService user, IGlobalOperationLogService globalOperationLogService)
		{
			SetUserClaims();
			_plateNumberIssuanceService = plateNumberIssuanceService;
			_log = globalOperationLogService;
			_user = user;
		}

		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<PlateNumberIssuanceDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _plateNumberIssuanceService.GetAll(pageable);
			return Ok(response);
		}

		[HttpGet("list")]
		[ProducesResponseType(typeof(List<PlateNumberIssuanceDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _plateNumberIssuanceService.GetList();
			return Ok(response);
		}
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<PlateNumberIssuanceDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetFiltered([FromQuery] VehicleRegistrationSearchDto searchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Log searchDto for debugging

                var response = await _plateNumberIssuanceService.GetFiltered(searchDto);

                // Check if response is empty
                if (response == null || !response.Any())
                {
                    return NoContent();
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet("listS")]
        [ProducesResponseType(typeof(List<PlateNumberIssuanceDto>), 200)]
        public async Task<IActionResult> GetAllS()
        {
            var response = await _plateNumberIssuanceService.GetListS();
            return Ok(response);
        }
        [HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<PlateNumberIssuanceDto>), 200)]
		[ProducesResponseType(404)]
		public async Task<IActionResult> GetById(int id)
		{
			var response = await _plateNumberIssuanceService.GetById(id);
			if (response == null)
			{
				return NotFound();
			}
			return Ok(response);
		}

		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ValidationProblemDetails), 400)]
		public async Task<IActionResult> Post([FromBody] PlateNumberIssuanceDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var response = await _plateNumberIssuanceService.Create(dto);
			string preparedUserName = User?.Identity?.Name ?? string.Empty;
			var user = await _user.GetByUserName(preparedUserName);
			preparedUserName = $"{user.UserName}";
			string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
					  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

			var logRes = await _log.Create(new GlobalOperationLogDto
			{
				UserName = preparedUserName,
				IpAddress = ipAddress, // populate the actual IP address if needed
				Description = $"User Assigne new Plate Number for this Vehicle  {dto.VehicleRegistrationId}",
				Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
				Status = "Success",
				TimeAccessed = DateTime.Now,
				Type = "Plate Number Issuance in Vehicle Managment"
			});

			return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
		}
		[HttpGet("current-Plate/{vehicleId}")]
		[ProducesResponseType(typeof(ApiItemResponse<PlateNumberIssuanceDto>), 200)]
		[ProducesResponseType(404)]
		[ProducesResponseType(500)]
		public async Task<IActionResult> GetCurrentVehiclePlateById(int vehicleId)
		{
			try
			{
				var response = await _plateNumberIssuanceService.GetCurrentPlate(vehicleId);
				if (response == null)
				{
					return NotFound($"No plate issuance found for vehicle ID {vehicleId}");
				}
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
			}
		}
        [HttpGet("Old-Plate/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<PlateNumberIssuanceDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetOldVehiclePlateById(int vehicleId)
        {
            try
            {
                var response = await _plateNumberIssuanceService.GetOldPlate(vehicleId);
                if (response == null)
                {
                    return NotFound($"No plate issuance found for vehicle ID {vehicleId}");
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 200)]
		[ProducesResponseType(typeof(ValidationProblemDetails), 400)]
		public async Task<IActionResult> Put([FromBody] PlateNumberIssuanceDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var response = await _plateNumberIssuanceService.Edit(dto);

			string preparedUserName = User?.Identity?.Name ?? string.Empty;
			var user = await _user.GetByUserName(preparedUserName);
			preparedUserName = $"{user.UserName}";
			string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
							  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

			var logRes = await _log.Create(new GlobalOperationLogDto
			{
				UserName = preparedUserName,
				IpAddress = ipAddress,
				Description = $"User updated Plate Number Issuance for Vehicle {dto.VehicleRegistrationId}",
				Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
				Status = "Success",
				TimeAccessed = DateTime.Now,
				Type = "Plate Number Issuance Update in Vehicle Management"
			});

			return Ok(response);
		}


		[HttpGet("CheckUnique/{vehicleRegistrationId}")]
		[ProducesResponseType(typeof(bool), 200)]
		public async Task<IActionResult> CheckUnique(int vehicleRegistrationId)
		{
			try
			{
				bool isUnique = await _plateNumberIssuanceService.IsServiceNumberUniqueAsync( vehicleRegistrationId);
				return Ok(isUnique);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
				return StatusCode(StatusCodes.Status500InternalServerError, "Failed to check service number uniqueness");
			}
		}

		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 200)]
		[ProducesResponseType(404)]
		public async Task<IActionResult> Delete(int id)
		{
			var response = await _plateNumberIssuanceService.Delete(id);

			if (response == null)
			{
				return NotFound();
			}

			string preparedUserName = User?.Identity?.Name ?? string.Empty;
			var user = await _user.GetByUserName(preparedUserName);
			preparedUserName = $"{user.UserName}";
			string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
							  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

			var logRes = await _log.Create(new GlobalOperationLogDto
			{
				UserName = preparedUserName,
				IpAddress = ipAddress,
				Description = $"User deleted Plate Number Issuance with Id {id}",
				Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
				Status = "Success",
				TimeAccessed = DateTime.Now,
				Type = "Plate Number Issuance Deletion in Vehicle Management"
			});

			return Ok(response);
		}
	}
	}
