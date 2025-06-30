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
using DAV.API.Controllers.Settings;
using DAV.Domain.ReadModel;

using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Application.Services.AuthServices;


using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Common;
using DAV.Domain.Models.VMS;
using Modules = DAV.Application.Dtos.VMS.Modules;


namespace DAV.API.Controllers.VMS
{
    [Route("api/VehicleOwnership-Certificate")]
    [ApiController]
    public class VehicleOwnershipCertificateController : BaseController
    {
        private readonly IVehicleOwnershipCertificateService _VehicleOwnershipCertificateService;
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
		private readonly IPaymentOrderService _PaymentOrderService;

		public VehicleOwnershipCertificateController(IVehicleOwnershipCertificateService VehicleOwnershipCertificateService, IVehicleRegistrationService vehicleRegistrationService, IOwnerService ownerService,
             IPlateNumberIssuanceService plateNumberIssuanceService, IMapper mapper, ICountryService countryService, IRegionService regionService, IWeredaService weredaService, IVehicleInspectionService InspectionService,
            IVehicleTypeService vehicleTypeService, ICountryMadeService countryMadeService, IServiceTypeService ServiceTypoeService, IUserService user, IGlobalOperationLogService globalOperationLogService, IPaymentOrderService PaymentOrderService)
        {
            SetUserClaims();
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
			_log = globalOperationLogService;
			_user = user;
			_PaymentOrderService = PaymentOrderService;
		}

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleOwnershipCertificateService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleOwnershipCertificateService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleOwnershipCertificateService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("list-by-source/{category}/{sourceId}")]
        [ProducesResponseType(typeof(PaymentOrderDto), 200)]
        public async Task<IActionResult> GetByCategoryAndSourceId(PaymentCategory category, int sourceId)
        {
            var response = await _PaymentOrderService.GetListByCategoryAndSourceId(category, sourceId);

            if (!response.Any())
            {
                return NotFound("No payment orders found.");
            }

            
            DateTime cutoffDate = new DateTime(2015, 2, 11);

          
            foreach (var p in response)
            {
                Console.WriteLine($"Checking CreatedDate: {p.CreatedDate} against CutoffDate: {cutoffDate}");
            }

           
            var filteredResponse = response
                .Where(p => p.CreatedDate.Date <= cutoffDate.Date)  // Adjusted condition
                .ToList();

            if (filteredResponse.Any())
            {
                var maxPaymentOrder = filteredResponse
                    .Where(p => p.PaymentSubCategory == PaymentSubCategory.Ownership_Certificate)
                    .OrderByDescending(p => p.PaymentOrderId)
                    .FirstOrDefault();

                if (maxPaymentOrder == null)
                    return NotFound("No matching payment order found.");

                return Ok(maxPaymentOrder);
            }
            else
            {
                var maxPaymentOrder = response
                    
                    .OrderByDescending(p => p.PaymentOrderId)
                    .FirstOrDefault();

                if (maxPaymentOrder == null)
                    return NotFound("No matching payment order found.");

                return Ok(maxPaymentOrder);
            }
        }




