using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Models.VMS;
using DAV.Application.Services.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.Auth;
using Serilog;
using Modules = DAV.Application.Dtos.VMS.Modules;
using DAV.Application.Services.AuthServices;

namespace DAV.API.Controllers.VMS
{
    [Route("api/AnnualSpecial_Inspection")]
    [ApiController]
    public class AnnualInspectionforSpecialCaseCotroller : BaseController
    {
        private readonly IAnnualInspectionforSpecialCaseService _AnnualInspectionService;
		private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
		private readonly IVehicleInspectionService _vehicleInspectionService;
		private readonly IPaymentOrderService _PaymentOrderService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public AnnualInspectionforSpecialCaseCotroller(IAnnualInspectionforSpecialCaseService AnnualInspectionService,  IVehicleInspectionService VehicleInspectionService, IPlateNumberIssuanceService PlateNumberIssuanceService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _AnnualInspectionService = AnnualInspectionService;
			_plateNumberIssuanceService = PlateNumberIssuanceService;
            _vehicleInspectionService = VehicleInspectionService;
            _user = user;
            _log = globalOperationLogService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AnnualInspectionforSpecialCaseDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _AnnualInspectionService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AnnualInspectionforSpecialCaseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _AnnualInspectionService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<AnnualInspectionforSpecialCaseDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _AnnualInspectionService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AnnualInspectionforSpecialCaseDto), 200)]
        public async Task<IActionResult> Post([FromBody] AnnualInspectionforSpecialCaseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Create the annual inspection record
                var response = await _AnnualInspectionService.Create(dto);

                // Fetch current plate information, if available
            

                // Fetch current vehicle inspection information, if available
                var inspect = await _vehicleInspectionService.GetCurrentvehicle(dto.AnnualInspectionSpecialCaseVehicleId);
                if (inspect != null)
                {
                    dto.VehicleTypeId = inspect.VehicleTypeId;
                    dto.ServiceTypeId = inspect.ServiceTypeId;
                    dto.VehiclePlateCategoryId = inspect.VehiclePlateCategoryId;
                }

                // Return response with status code 201
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                          ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress, // populate the actual IP address if needed
                    Description = $"User created new  Annual Inspection for special cases Vehicle with id  {dto.AnnualInspectionSpecialCaseVehicleId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.Specialcase,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Vehicle Annual Inspection for special case vehicles in Vehicle Managment"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);

            }
            catch (Exception ex)
            {
                // Log or handle exception
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }



        [HttpGet("defaultList")]
        [ProducesResponseType(typeof(List<AnnualInspectionforSpecialCaseDto>), 200)]
        public async Task<IActionResult> Getdefualts()
        {
            var response = await _AnnualInspectionService.GetDefualList();
            return Ok(response);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<AnnualInspectionforSpecialCaseDto>), 200)]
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

                var response = await _AnnualInspectionService.GetFiltered(searchDto);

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




        [HttpGet("current-AnnualInspection/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<AnnualInspectionforSpecialCaseDto>), 200)]
        public async Task<IActionResult> GetCurrentVehicleById(int vehicleId)
        {
            try
            {
                var response = await _AnnualInspectionService.GetCurrentInspection(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AnnualInspectionforSpecialCaseDto), 200)]
        public async Task<IActionResult> Put([FromBody] AnnualInspectionforSpecialCaseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _AnnualInspectionService.Edit(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User updated Annual Inspection for special case Vehicle id {dto.AnnualInspectionSpecialCaseVehicleId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.Specialcase,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Vehicle Annual Inspection for special case vehicle   Update in Vehicle Management"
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
                var response = await _AnnualInspectionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}