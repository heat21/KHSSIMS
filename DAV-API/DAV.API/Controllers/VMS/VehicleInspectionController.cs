using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.VMS
{
    [Route("api/Vehicle-Inspection")]
    [ApiController]
    public class VehicleInspectionController : BaseController
    {
        private readonly IVehicleInspectionService _VehicleInspectionService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;


        public VehicleInspectionController(IVehicleInspectionService VehicleInspectionService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _VehicleInspectionService = VehicleInspectionService;
            _log = globalOperationLogService;
            _user = user;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleInspectionService.GetAll(pageable);
            return Ok(response);
        }


        [HttpGet("paged-list")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> Gets([FromQuery] Pageable pageable)
        {
            var response = await _VehicleInspectionService.GetAll(pageable);
            return Ok(response);
        }


        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleInspectionService.GetList();
            return Ok(response);
        }
        [HttpGet("defaultList")]
        [ProducesResponseType(typeof(List<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> Getdefualts()
        {
            var response = await _VehicleInspectionService.GetDefualList();
            return Ok(response);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<VehicleInspectionDto>), 200)]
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

                var response = await _VehicleInspectionService.GetFiltered(searchDto);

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




        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleInspectionService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleInspectionDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehicleInspectionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleInspectionService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                          ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress, // populate the actual IP address if needed
                    Description = $"User created new  Inspection for this Vehicle with id  {dto.VehicleRegistrationId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Vehicle Inspection in Vehicle Managment"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpGet("current-Vehicle/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionDto>), 200)]
        public async Task<IActionResult> GetCurrentVehicleById(int vehicleId)
        {
            try
            {
                var response = await _VehicleInspectionService.GetCurrentvehicle(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(VehicleInspectionDto), 200)]
		public async Task<IActionResult> Put([FromBody] VehicleInspectionDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _VehicleInspectionService.Edit(dto);

				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle Inspection for Vehicle {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Inspection Update in Vehicle Management"
				});

				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpGet("CheckUnique/{vehicleRegistrationId}")]
        [ProducesResponseType(typeof(bool), 200)]
        public async Task<IActionResult> CheckUnique( int vehicleRegistrationId)
        {
            try
            {
                bool isUnique = await _VehicleInspectionService.IsServiceNumberUniqueAsync( vehicleRegistrationId);
                return Ok(isUnique);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to check service number uniqueness");
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _VehicleInspectionService.Delete(id);

                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User deleted Vehicle Inspection with ID {id}",
                    Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Vehicle Inspection Deletion in Vehicle Management"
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