        [HttpGet("paged-list-by-category")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, int? OwnershipNumber, int? VehiclId, string? CreatedBy, DateTime? date)
        {
            var response = await _VehicleOwnershipCertificateService.GetAll(pageable, OwnershipNumber, VehiclId, CreatedBy, date);
            return Ok(response);
        }
        [HttpGet("current-certificate/{vehicleId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> GetByVehicleId(int vehicleId)
        {
            try
            {
                var response = await _VehicleOwnershipCertificateService.GetCurrentCertificate(vehicleId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
[ProducesResponseType(typeof(ResultMessageDto), 201)]
[ProducesResponseType(typeof(VehicleOwnershipCertificateDto), 400)]
[ProducesResponseType(typeof(ResultMessageDto), 500)]
public async Task<IActionResult> Post([FromBody] VehicleOwnershipCertificateDto dto)
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    try
    {
        // Validate VehicleRegistrationId and retrieve inspection data
        if (dto.VehicleRegistrationId <= 0)
        {
            return BadRequest("Invalid VehicleRegistrationId.");
        }

        // Retrieve the current vehicle inspection based on VehicleRegistrationId
        var inspection = await _InspectionService.GetCurrentvehicle(dto.VehicleRegistrationId);
                var owner = await _ownerService.GetCurrentOwner(dto.VehicleRegistrationId);
                var plate = await _plateNumberIssuanceService.GetCurrentPlate(dto.VehicleRegistrationId);


                // Check if the inspection is null
                if (inspection == null)
        {
            return BadRequest("No inspection found for the provided VehicleRegistrationId.");
        }

        // Map inspection data to DTO
        dto.BodyTypeId = inspection.BodyTypeId;
        dto.MajorId = inspection.MajorId;
        dto.CountryMadeId = inspection.CountryMadeId;
        dto.ServiceTypeId = inspection.ServiceTypeId;
        dto.VehicleTypeId = inspection.VehicleTypeId;
        dto.VehiclePlateCategoryId = inspection.VehiclePlateCategoryId;
        dto.VehicleInspectionId = inspection.VehicleInspectionId;
        dto.OwnerId = owner.OwnerId;
        dto.CountryId = owner.CountryId;
        dto.ZoneId = owner.ZoneId;
        dto.RegionId = owner.RegionId;
        dto.KebeleId = owner.KebeleId;
         dto.WeredaId = owner.WeredaId;
         dto.PlateNumberIssuanceId = plate.PlateNumberIssuanceId;

        // Create the VehicleOwnershipCertificate
        var response = await _VehicleOwnershipCertificateService.Create(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
						  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress, // populate the actual IP address if needed
					Description = $"User created new  Ownership certificate for this Vehicle with id  {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle Ownership certificate in Vehicle Managment"
				});
				return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);

			}
			catch (Exception ex)
    {
        // Log exception (consider using a logging framework)
        // e.g., _logger.LogError(ex, "An error occurred while creating the Vehicle Ownership Certificate.");
        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the Vehicle Ownership Certificate.");
    }
}

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleOwnershipCertificateDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleOwnershipCertificateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleOwnershipCertificateService.Edit(dto);
				string preparedUserName = User?.Identity?.Name ?? string.Empty;
				var user = await _user.GetByUserName(preparedUserName);
				preparedUserName = $"{user.UserName}";
				string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
								  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

				var logRes = await _log.Create(new GlobalOperationLogDto
				{
					UserName = preparedUserName,
					IpAddress = ipAddress,
					Description = $"User updated Vehicle ownership certificate for Vehicle id {dto.VehicleRegistrationId}",
					Module = (Application.Dtos.VMS.Modules)Modules.VehicleManagment,
					Status = "Success",
					TimeAccessed = DateTime.Now,
					Type = "Vehicle ownership certificate Update in Vehicle Management"
				});
				return CreatedAtRoute("", new { id = response.Id }, response);

			}
			catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("CheckUnique/{vehicleRegistrationId}")]
        [ProducesResponseType(typeof(bool), 200)]
        public async Task<IActionResult> CheckUnique( int vehicleRegistrationId)
        {
            try
            {
                bool isUnique = await _VehicleOwnershipCertificateService.IsServiceNumberUniqueAsync( vehicleRegistrationId);
                return Ok(isUnique);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to check service number uniqueness");
            }
        }


