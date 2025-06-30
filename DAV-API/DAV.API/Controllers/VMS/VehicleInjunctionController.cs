using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.AuthServices;
using AutoMapper;
using DAV.Application.Services.Settings;
using DAV.Application.Services.VMSServices.VMSSettingServices;

using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Domain.Common;

namespace DAV.API.Controllers.VMS
{
    [Route("api/Vehicle-Injunction")]
    [ApiController]
    public class VehicleInjunctionController : BaseController
    {
        private readonly IVehicleInjunctionService _VehicleInjunctionService;
        private readonly IUserService _user;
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
        private readonly IVehicleOwnershipCertificateService _VehicleOwnershipCertificateService;
        private readonly ILogger<VehicleInjunctionController> _logger; // Add the logger
		private readonly IGlobalOperationLogService _log;
        private readonly IPaymentOrderService _PaymentOrderService;
        public VehicleInjunctionController(
            IVehicleInjunctionService VehicleInjunctionService,
            IVehicleOwnershipCertificateService VehicleOwnershipCertificateService,
            IVehicleRegistrationService vehicleRegistrationService,
            IOwnerService ownerService,
            IPlateNumberIssuanceService plateNumberIssuanceService,
            IMapper mapper,
            ICountryService countryService,
            IRegionService regionService,
            IWeredaService weredaService,
            IVehicleInspectionService InspectionService,
            IVehicleTypeService vehicleTypeService,
            ICountryMadeService countryMadeService,
            IServiceTypeService ServiceTypoeService,
            


            IUserService user, 
            IGlobalOperationLogService globalOperationLogService
            , IPaymentOrderService PaymentOrderService,


            ILogger<VehicleInjunctionController> logger)
            // Inject the logger
        {
            SetUserClaims();
            _VehicleInjunctionService = VehicleInjunctionService;
            _VehicleOwnershipCertificateService = VehicleOwnershipCertificateService;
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
            _logger = logger; // Assign the injected logger
			_log = globalOperationLogService;
			_user = user;
            _PaymentOrderService = PaymentOrderService;
        }


        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleInjunctionService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleInjunctionService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleInjunctionService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list-by-source/{category}/{sourceId}")]
        [ProducesResponseType(typeof(PaymentOrderDto), 200)]
        public async Task<IActionResult> GetByCategoryAndSourceId(PaymentCategory category, int sourceId)
        {
            var response = await _PaymentOrderService.GetListByCategoryAndSourceId(category, sourceId);

            // Filter to include only Ownership_Certificate subcategory and where IsPaid is true
            var maxPaymentOrder = response
                .Where(p => p.PaymentSubCategory == PaymentSubCategory.Injunction)
                .OrderByDescending(p => p.PaymentOrderId)
                .FirstOrDefault();

            if (maxPaymentOrder == null)
                return NotFound("No matching payment order found.");

            return Ok(maxPaymentOrder);
        }


        [HttpGet("search")]
        [ProducesResponseType(typeof(List<VehicleInjunctionDto>), 200)]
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

                var response = await _VehicleInjunctionService.GetFiltered(searchDto);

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

