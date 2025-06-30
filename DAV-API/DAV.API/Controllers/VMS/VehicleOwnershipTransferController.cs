using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.API.Controllers.VMS
{
    [Route("api/VehicleOwnership-Transfer")]
    [ApiController]
    public class VehicleOwnershipTransferController : BaseController
    {
        private readonly IVehicleOwnershipTransferService _VehicleOwnershipTransferService;
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;
		public VehicleOwnershipTransferController(IVehicleOwnershipTransferService VehicleOwnershipTransferService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _VehicleOwnershipTransferService = VehicleOwnershipTransferService;
			_log = globalOperationLogService;
			_user = user;
		}



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipTransferDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleOwnershipTransferService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleOwnershipTransferDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleOwnershipTransferService.GetList();
            return Ok(response);
        }
        [HttpGet("defaultList")]
        [ProducesResponseType(typeof(List<VehicleOwnershipTransferDto>), 200)]
        public async Task<IActionResult> Getdefualts()
        {
            var response = await _VehicleOwnershipTransferService.GetDefualList();
            return Ok(response);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<VehicleOwnershipTransferDto>), 200)]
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

                var response = await _VehicleOwnershipTransferService.GetFiltered(searchDto);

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
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipTransferDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleOwnershipTransferService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleOwnershipTransferDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehicleOwnershipTransferDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleOwnershipTransferService.Create(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User create new Vehicle owner transfer for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle owner transfer create in Vehicle Management"
				});
				return CreatedAtRoute("", new { id = response.Id }, response);

			}
			catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleOwnershipTransferDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleOwnershipTransferDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleOwnershipTransferService.Edit(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle Owner Transfer for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Owner Transfer  Update in Vehicle Management"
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
                var response = await _VehicleOwnershipTransferService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}