        [HttpGet("defaultList")]
        [ProducesResponseType(typeof(List<VehicleOwnershipCertificateDto>), 200)]
        public async Task<IActionResult> Getdefualts()
        {
            var response = await _VehicleOwnershipCertificateService.GetDefualList();
            return Ok(response);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<VehicleOwnershipCertificateDto>), 200)]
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

                var response = await _VehicleOwnershipCertificateService.GetFiltered(searchDto);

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



        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _VehicleOwnershipCertificateService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        //    [HttpGet("Certificate-print/{id}")]
        //    public async Task<IActionResult> GetPdfOrder(int id)
        //    {
        //        var VehicleOwnershipCertificate = await _VehicleOwnershipCertificateService.GetOrderById(id);
        //        var allOrderTypes = await _vehicleRegistrationService.GetList();
        //        var orderType = allOrderTypes.FirstOrDefault(t => t.VehicleRegistrationId == VehicleOwnershipCertificate?.VehicleRegistrationId);
        //        if (VehicleOwnershipCertificate is null || orderType is null)
        //        {
        //            return NotFound();
        //        }
        //        //var details = await _paymentOrderDetailService.GetListByPaymentOrderId(paymentOrder.PaymentOrderId);

        //        var orderRead = new VehicleOwnershipCertificate
        //        {
        //           OrderNumber = VehicleOwnershipCertificate.OrderNumber,
        //            IssueDate = VehicleOwnershipCertificate.IssueDate,
        //            OwnershipNumber = VehicleOwnershipCertificate.OwnershipNumber,

        //        };
        //        foreach (var orderDetail in details)
        //        {
        //            var detailType = allOrderTypes.FirstOrDefault(o => o.PaymentOrderTypeId == orderDetail.PaymentOrderTypeId);
        //            var detailRead = new PaymentOrderDetailReadModel
        //            {
        //                PaymentOrderDetailId = orderDetail.PaymentOrderId,
        //                Amount = orderDetail.Amount,
        //                PaymentOrderTypeId = orderDetail.PaymentOrderTypeId,
        //                PaymentOrderTypeDescription = $"{detailType?.LocalLanguageDescription} - {detailType?.Description}"
        //            };
        //            orderRead.PaymentOrderDetails.Add(detailRead);
        //        }
        //        var header = (await _letterHeaderService.GetList()).FirstOrDefault();

        //        var headerRead = new LetterHeadReadModel
        //        {

        //            LocalLanguageTitle = header?.LocalLanguageTitle ?? string.Empty,
        //            Title = header?.Title ?? string.Empty,
        //            EmailAddress = header?.EmailAddress ?? string.Empty,
        //            Fax = header?.Fax ?? string.Empty,
        //            PhoneNumber = header?.PhoneNumber ?? string.Empty,
        //            PhysicalAddress = header?.PhysicalAddress ?? string.Empty,
        //            WebsiteUrl = header?.WebsiteUrl ?? string.Empty,
        //            ZipCode = header?.ZipCode ?? string.Empty,
        //        };
        //        var ownershipCertificates = await _vehicleOwnershipService.GetListByVehicleId(paymentOrder.SourceId);
        //        var currentCertificate = ownershipCertificates.MaxBy(o => o.VehicleOwnershipCertificateId);
        //        var owner = (await _ownerService.GetById(currentCertificate?.OwnerId ?? 0)).Data;
        //        var plateNumber = (await _plateNumberIssuanceService.GetById(currentCertificate?.PlateNumberIssuanceId ?? 0)).Data;
        //        string ownerName = string.Empty;
        //        if (owner != null)
        //        {
        //            ownerName = owner.OwnerType switch
        //            {
        //                Application.Dtos.Settings.OwnerType.Individual => $"{owner.FristName} {owner.MiddleName} {owner.LastName}",
        //                Application.Dtos.Settings.OwnerType.Government => $"{owner.GovernmentBodyOwnerName}",
        //                Application.Dtos.Settings.OwnerType.Company => $"{owner.BrandName}",
        //                Application.Dtos.Settings.OwnerType.Group => $"{owner.GroupName}",
        //                _ => string.Empty
        //            };
        //        }

        //        var payerRead = new PayerReadModel
        //        {
        //            Name = ownerName,
        //            Email = owner?.EmailAddress,
        //            PhoneNumber = owner?.PhoneNumber
        //        };

        //        var vehicleReg = (await _vehicleRegistrationService.GetById(paymentOrder.SourceId))?.Data;

        //        var vehRead = new VehiclePaymentReadModel
        //        {
        //            ChassisNumber = vehicleReg?.ChassisNumber,
        //            EngineNumber = vehicleReg?.EngineNumber,
        //            PlateNumber = plateNumber?.PlateNumber,
        //            OwnershipCertificateNumber = currentCertificate?.OwnershipNumber,
        //            ServiceNumber = vehicleReg?.ServiceNumber,
        //        };
        //        var document = new PaymentOrderDocument(orderRead, headerRead, vehRead, payerRead);

        //        //var pdfBytes = document.GeneratePdf();
        //        var pdfStream = new MemoryStream();
        //        document.GeneratePdf(pdfStream);
        //        pdfStream.Seek(0, SeekOrigin.Begin);
        //        return File(pdfStream, "application/pdf", "document.pdf");

        //        //return File(pdfBytes, "application/pdf", $"Payment_Order_{paymentOrder.PaymentOrderId}.pdf");

        //        //var fileBytes = pdfStream.ToArray();
        //        //return Ok(new { Length = fileBytes.Length, Base64 = Convert.ToBase64String(fileBytes) });
        //    }
        //}
    }
}
