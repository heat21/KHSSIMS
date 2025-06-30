using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging; // Add this using directive
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.VMS.VMSSetting;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;

namespace DAV.API.Controllers.VMS
{
	[Route("api/Vehicle-Registration")]
	[ApiController]
	public class VehicleRegistrationController : BaseController
	{
		private readonly IVehicleRegistrationService _vehicleRegistrationService;
		private readonly ILogger<VehicleRegistrationController> _logger; // Add logger field
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;

		public VehicleRegistrationController(IVehicleRegistrationService vehicleRegistrationService,
			ILogger<VehicleRegistrationController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService)
		{
			SetUserClaims();
			_vehicleRegistrationService = vehicleRegistrationService;
			_logger = logger;// Initialize logger
			_log = globalOperationLogService;
			_user = user;
		}

		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<VehicleRegistrationDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _vehicleRegistrationService.GetAll(pageable);
			return Ok(response);
		}

		[HttpGet("list")]
		[ProducesResponseType(typeof(List<VehicleRegistrationDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _vehicleRegistrationService.GetList();
			return Ok(response);
		}
 
        [HttpGet("ByEntryDate/{registraionid}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleRegistrationDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
		public async Task<IActionResult> GetEntryDatelessthanoneyear(int registraionid)
        {
            var response = await _vehicleRegistrationService.GetByVehicleRegistrationIdEntrydateLessThanOneYearAsync(registraionid);
            return Ok(response);
        }

        [HttpGet("listS")]
		[ProducesResponseType(typeof(List<VehicleRegistrationDto>), 200)]
		public async Task<IActionResult> GetAllS()
		{
			var response = await _vehicleRegistrationService.GetListS();
			return Ok(response);
		}
		//[HttpGet("information/{id}")]
		//[ProducesResponseType(typeof(VehicleInformationDto), 200)]
		//public async Task<IActionResult> GetInfo(int id)
		//{
		//	var response = await _vehicleRegistrationService.GetVehicleInfoAsync(id);
		//	return Ok(response);
		//}
		[HttpGet("information")]
		[ProducesResponseType(typeof(VehicleInformationDto), 200)]
		[ProducesResponseType(404)] // To handle cases when no data is found
		public async Task<IActionResult> GetInfo([FromQuery] VehicleRegistrationSearchDto searchingDto)
		{
			// Ensure that at least one search parameter is provided
			if (searchingDto.VehicleRegistrationId <= 0 &&
				string.IsNullOrEmpty(searchingDto.PlateNumber) &&
				string.IsNullOrEmpty(searchingDto.ChassisNumber) && string.IsNullOrEmpty(searchingDto.FullPlateNumber) && string.IsNullOrEmpty(searchingDto.FullName))
			{
				return BadRequest("At least one search parameter (VehicleRegistrationId, PlateNumber, or ChassisNumber) must be provided.");
			}

			// Call the service to get vehicle information
			var response = await _vehicleRegistrationService.GetVehicleInfoAsync(searchingDto);

			// Return 404 if no data is found
			if (response == null)
			{
				return NotFound($"No vehicle information found for the provided criteria.");
			}

			// Return the vehicle information
			return Ok(response);
		}
		[HttpGet("owner-Information")]
		[ProducesResponseType(typeof(VehicleInformationDto), 200)]
		[ProducesResponseType(404)] // To handle cases when no data is found
		public async Task<IActionResult> GetownerInfo([FromQuery] VehicleRegistrationSearchDto searchingDto)
		{
            // Ensure that at least one search parameter is provided
            if (string.IsNullOrEmpty(searchingDto.FullName) &&  string.IsNullOrEmpty(searchingDto.PhoneNumber))
            {
                return BadRequest("At least one search parameter (FullName or PhoneNumber) must be provided.");
            }


            // Call the service to get vehicle information
            var response = await _vehicleRegistrationService.GetOwnerInfoAsync(searchingDto);

			// Return 404 if no data is found
			if (response == null)
			{
				return NotFound($"No vehicle information found for the provided criteria.");
			}

			// Return the vehicle information
			return Ok(response);
		}

		//[HttpGet("prievousInformation{id}")]
		//[ProducesResponseType(typeof(VehicleInformationDto), 200)]
		//public async Task<IActionResult> GetPriviousInfo(int id)
		//{
		//	var response = await _vehicleRegistrationService.GetPreviousVehicleInfoAsync(id);
		//	return Ok(response);
		//}
		[HttpGet("search")]
		[ProducesResponseType(typeof(List<VehicleRegistrationDto>), 200)]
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
				_logger.LogInformation("Search DTO: {@SearchDto}", searchDto);

				var response = await _vehicleRegistrationService.GetFiltered(searchDto);

				// Check if response is empty
				if (response == null || !response.Any())
				{
					return NoContent();
				}

				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while fetching filtered vehicle registrations.");
				return StatusCode(500, new { message = ex.Message });
			}
		}



		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<VehicleRegistrationDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _vehicleRegistrationService.GetById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		
		[HttpGet("list-by-id/{id}")]
		[ProducesResponseType(typeof(List<VehicleRegistrationDto>), 200)]
		public async Task<IActionResult> GetListById(int id)
		{
			try
			{
				var response = await _vehicleRegistrationService.GetListById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(VehicleRegistrationDto), 200)]
		public async Task<IActionResult> Post([FromBody] VehicleRegistrationDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			try
			{
				var response = await _vehicleRegistrationService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();
                //string macAddress = GetMacAddress();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress, // Now correct IP
                    //MacAddress = macAddress, // Now correct MAC
                    Description = $"User created new Vehicle Registration with Chassis Number {dto.ChassisNumber} and Engine Number {dto.EngineNumber}",
                    Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Vehicle Registration in Vehicle Managment"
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
		[ProducesResponseType(typeof(VehicleRegistrationDto), 200)]
		public async Task<IActionResult> Put([FromBody] VehicleRegistrationDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			try
			{
				if (_vehicleRegistrationService == null)
				{
					throw new InvalidOperationException("VehicleRegistrationService is not initialized.");
				}

				var response = await _vehicleRegistrationService.Edit(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;

				if (_user == null)
				{
					throw new InvalidOperationException("User service is not initialized.");
				}

				var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();
                //string macAddress = GetMacAddress();

                if (_log == null)
				{
					throw new InvalidOperationException("Log service is not initialized.");
				}

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle Registration with Id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Registration Update in Vehicle Management"
				});

				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				// Log the error
				_logger.LogError(ex, "An error occurred while updating vehicle registration.");
				return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
			}
		}





		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				var response = await _vehicleRegistrationService.Delete(id);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User deleted Vehicle Registration with Id {id}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Registration Deletion in Vehicle Management"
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

			//[HttpPost("Notify")]
			//[ProducesResponseType(StatusCodes.Status200OK)]
			//[ProducesResponseType(StatusCodes.Status500InternalServerError)]
			//public async Task<IActionResult> Notify()
			//{
			//    try
			//    {
			//        // Implement your notification logic here
			//        // This could involve sending emails, triggering events, etc.

//        // For example, you might notify Vehicle-Registration system about completed inspections
//        // Replace this with actual notification logic based on your application's needs
//        _logger.LogInformation("Received notification to Vehicle-Registration system at {Time}", DateTime.UtcNow);

//        return Ok();
//    }
//    catch (Exception ex)
//    {
//        // Handle exceptions and return appropriate HTTP status code
//        _logger.LogError(ex, "An error occurred while processing the notification at {Time}", DateTime.UtcNow);
//        return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//    }



