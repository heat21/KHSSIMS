using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DAV.Application.Services.Settings;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.API.Controllers.VMS
{
    [Route("api/VehiclePrice-Estimation")]
    [ApiController]
    public class VehiclePriceEstimationController : BaseController
    {
        private readonly IVehiclePriceEstimationService _VehiclePriceEstimationService;

        private readonly IVehicleRegistrationService _vehicleRegistrationService;
        private readonly IOwnerService _ownerService;
        private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
        private readonly IMapper _mapper;
        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IWeredaService _weredaService;
        private readonly IVehicleInspectionService _InspectionService;
        private readonly IVehicleTypeService _vehicleTypeService;
        private readonly ICountryMadeService _countryMadeService;
        private readonly IServiceTypeService _ServiceTypoeService;
		private readonly IGlobalOperationLogService _log;
		private readonly IUserService _user;
		public VehiclePriceEstimationController(IVehiclePriceEstimationService VehiclePriceEstimationService, IVehicleRegistrationService vehicleRegistrationService, IOwnerService ownerService,
             IPlateNumberIssuanceService plateNumberIssuanceService, IMapper mapper, ICountryService countryService, IRegionService regionService, IWeredaService weredaService, IVehicleInspectionService InspectionService,
            IVehicleTypeService vehicleTypeService, ICountryMadeService countryMadeService, IServiceTypeService ServiceTypoeService, IUserService user, IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _VehiclePriceEstimationService = VehiclePriceEstimationService;
            _vehicleRegistrationService = vehicleRegistrationService;
            _ownerService = ownerService;
            _plateNumberIssuanceService = plateNumberIssuanceService;
            _mapper = mapper;
            _countryService = countryService;
            _regionService = regionService;
            _weredaService = weredaService;
            _InspectionService = InspectionService;
            _vehicleTypeService = vehicleTypeService;
            _countryMadeService = countryMadeService;
            _ServiceTypoeService = ServiceTypoeService;
			_log = globalOperationLogService;
			_user = user;
		}



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePriceEstimationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehiclePriceEstimationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehiclePriceEstimationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehiclePriceEstimationService.GetList();
            return Ok(response);
        }


        [HttpGet("current-Estimation/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePriceEstimationDto>), 200)]
        public async Task<IActionResult> GetCurrentEstimationById(int vehicleId)
        {
            try
            {
                var response = await _VehiclePriceEstimationService.GetListByVehicleId(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("defaultList")]
        [ProducesResponseType(typeof(List<VehiclePriceEstimationDto>), 200)]
        public async Task<IActionResult> Getdefualts()
        {
            var response = await _VehiclePriceEstimationService.GetDefualList();
            return Ok(response);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<VehiclePriceEstimationDto>), 200)]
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

                var response = await _VehiclePriceEstimationService.GetFiltered(searchDto);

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
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePriceEstimationDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehiclePriceEstimationService.GetById(id);

                if (response == null)
                {
                    return NotFound(new { Message = "Vehicle price estimation not found." });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Log the exception here (use your logging framework)
                // _logger.LogError(ex, "An error occurred while fetching vehicle price estimation with ID {Id}.", id);

                return StatusCode(500, new { Message = "An error occurred while processing your request." });
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePriceEstimationDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehiclePriceEstimationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Fetch inspection data
            var inspection = await _InspectionService.GetCurrentvehicle(dto.VehicleRegistrationId ?? 0);
            var owner = await _ownerService.GetCurrentOwner(dto.VehicleRegistrationId ?? 0);
            var plate = await _plateNumberIssuanceService.GetCurrentPlate(dto.VehicleRegistrationId ?? 0);

            // Check if the inspection is null
            if (inspection == null)
            {
                return BadRequest("No inspection found for the provided VehicleRegistrationId.");
            }

            // Map inspection data to DTO
            dto.BodyTypeId = inspection.BodyTypeId;
            dto.CountryMadeId = inspection.CountryMadeId;
            dto.ServiceTypeId = inspection.ServiceTypeId;
            dto.VehicleTypeId = inspection.VehicleTypeId;
            dto.VehicleInspectionId = inspection.VehicleInspectionId;

            // Only map owner-related properties if owner is not null
            if (owner != null)
            {
                dto.OwnerId = owner.OwnerId;
                dto.CountryId = owner.CountryId;
                dto.ZoneId = owner.ZoneId;
                dto.RegionId = owner.RegionId;
                dto.KebeleId = owner.KebeleId;
                dto.WeredaId = owner.WeredaId;
            }

            // Only map plate-related properties if plate is not null
            if (plate != null)
            {
                dto.PlateNumberIssuanceId = plate.PlateNumberIssuanceId;
            }

            try
            {
                // Save the DTO via the service
                var response = await _VehiclePriceEstimationService.Create(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User create new  Vehicle price estimation for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle price estimation Update in Vehicle Management"
				});
				return CreatedAtRoute("", new { id = response.Id }, response);

			}
			catch (Exception ex)
            {
                // Handle the exception properly, log it if necessary
                return StatusCode(500, "An error occurred while processing the request: " + ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePriceEstimationDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehiclePriceEstimationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehiclePriceEstimationService.Edit(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle price estimation for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle price estimation Update in Vehicle Management"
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
                var response = await _VehiclePriceEstimationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}