        [HttpGet("Defaultlist")]
        [ProducesResponseType(typeof(List<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> GetAllS()
        {
            var response = await _VehicleInjunctionService.GetListS();
            return Ok(response);
        }


        [HttpGet("current-Injunction/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> GetCurrentInjunctioById(int vehicleId)
        {
            try
            {
                var response = await _VehicleInjunctionService.GetAllCurrentInjucted(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("current-OneInjunction/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionDto>), 200)]
        public async Task<IActionResult> GetCurrentOneInjunctioById(int vehicleId)
        {
            try
            {
                var response = await _VehicleInjunctionService.GetOneCurrentInjucted(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResultMessageDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResultMessageDto), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleInjunctionDto), 200)]
        
            public async Task<IActionResult> Post([FromBody] VehicleInjunctionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ResultMessageDto
                {
                    Id = 0,
                    IsSuccess = false,
                    Message = "Invalid model state."
                });
            }

            if (dto.VehicleRegistrationId <= 0)
            {
                return BadRequest(new ResultMessageDto
                {
                    Id = 0,
                    IsSuccess = false,
                    Message = "Invalid VehicleRegistrationId."
                });
            }

            try
            {
                // Retrieve the necessary entities based on VehicleRegistrationId
                var inspection = await _InspectionService.GetCurrentvehicle(dto.VehicleRegistrationId);
                var owner = await _ownerService.GetCurrentOwner(dto.VehicleRegistrationId);
                var plate = await _plateNumberIssuanceService.GetCurrentPlate(dto.VehicleRegistrationId);
                var certificate = await _VehicleOwnershipCertificateService.GetCurrentCertificate(dto.VehicleRegistrationId);

                // Log the retrieved entities for debugging
                _logger.LogInformation($"Inspection: {inspection}");
                _logger.LogInformation($"Owner: {owner}");
                _logger.LogInformation($"Plate: {plate}");
                _logger.LogInformation($"Plate: {certificate}");

                if (certificate != null && certificate.VehicleOwnershipCertificateId > 0)
                {
                   
                    dto.VehicleOwnershipCertificateId = certificate.VehicleOwnershipCertificateId;
                }
                if (certificate != null && certificate.VehicleOwnershipCertificateId > 0)
                {
                    dto.VehicleOwnershipCertificateId = certificate.VehicleOwnershipCertificateId;
                }
                else
                {
                    _logger.LogWarning("Vehicle Ownership Certificate not found for VehicleRegistrationId: {VehicleRegistrationId}", dto.VehicleRegistrationId);
                }


                // Set DTO properties if services returned data
                if (inspection != null)
                {
                    dto.MajorId = inspection.MajorId > 0 ? inspection.MajorId : dto.MajorId;
                    dto.VehiclePlateCategoryId = inspection.VehiclePlateCategoryId;
                    dto.VehicleTypeId = inspection.VehicleTypeId;
                   
                }

                if (owner != null && owner.OwnerId > 0)
                {
                    dto.OwnerId = owner.OwnerId;
                }

                if (plate != null && plate.PlateNumberIssuanceId > 0)
                {
                    dto.PlateNumberIssuanceId = plate.PlateNumberIssuanceId;
                }

                // Create the vehicle injunction
                var response = await _VehicleInjunctionService.Create(dto);

                // Check the response from the service
                if (response == null)
                {
                    _logger.LogError("Vehicle Injunction creation failed. Service returned null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new ResultMessageDto
                    {
                        Id = 0,
                        IsSuccess = false,
                        Message = "Failed to create Vehicle Injunction."
                    });
                }

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Vehicle Injunction creation failed: {Message}", response.Message);
                    return BadRequest(response);
                }

                if (response.Id <= 0)
                {
                    _logger.LogError("Vehicle Injunction creation failed. Invalid Id returned.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new ResultMessageDto
                    {
                        Id = 0,
                        IsSuccess = false,
                        Message = "Failed to create Vehicle Injunction."
                    });
                }

                // Return success response with CreatedAtRoute
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User create new Vehicle Injunction for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Injunction create in Vehicle Management"
				});
				return CreatedAtRoute("", new { id = response.Id }, response);


			}
			catch (Exception ex)
            {
                // Log the exception with detailed information
                _logger.LogError(ex, $"An error occurred while creating Vehicle Injunction for VehicleRegistrationId: {dto.VehicleRegistrationId}.");

                // Return a meaningful error response
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResultMessageDto
                    {
                        Id = 0,
                        IsSuccess = false,
                        Message = "An error occurred while processing the request."
                    });
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleInjunctionDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleInjunctionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleInjunctionService.Edit(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle Injunction for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Injunction  Update in Vehicle Management"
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
                var response = await _VehicleInjunctionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
