//using Microsoft.AspNetCore.Mvc;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Domain.Common.Pagination;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Services.Settings;
//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;
//using DAV.Domain.ReadModel;
//using AutoMapper;
//using Humanizer;
//using DAV.Application.Services.VMSServices;
//using DAV.Domain.Common;
//using DAV.Application.Services.AuthServices;

//namespace DAV.API.Controllers.PaymentMgmt;

//[Route("api/payment-order")]
//[ApiController]
//public class PaymentOrderController : BaseController
//{
//    private readonly IPaymentOrderService _PaymentOrderService;
//    private readonly IPaymentOrderTypeService _paymentOrderTypeService;
//    private readonly IPaymentOrderDetailService _paymentOrderDetailService;
//    private readonly ILetterHeaderService _letterHeaderService;
   
//    private readonly IUserService _userService;
//    private readonly IZoneService _zoneService;
//    private readonly IWeredaService _weredaService;
   
//    private readonly IMapper _mapper;

//    public PaymentOrderController(IPaymentOrderService PaymentOrderService, IPaymentOrderTypeService paymentOrderTypeService, IPaymentOrderDetailService paymentOrderDetailService, ILetterHeaderService letterHeaderService, IMapper mapper
//        , IVehicleRegistrationService vehicleRegistrationService, IVehicleOwnershipCertificateService ownershipCertificateService, IPlateNumberIssuanceService plateNumberIssuanceService, IOwnerService ownerService
//        , IApplicantService applicantService, ILicenseTypeService licenseTypeService, IUserService userService, ILicenseService licenseService
//        , IZoneService zoneService, IWeredaService weredaService, IApplicantAdditionalLicenseService applicantAdditionalLicenseService
//        , IInspectionInstitutionRegistrationService garageService, ITrainingCenterRegistrationService trainingCenterService)
//    {
//        SetUserClaims();
//        _PaymentOrderService = PaymentOrderService;
//        _paymentOrderTypeService = paymentOrderTypeService;
//        _paymentOrderDetailService = paymentOrderDetailService;
//        _letterHeaderService = letterHeaderService;
//        _mapper = mapper;
//        _vehicleRegistrationService = vehicleRegistrationService;
//        _vehicleOwnershipService = ownershipCertificateService;
//        _plateNumberIssuanceService = plateNumberIssuanceService;
//        _ownerService = ownerService;
//        _applicantService = applicantService;
//        _licenseTypeService = licenseTypeService;
//        _userService = userService;
//        _licenseService = licenseService;
//        _zoneService = zoneService;
//        _weredaService = weredaService;
//        _applicantAdditionalLicenseService = applicantAdditionalLicenseService;
//        _inspectionInstitutionService = garageService;
//        _trainingCenterService = trainingCenterService;
//    }
//    [HttpGet]
//    [ProducesResponseType(typeof(List<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> GetAll()
//    {
//        var response = await _PaymentOrderService.GetList();
//        return Ok(response);
//    }
//    [HttpGet("paged-list")]
//    [ProducesResponseType(typeof(ApiItemResponse<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> Get([FromQuery] Pageable pageable)
//    {
//        var response = await _PaymentOrderService.GetAll(pageable);
//        return Ok(response);
//    }
//    [HttpGet("list-by-source/{category}/{sourceId}")]
//    [ProducesResponseType(typeof(List<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> GetByCategoryAndSourceId(PaymentCategory category, int sourceId)
//    {
//        var response = await _PaymentOrderService.GetListByCategoryAndSourceId(category, sourceId);
//        return Ok(response);
//    }
//    [HttpGet("list-by-category/{category}")]
//    [ProducesResponseType(typeof(List<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> GetByCategory(PaymentCategory category)
//    {
//        var response = await _PaymentOrderService.GetListByCategory(category);
//        return Ok(response);
//    }
//    [HttpGet("paged-list-by-category/{category}")]
//    [ProducesResponseType(typeof(ApiItemResponse<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, PaymentCategory category, int? paymentOrderId, string? paymentReference, DateTime? date)
//    {
//        var response = await _PaymentOrderService.GetAll(pageable, category, paymentOrderId, paymentReference, date);
//        return Ok(response);
//    }
//    [HttpGet("{id}")]
//    [ProducesResponseType(typeof(ApiItemResponse<PaymentOrderDto>), 200)]
//    public async Task<IActionResult> GetById(int id)
//    {
//        try
//        {
//            var response = await _PaymentOrderService.GetById(id);

//            return Ok(response);
//        }
//        catch (Exception ex)
//        {

//            throw new Exception(ex.Message);
//        }
//    }

//    [HttpGet("details/{id}")]
//    [ProducesResponseType(typeof(List<PaymentOrderDetailDto>), 200)]
//    public async Task<IActionResult> GetDetailsById(int id)
//    {
//        try
//        {
//            var response = await _paymentOrderDetailService.GetListByPaymentOrderId(id);

//            return Ok(response);
//        }
//        catch (Exception ex)
//        {

//            throw new Exception(ex.Message);
//        }
//    }


//    [HttpPost]
//    [ProducesResponseType(typeof(ResultMessageDto), 201)]
//    [ProducesResponseType(typeof(PaymentOrderDto), 200)]
//    public async Task<IActionResult> Post([FromBody] PaymentOrderDto dto)
//    {
//        if (!ModelState.IsValid)
//        {
//            return BadRequest(ModelState);
//        }
//        try
//        {
//            var response = await _PaymentOrderService.Create(dto);
//            return CreatedAtRoute("", new { id = response.Id }, response);
//        }
//        catch (Exception ex)
//        {
//            throw new Exception(ex.Message);
//        }
//    }

//    [HttpPut]
//    [ProducesResponseType(typeof(ResultMessageDto), 201)]
//    [ProducesResponseType(typeof(PaymentOrderDto), 200)]
//    public async Task<IActionResult> Put([FromBody] PaymentOrderDto dto)
//    {
//        if (!ModelState.IsValid)
//        {
//            return BadRequest(ModelState);
//        }
//        try
//        {
//            dto.ModifiedDate = DateTime.Now;
//            var response = await _PaymentOrderService.Edit(dto);
//            return CreatedAtRoute("", new { id = response.Id }, response);
//        }
//        catch (Exception ex)
//        {
//            throw new Exception(ex.Message);
//        }
//    }
//    [HttpPut("mark-as-paid")]
//    [ProducesResponseType(typeof(ResultMessageDto), 201)]
//    [ProducesResponseType(typeof(PaymentOrderDto), 200)]
//    public async Task<IActionResult> MarkAsPaid([FromBody] PaymentOrderDto dto)
//    {
//        if (!ModelState.IsValid)
//        {
//            return BadRequest(ModelState);
//        }
//        try
//        {
//            dto.IsPaid = true;
//            dto.ReceivedOn = DateTime.Now;
//            var response = await _PaymentOrderService.Edit(dto);
//            return CreatedAtRoute("", new { id = response.Id }, response);
//        }
//        catch (Exception ex)
//        {
//            throw new Exception(ex.Message);
//        }
//    }
//    [HttpDelete]
//    [ProducesResponseType(typeof(ResultMessageDto), 201)]
//    public async Task<IActionResult> Delete(int id)
//    {
//        try
//        {
//            var response = await _PaymentOrderService.Delete(id);
//            return Ok(response);
//        }
//        catch (Exception ex)
//        {
//            throw new Exception(ex.Message);
//        }

//    }
//    [HttpGet("order-print/{id}")]
//    public async Task<IActionResult> GetPdfOrder(int id)
//    {
//        var paymentOrder = await _PaymentOrderService.GetOrderById(id);
//        var allOrderTypes = await _paymentOrderTypeService.GetList();
//        var orderType = allOrderTypes.FirstOrDefault(t => t.PaymentOrderTypeId == paymentOrder?.PaymentOrderTypeId);
//        if (paymentOrder is null || orderType is null)
//        {
//            return NotFound();
//        }
//        string preparedUserName = string.Empty;
//        if (!string.IsNullOrEmpty(paymentOrder.CreatedBy))
//        {
//            var user = await _userService.GetByUserName(paymentOrder.CreatedBy ?? string.Empty);
//            preparedUserName = $"{user.FirstName} {user.MiddleName} {user.LastName}";
//        }

//        var details = await _paymentOrderDetailService.GetListByPaymentOrderId(paymentOrder.PaymentOrderId);

//        var orderRead = new PaymentOrderReadModel
//        {
//            PaymentReference = paymentOrder.PaymentReference,
//            SourceId = paymentOrder.SourceId,
//            Amount = paymentOrder.Amount,
//            Date = paymentOrder.Date,
//            ApplicableDateFrom = paymentOrder.ApplicableDateFrom,
//            ApplicableDateTo = paymentOrder.ApplicableDateTo,
//            ReceivedOn = paymentOrder.ReceivedOn,
//            IsPaid = paymentOrder.IsPaid,
//            PaymentCategory = paymentOrder.PaymentCategory,
//            PaymentSubCategory = paymentOrder.PaymentSubCategory,
//            PaymentOrderId = paymentOrder.PaymentOrderId,
//            PaymentOrderTypeId = paymentOrder.PaymentOrderTypeId,
//            PaymentOrderTypeDescription = $"{orderType?.LocalLanguageDescription} - {orderType?.Description}",
//            CreatedBy = preparedUserName,
//            Remark = paymentOrder.Remark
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
//        var vehRead = new VehiclePaymentReadModel();
//        var payerRead = new PayerReadModel();
//        if (paymentOrder.PaymentCategory == PaymentCategory.Vehicle)
//        {
//            var ownershipCertificates = await _vehicleOwnershipService.GetListByVehicleId(paymentOrder.SourceId);
//            var plateNumbers = await _plateNumberIssuanceService.GetListByVehicleId(paymentOrder.SourceId);
//            var owners = await _ownerService.GetListByVehicleId(paymentOrder.SourceId);
//            var currentCertificate = ownershipCertificates.MaxBy(o => o.VehicleOwnershipCertificateId);
//            var currentPlateNumber = plateNumbers.MaxBy(p => p.PlateNumberIssuanceId);
//            var owner = owners.MaxBy(o => o.OwnerId);

//            string ownerName = string.Empty;
//            string ownerZone = string.Empty;
//            string ownerWereda = string.Empty;
//            if (owner != null)
//            {
//                ownerZone = (await _zoneService.GetById(owner.ZoneId))?.Data?.Description ?? "";
//                ownerWereda = (await _weredaService.GetById(owner.WeredaId))?.Data?.Description ?? "";
//                ownerName = owner.OwnerType switch
//                {
//                    Application.Dtos.Settings.OwnerType.Individual => $"{owner.FristName} {owner.MiddleName} {owner.LastName}",
//                    Application.Dtos.Settings.OwnerType.Government => $"{owner.GovernmentBodyOwnerName}",
//                    Application.Dtos.Settings.OwnerType.Company => $"{owner.OrganizationName}",
//                    Application.Dtos.Settings.OwnerType.Group => $"{owner.GroupName}",
//                    _ => string.Empty
//                };
//            }

//            payerRead = new PayerReadModel
//            {
//                Name = ownerName,
//                Email = owner?.EmailAddress,
//                PhoneNumber = owner?.PhoneNumber,
//                Zone = ownerZone,
//                Wereda = ownerWereda,
//                Kebele = owner?.KebeleName,
//                HouseNumber = owner?.HouseNumber,

//            };
//            var vehicleReg = (await _vehicleRegistrationService.GetById(paymentOrder.SourceId))?.Data;

//            vehRead = new VehiclePaymentReadModel
//            {
//                ChassisNumber = vehicleReg?.ChassisNumber,
//                EngineNumber = vehicleReg?.EngineNumber,
//                PlateNumber = currentPlateNumber?.FullPlateNumber,
//                OwnershipCertificateNumber = currentCertificate?.OwnershipNumber,
//                ServiceNumber = vehicleReg?.ServiceNumber,
//            };
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.Driver)
//        {
//            var result = await _applicantService.GetById(paymentOrder.SourceId);
//            if (result != null && result.Data != null)
//            {
//                var applicant = result.Data;

//                int applicantId = applicant.ApplicantId;
//                var additionalLicense = (await _applicantAdditionalLicenseService.GetApplicantAdditionalLicenses(applicantId))
//                    .OrderByDescending(l => l.ApplicantAdditionalLicenseId)
//                    .FirstOrDefault();
//                int licenseTypeId = additionalLicense is not null ? additionalLicense.LicenseTypeId : applicant.LicenseTypeId;

//                //var licenseGrade = (await _licenseTypeService.GetById(applicant.LicenseTypeId))?.Data?.Name;
//                var licenseGrade = (await _licenseTypeService.GetById(licenseTypeId))?.Data?.Name;

//                payerRead = new PayerReadModel
//                {
//                    Name = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}",
//                    LicenseGrade = licenseGrade
//                };
//            }
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.License)
//        {
//            var result = await _licenseService.GetById(paymentOrder.SourceId);
//            if (result != null && result.Data != null)
//            {
//                var license = result.Data;
//                int applicantId = license.ApplicantId ?? -1;
//                var additionalLicense = (await _applicantAdditionalLicenseService.GetApplicantAdditionalLicenses(applicantId))
//                    .OrderByDescending(l => l.ApplicantAdditionalLicenseId)
//                    .FirstOrDefault();
//                int licenseTypeId = additionalLicense is not null ? additionalLicense.LicenseTypeId : license.LicenseTypeId;
//                var licenseGrade = (await _licenseTypeService.GetById(licenseTypeId))?.Data?.Name;

//                payerRead = new PayerReadModel
//                {
//                    Name = $"{license.FirstName} {license.MiddleName} {license.LastName}",
//                    LicenseGrade = licenseGrade
//                };
//            }
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.QualityAssurance)
//        {
//            if (paymentOrder.PaymentSubCategory == PaymentSubCategory.Garage)
//            {
//                var garage = (await _inspectionInstitutionService.GetById(paymentOrder.SubSourceId))?.Data;
//                string ownerName = string.Empty;
//                string ownerZone = string.Empty;
//                string ownerWereda = string.Empty;
//                if (garage != null)
//                {
//                    ownerZone = (await _zoneService.GetById(garage.ZoneId))?.Data?.Description ?? "";
//                    ownerWereda = (await _weredaService.GetById(garage.WeredaId))?.Data?.Description ?? "";
//                    payerRead = new PayerReadModel
//                    {
//                        Name = $"{garage.LocalLanguageInspectionInstitutionName}-{garage.InspectionInstitutionName}",
//                        TIN = garage.TinNo,
//                        GarageType = garage.GarageType,
//                        Zone = ownerZone,
//                        Wereda = ownerWereda,
//                        Kebele = garage.KebeleName,
//                        PhoneNumber = garage.PhoneNumber1,
//                    };
//                }
//            }
//            else if (paymentOrder.PaymentSubCategory == PaymentSubCategory.Training_Center)
//            {
//                var trainingCenter = (await _trainingCenterService.GetById(paymentOrder.SubSourceId))?.Data;
//                string ownerName = string.Empty;
//                string ownerZone = string.Empty;
//                string ownerWereda = string.Empty;
//                if (trainingCenter != null)
//                {
//                    ownerZone = (await _zoneService.GetById(trainingCenter.ZoneId))?.Data?.Description ?? "";
//                    ownerWereda = (await _weredaService.GetById(trainingCenter.WeredaId))?.Data?.Description ?? "";
//                    payerRead = new PayerReadModel
//                    {
//                        Name = $"{trainingCenter.LocalLanguageTrainingCenterName}-{trainingCenter.TrainingCenterName}",
//                        TIN = trainingCenter.TinNo,
//                        IssuedLicenseType = trainingCenter.AllowedLicenseType,
//                        Zone = ownerZone,
//                        Wereda = ownerWereda,
//                        Kebele = trainingCenter.KebeleName,
//                        PhoneNumber = trainingCenter.PhoneNumber1,
//                    };
//                }
//            }
//        }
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
//    [HttpGet("invoice-print/{id}")]
//    public async Task<IActionResult> GetPdfInvoice(int id)
//    {
//        var paymentOrder = await _PaymentOrderService.GetOrderById(id);
//        var allOrderTypes = await _paymentOrderTypeService.GetList();
//        var orderType = allOrderTypes.FirstOrDefault(t => t.PaymentOrderTypeId == paymentOrder?.PaymentOrderTypeId);
//        if (paymentOrder is null || orderType is null)
//        {
//            return NotFound();
//        }
//        var details = await _paymentOrderDetailService.GetListByPaymentOrderId(paymentOrder.PaymentOrderId);
//        string receiveUserName = string.Empty;
//        if (!string.IsNullOrEmpty(paymentOrder.ReceivedBy))
//        {
//            var user = await _userService.GetByUserName(paymentOrder.ReceivedBy ?? string.Empty);
//            receiveUserName = $"{user.FirstName} {user.MiddleName} {user.LastName}";
//        }
//        var orderRead = new PaymentOrderReadModel
//        {
//            PaymentReference = paymentOrder.PaymentReference,
//            SourceId = paymentOrder.SourceId,
//            Amount = paymentOrder.Amount,
//            Date = paymentOrder.Date,
//            ApplicableDateFrom = paymentOrder.ApplicableDateFrom,
//            ApplicableDateTo = paymentOrder.ApplicableDateTo,
//            ReceivedOn = paymentOrder.ReceivedOn ?? paymentOrder.Date,
//            IsPaid = paymentOrder.IsPaid,
//            PaymentCategory = paymentOrder.PaymentCategory,
//            PaymentSubCategory = paymentOrder.PaymentSubCategory,
//            PaymentOrderId = paymentOrder.PaymentOrderId,
//            PaymentOrderTypeId = paymentOrder.PaymentOrderTypeId,
//            PaymentOrderTypeDescription = $"{orderType?.LocalLanguageDescription} - {orderType?.Description}",
//            ReceivedBy = receiveUserName,
//            Remark = paymentOrder.Remark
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
//        var vehRead = new VehiclePaymentReadModel();
//        var payerRead = new PayerReadModel();

//        if (paymentOrder.PaymentCategory == PaymentCategory.Vehicle)
//        {
//            var ownershipCertificates = await _vehicleOwnershipService.GetListByVehicleId(paymentOrder.SourceId);
//            var plateNumbers = await _plateNumberIssuanceService.GetListByVehicleId(paymentOrder.SourceId);
//            var owners = await _ownerService.GetListByVehicleId(paymentOrder.SourceId);
//            var currentCertificate = ownershipCertificates.MaxBy(o => o.VehicleOwnershipCertificateId);
//            var currentPlateNumber = plateNumbers.MaxBy(p => p.PlateNumberIssuanceId);
//            var owner = owners.MaxBy(o => o.OwnerId);
//            string ownerName = string.Empty;
//            if (owner != null)
//            {
//                ownerName = owner.OwnerType switch
//                {
//                    Application.Dtos.Settings.OwnerType.Individual => $"{owner.FristName} {owner.MiddleName} {owner.LastName}",
//                    Application.Dtos.Settings.OwnerType.Government => $"{owner.GovernmentBodyOwnerName}",
//                    Application.Dtos.Settings.OwnerType.Company => $"{owner.OrganizationName}",
//                    Application.Dtos.Settings.OwnerType.Group => $"{owner.GroupName}",
//                    _ => string.Empty
//                };
//            }

//            payerRead = new PayerReadModel
//            {
//                Name = ownerName,
//                Email = owner?.EmailAddress,
//                PhoneNumber = owner?.PhoneNumber
//            };

//            var vehicleReg = (await _vehicleRegistrationService.GetById(paymentOrder.SourceId))?.Data;

//            vehRead = new VehiclePaymentReadModel
//            {
//                ChassisNumber = vehicleReg?.ChassisNumber,
//                EngineNumber = vehicleReg?.EngineNumber,
//                PlateNumber = currentPlateNumber?.FullPlateNumber,
//                OwnershipCertificateNumber = currentCertificate?.OwnershipNumber,
//                ServiceNumber = vehicleReg?.ServiceNumber,
//            };
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.Driver)
//        {
//            var result = await _applicantService.GetById(paymentOrder.SourceId);
//            if (result != null && result.Data != null)
//            {
//                var applicant = result.Data;
//                int applicantId = applicant.ApplicantId;
//                var additionalLicense = (await _applicantAdditionalLicenseService.GetApplicantAdditionalLicenses(applicantId))
//                    .OrderByDescending(l => l.ApplicantAdditionalLicenseId)
//                    .FirstOrDefault();
//                int licenseTypeId = additionalLicense is not null ? additionalLicense.LicenseTypeId : applicant.LicenseTypeId;

//                //var licenseGrade = (await _licenseTypeService.GetById(applicant.LicenseTypeId))?.Data?.Name;
//                var licenseGrade = (await _licenseTypeService.GetById(licenseTypeId))?.Data?.Name;

//                payerRead = new PayerReadModel
//                {
//                    Name = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}",
//                    LicenseGrade = licenseGrade
//                };
//            }
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.License)
//        {
//            var result = await _licenseService.GetById(paymentOrder.SourceId);
//            if (result != null && result.Data != null)
//            {
//                var license = result.Data;
//                int applicantId = license.ApplicantId ?? -1;
//                var additionalLicense = (await _applicantAdditionalLicenseService.GetApplicantAdditionalLicenses(applicantId))
//                    .OrderByDescending(l => l.ApplicantAdditionalLicenseId)
//                    .FirstOrDefault();
//                int licenseTypeId = additionalLicense is not null ? additionalLicense.LicenseTypeId : license.LicenseTypeId;
//                var licenseGrade = (await _licenseTypeService.GetById(licenseTypeId))?.Data?.Name;
//                payerRead = new PayerReadModel
//                {
//                    Name = $"{license.FirstName} {license.MiddleName} {license.LastName}",
//                    LicenseGrade = licenseGrade
//                };
//            }
//        }
//        else if (paymentOrder.PaymentCategory == PaymentCategory.QualityAssurance)
//        {
//            if (paymentOrder.PaymentSubCategory == PaymentSubCategory.Garage)
//            {
//                var garage = (await _inspectionInstitutionService.GetById(paymentOrder.SubSourceId))?.Data;
//                string ownerName = string.Empty;
//                string ownerZone = string.Empty;
//                string ownerWereda = string.Empty;
//                string GaragType = string.Empty;
//                if (garage != null)
//                {
//                    ownerZone = (await _zoneService.GetById(garage.ZoneId))?.Data?.Description ?? "";
//                    ownerWereda = (await _weredaService.GetById(garage.WeredaId))?.Data?.Description ?? "";
//                    payerRead = new PayerReadModel
//                    {
//                        Name = $"{garage.LocalLanguageInspectionInstitutionName}-{garage.InspectionInstitutionName}",
//                        TIN = garage.TinNo,
//                        GarageType = garage.GarageType,
//                        Zone = ownerZone,
//                        Wereda = ownerWereda,
//                        Kebele = garage.KebeleName,
//                        PhoneNumber = garage.PhoneNumber1,
//                    };
//                }
//            }
//            else if (paymentOrder.PaymentSubCategory == PaymentSubCategory.Training_Center)
//            {
//                var trainingCenter = (await _trainingCenterService.GetById(paymentOrder.SubSourceId))?.Data;
//                string ownerName = string.Empty;
//                string ownerZone = string.Empty;
//                string ownerWereda = string.Empty;
//                if (trainingCenter != null)
//                {
//                    ownerZone = (await _zoneService.GetById(trainingCenter.ZoneId))?.Data?.Description ?? "";
//                    ownerWereda = (await _weredaService.GetById(trainingCenter.WeredaId))?.Data?.Description ?? "";
//                    payerRead = new PayerReadModel
//                    {
//                        Name = $"{trainingCenter.LocalLanguageTrainingCenterName}-{trainingCenter.TrainingCenterName}",
//                        TIN = trainingCenter.TinNo,
//                        IssuedLicenseType = trainingCenter.AllowedLicenseType,
//                        Zone = ownerZone,
//                        Wereda = ownerWereda,
//                        Kebele = trainingCenter.KebeleName,
//                        PhoneNumber = trainingCenter.PhoneNumber1,

//                    };
//                }
//            }
//        }
//        var document = new PaymentInvoiceDocument(orderRead, headerRead, vehRead, payerRead);

//        //var pdfBytes = document.GeneratePdf();
//        var pdfStream = new MemoryStream();
//        document.GeneratePdf(pdfStream);
//        pdfStream.Seek(0, SeekOrigin.Begin);
//        return File(pdfStream, "application/pdf", "invoice-document.pdf");

//        //return File(pdfBytes, "application/pdf", $"Payment_Order_{paymentOrder.PaymentOrderId}.pdf");

//        //var fileBytes = pdfStream.ToArray();
//        //return Ok(new { Length = fileBytes.Length, Base64 = Convert.ToBase64String(fileBytes) });
//    }
//    [HttpPost("payment-report")]
//    public async Task<IActionResult> GetPaymentReport(PaymentReportParameterDto parameterDto)
//    {
//        List<PaymentOrderReadModel> list = new List<PaymentOrderReadModel>();
//        var paymentOrders = (await _PaymentOrderService
//            .GetList())
//            .Where(p => p.Date.HasValue
//                && p.Date.Value.Date >= parameterDto.Start.Date
//                && p.Date.Value.Date <= parameterDto.End.Date
//                && p.PaymentCategory == parameterDto.Category)
//            .OrderBy(p => p.PaymentOrderId)
//            .ToList();
//        if (parameterDto.Status == PaymentReportPaymentStatusType.Paid)
//        {
//            paymentOrders = paymentOrders
//                .Where(p => p.IsPaid)
//                .ToList();
//        }
//        else if (parameterDto.Status == PaymentReportPaymentStatusType.Waiting)
//        {
//            paymentOrders = paymentOrders
//               .Where(p => !p.IsPaid)
//               .ToList();
//        }
//        if (parameterDto.PaymentOrderTypeId != 0)
//        {
//            paymentOrders = paymentOrders
//                .Where(p => p.PaymentOrderTypeId == parameterDto.PaymentOrderTypeId)
//                .ToList();
//        }
//        var allOrderTypes = await _paymentOrderTypeService.GetList();

//        foreach (var paymentOrder in paymentOrders)
//        {
//            var orderType = allOrderTypes.FirstOrDefault(t => t.PaymentOrderTypeId == paymentOrder?.PaymentOrderTypeId);
//            if (paymentOrder is null || orderType is null)
//            {
//                continue;
//            }
//            var orderRead = new PaymentOrderReadModel
//            {
//                PaymentReference = paymentOrder.PaymentReference,
//                SourceId = paymentOrder.SourceId,
//                Amount = paymentOrder.Amount,
//                Date = paymentOrder.Date,
//                IsPaid = paymentOrder.IsPaid,
//                PaymentCategory = paymentOrder.PaymentCategory,
//                PaymentOrderId = paymentOrder.PaymentOrderId,
//                PaymentOrderTypeId = paymentOrder.PaymentOrderTypeId,
//                PaymentOrderTypeDescription = $"{orderType?.LocalLanguageDescription} - {orderType?.Description}",
//                Remark = paymentOrder.Remark
//            };
//            list.Add(orderRead);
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
//        var vehRead = new VehiclePaymentReadModel();
//        var payerRead = new PayerReadModel();


//        var document = new PaymentOrderReportDocument(list.ToArray(), headerRead, parameterDto);

//        //var pdfBytes = document.GeneratePdf();
//        var pdfStream = new MemoryStream();
//        document.GeneratePdf(pdfStream);
//        pdfStream.Seek(0, SeekOrigin.Begin);
//        return File(pdfStream, "application/pdf", "payment-report.pdf");
//    }
//}
//public class PaymentOrderDocument : IDocument
//{
//    public PaymentOrderReadModel Model { get; }
//    public LetterHeadReadModel LetterHeaderModel { get; }
//    public VehiclePaymentReadModel VehicleModel { get; }
//    public PayerReadModel PayerModel { get; }
//    public PaymentOrderDocument(PaymentOrderReadModel model, LetterHeadReadModel letterHeaderModel, VehiclePaymentReadModel vehicleModel, PayerReadModel payerModel)
//    {
//        Model = model;
//        LetterHeaderModel = letterHeaderModel;
//        VehicleModel = vehicleModel;
//        PayerModel = payerModel;
//    }

//    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
//    public DocumentSettings GetSettings() => DocumentSettings.Default;

//    public void Compose(IDocumentContainer container)
//    {
//        container
//            .Page(page =>
//            {
//                page.Margin(50);

//                page.Header().Element(ComposeHeader);
//                page.Content().Element(ComposeContent);

//                //page.Footer().AlignCenter().Text(x =>
//                //{
//                //	x.CurrentPageNumber();
//                //	x.Span(" / ");
//                //	x.TotalPages();
//                //});
//            });
//    }

//    void ComposeHeader(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        container.Row(row =>
//        {
//            row.ConstantItem(50).Height(50).Placeholder();
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text($"{LetterHeaderModel.LocalLanguageTitle}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"{LetterHeaderModel.Title}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"Payment Order Voucher").Style(titleStyle).AlignCenter().Underline();

//                //column.Item().Text(text =>
//                //{
//                //	text.Span("Service No: ").SemiBold();
//                //	text.Span($"{Model.PaymentReference}");
//                //});
//                //column.Item().Text(text =>
//                //{
//                //	text.Span("Date: ").SemiBold();
//                //	text.Span($"{DateTime.Now:dd/MM/yyyy}");
//                //});
//                //column.Item().Text(text =>
//                //{
//                //	text.Span("Order No: ").SemiBold();
//                //	text.Span($"{Model.PaymentOrderId:D7}");
//                //});
//            });

//            //row.ConstantItem(30).Height(30).Placeholder();
//        });
//    }
//    void ComposeContent(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        var amount = (int)Model.Amount;
//        var cents = (int)(Model.Amount - Math.Truncate(Model.Amount));

//        container.PaddingVertical(40).Column(column =>
//        {
//            column.Spacing(5);

//            column.Item().Element(ComposeBodyHeader);
//            column.Item().Element(CellStyle).Text($"{Model.PaymentOrderTypeDescription}").Style(titleStyle).AlignCenter();
//            if (Model.ApplicableDateFrom.HasValue || Model.ApplicableDateTo.HasValue)
//            {
//                column.Item().Text($"From {Model.ApplicableDateFrom:dd/MM/yyyy} to {Model.ApplicableDateTo:dd/MM/yyyy}").Style(titleStyle).AlignCenter();
//            }
//            column.Item().Element(ComposeOwnerHeader);
//            column.Item().Element(ComposeTable);
//            column.Item().PaddingRight(5).AlignRight().Text($"Total : {Model.Amount:N2}").Bold();
//            column.Item().Element(ComposeAmountInWords);
//            column.Item().Element(ComposeRemark);
//            column.Item().Element(ComposePreparedBy);
//            column.Item().Element(ComposePreparedByLabel);
//        });

//        static IContainer CellStyle(IContainer container)
//        {
//            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
//        }
//    }
//    void ComposeBodyHeader(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem();
//            row.ConstantItem(150).Column(column =>
//            {
//                column.Item().Text(text =>
//                {
//                    if (Model.PaymentCategory == PaymentCategory.Vehicle)
//                    {
//                        text.Span("Service No: ").SemiBold();
//                        text.Span($"{VehicleModel.ServiceNumber}").Underline();
//                    }
//                    else if (Model.PaymentCategory == PaymentCategory.Driver)
//                    {
//                        text.Span("Registration No: ").SemiBold();
//                        text.Span($"A{Model.SourceId:D7}").Underline();
//                    }
//                    else if (Model.PaymentCategory == PaymentCategory.License)
//                    {
//                        text.Span("License No: ").SemiBold();
//                        text.Span($"D{Model.SourceId:D7}").Underline();
//                    }
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Date: ").SemiBold();
//                    text.Span($"{Model.Date:dd/MM/yyyy}").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Order No: ").SemiBold();
//                    text.Span($"{Model.PaymentOrderId:D7}").Underline();
//                });
//            });

//            //row.ConstantItem(100).Height(50).Placeholder();
//        });

//    }
//    //void ComposeReasonHeader(IContainer container)
//    //{
//    //	container.Row(row =>
//    //	{
//    //		var titleStyle = TextStyle.Default.FontSize(12).SemiBold().FontColor(Colors.Blue.Medium);

//    //		row.RelativeItem().Column(column =>
//    //		{
//    //			column.Item().Text($"{Model.PaymentOrderTypeDescription}").Style(titleStyle).AlignCenter();
//    //		});
//    //	});
//    //}
//    void ComposeOwnerHeader(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//                column.Spacing(2);
//                column.Item().Text(text =>
//                {
//                    if (Model.PaymentCategory == PaymentCategory.Vehicle)
//                    {
//                        text.Span("Owner: ").SemiBold();
//                    }
//                    else
//                    {
//                        text.Span("Name: ").SemiBold();
//                    }
//                    text.Span($"{PayerModel.Name}").Underline();
//                });
//                if (Model.PaymentCategory == PaymentCategory.Driver || Model.PaymentCategory == PaymentCategory.License)
//                {
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Grade: ").SemiBold();
//                        text.Span($"{PayerModel.LicenseGrade}").Underline();
//                    });
//                }
//                //column.Item().Text(text =>
//                //{
//                //	text.Span("Region: ").SemiBold();
//                //	text.Span($"{PayerModel.Region}").Underline();
//                //});
//                column.Item().Text(text =>
//                {
//                    text.Span("Zone: ").SemiBold();
//                    text.Span($"{PayerModel.Zone}").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Wereda: ").SemiBold();
//                    text.Span($"{PayerModel.Wereda}").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Kebele: ").SemiBold();
//                    text.Span($"{PayerModel.Kebele}").Underline();
//                });

//                column.Item().Text(text =>
//                {
//                    text.Span("House No: ").SemiBold();
//                    text.Span($"{PayerModel.HouseNumber}").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Phone No: ").SemiBold();
//                    text.Span($"{PayerModel.PhoneNumber}").Underline();
//                });
//            });
//            row.RelativeItem().Column(column =>
//            {
//                if (Model.PaymentCategory == PaymentCategory.Vehicle)
//                {
//                    column.Spacing(2);
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Plate No: ").SemiBold();
//                        text.Span($"{VehicleModel.PlateNumber}").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Ownership Cert No: ").SemiBold();
//                        text.Span($"{VehicleModel.OwnershipCertificateNumber}").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Chansis No: ").SemiBold();
//                        text.Span($"{VehicleModel.ChassisNumber}").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Engine Number: ").SemiBold();
//                        text.Span($"{VehicleModel.EngineNumber}").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Capacity: ").SemiBold();
//                        text.Span($"");
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Inspection No: ").SemiBold();
//                        text.Span($"");
//                    });
//                }
//                else if (Model.PaymentCategory == PaymentCategory.QualityAssurance)
//                {
//                    column.Spacing(2);
//                    column.Item().Text(text =>
//                    {
//                        text.Span("TIN: ").SemiBold();
//                        text.Span($"{PayerModel.TIN}").Underline();
//                    });
//                    if (Model.PaymentSubCategory == PaymentSubCategory.Garage)
//                    {
//                        column.Item().Text(text =>
//                        {
//                            text.Span("Garage Type: ").SemiBold();
//                            text.Span($"{PayerModel.GarageType}").Underline();
//                        });
//                    }
//                    else if (Model.PaymentSubCategory == PaymentSubCategory.Training_Center)
//                    {
//                        column.Item().Text(text =>
//                        {
//                            text.Span("Issued License: ").SemiBold();
//                            text.Span($"{PayerModel.IssuedLicenseType}").Underline();
//                        });
//                    }

//                }
//            });
//        });
//    }
//    void ComposeTable(IContainer container)
//    {
//        container.Table(table =>
//        {
//            table.ColumnsDefinition(columns =>
//            {
//                //columns.ConstantColumn(25);
//                columns.RelativeColumn(3);
//                columns.RelativeColumn();
//            });

//            table.Header(header =>
//            {
//                //header.Cell().Element(CellStyle).Text("#");
//                header.Cell().Element(CellStyle).Padding(5).Text("Reason of Payment");
//                header.Cell().Element(CellStyle).Padding(5).AlignRight().Text("Amount");
//                static IContainer CellStyle(IContainer container)
//                {
//                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2);
//                }
//            });

//            //foreach (var item in Model.Items)
//            //{
//            //table.Cell().Element(CellStyle).Text("1");
//            table.Cell().Element(CellStyle).Text(Model.PaymentOrderTypeDescription);
//            table.Cell().Element(CellStyle).AlignRight().Text($"{Model.Amount - Model.PaymentOrderDetails.Sum(d => d.Amount):N2}");

//            static IContainer CellStyle(IContainer container)
//            {
//                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
//            }
//            //}
//            foreach (var item in Model.PaymentOrderDetails)
//            {
//                //table.Cell().Element(CellStyle).Text("1");
//                table.Cell().Element(CellStyle).Text(item.PaymentOrderTypeDescription);
//                table.Cell().Element(CellStyle).AlignRight().Text($"{item.Amount:N2}");
//            }
//        });
//    }
//    void ComposeAmountInWords(IContainer container)
//    {
//        var amount = (int)Model.Amount;
//        var cents = (int)((Model.Amount - Math.Truncate(Model.Amount)) * 100);

//        container.Row(row =>
//        {

//            row.AutoItem().Column(column =>
//            {
//                column.Item().Padding(5).Text(text =>
//                {
//                    text.Span("Amount in Words: ").SemiBold();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Background(Colors.Grey.Lighten3).Padding(5).Text($"{amount.ToWords(false)} birr and {cents.ToWords(false)} cents");
//            });

//        });
//    }
//    void ComposeRemark(IContainer container)
//    {
//        container.Row(row =>
//        {

//            row.AutoItem().Column(column =>
//            {
//                column.Item().Padding(5).Text(text =>
//                {
//                    text.Span("Remark: ").SemiBold();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Padding(5).Text($"{Model.Remark}");
//            });

//        });
//    }
//    void ComposePreparedBy(IContainer container)
//    {

//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//            });
//            row.RelativeItem().PaddingTop(10).BorderBottom(1).BorderColor(Colors.Black).Column(column =>
//            {
//                column.Item().Padding(5).Text($"{Model.CreatedBy}");
//            });
//        });
//    }
//    void ComposePreparedByLabel(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text("Prepared by (Name and Signature)");
//            });
//        });
//    }
//}

//public class PaymentInvoiceDocument : IDocument
//{
//    public PaymentOrderReadModel Model { get; }
//    public LetterHeadReadModel LetterHeaderModel { get; }
//    public VehiclePaymentReadModel VehicleModel { get; }
//    public PayerReadModel PayerModel { get; }
//    public PaymentInvoiceDocument(PaymentOrderReadModel model, LetterHeadReadModel letterHeaderModel, VehiclePaymentReadModel vehicleModel, PayerReadModel payerModel)
//    {
//        Model = model;
//        LetterHeaderModel = letterHeaderModel;
//        VehicleModel = vehicleModel;
//        PayerModel = payerModel;
//    }

//    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
//    public DocumentSettings GetSettings() => DocumentSettings.Default;

//    public void Compose(IDocumentContainer container)
//    {
//        container
//            .Page(page =>
//            {
//                page.Margin(50);

//                page.Header().Element(ComposeHeader);
//                page.Content().Element(ComposeContent);
//            });
//    }

//    void ComposeHeader(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        container.Row(row =>
//        {
//            row.ConstantItem(50).Height(50).Placeholder();
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text($"{LetterHeaderModel.LocalLanguageTitle}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"{LetterHeaderModel.Title}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"Cash Receipt Voucher").Style(titleStyle).AlignCenter().Underline();
//            });

//            row.ConstantItem(50).Height(50).Placeholder();
//        });
//    }
//    void ComposeContent(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        container.PaddingVertical(40).Column(column =>
//        {
//            column.Spacing(10);

//            column.Item().Element(ComposeBodyHeader);
//            //column.Item().Element(CellStyle).Text($"{Model.PaymentOrderTypeDescription}").Style(titleStyle).AlignCenter();
//            //column.Item().Element(ComposeOwnerHeader);
//            column.Item().Element(ComposeTable);
//            column.Item().Element(ComposeCheckNoContainer);
//            column.Item().Element(ComposeAmountInWords);
//            column.Item().Element(ComposeRemark);
//            column.Item().Element(ComposePreparedBy);
//            column.Item().Element(ComposePreparedByLabel);
//        });

//        //static IContainer CellStyle(IContainer container)
//        //{
//        //	return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
//        //}
//    }
//    void ComposeBodyHeader(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text(text =>
//                {
//                    text.Span("Payment Zone: ").SemiBold();
//                    text.Span($"").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Name: ").SemiBold();
//                    text.Span($"{PayerModel.Name}").Underline();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                if (Model.PaymentCategory == PaymentCategory.Vehicle)
//                {
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Capacity: ").SemiBold();
//                        text.Span($"").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Plate No: ").SemiBold();
//                        text.Span($"{VehicleModel.PlateNumber}").Underline();
//                    });
//                }
//                else if (Model.PaymentCategory == PaymentCategory.Driver || Model.PaymentCategory == PaymentCategory.License)
//                {
//                    column.Item().Text(text =>
//                    {
//                        text.Span(" ").SemiBold();
//                        text.Span($"").Underline();
//                    });
//                    column.Item().Text(text =>
//                    {
//                        text.Span("Grade: ").SemiBold();
//                        text.Span($"{PayerModel.LicenseGrade}").Underline();
//                    });
//                }
//                else if (Model.PaymentCategory == PaymentCategory.QualityAssurance)
//                {
//                    column.Item().Text(text =>
//                    {
//                        text.Span("TIN: ").SemiBold();
//                        text.Span($"{PayerModel.TIN}").Underline();
//                    });
//                    if (Model.PaymentSubCategory == PaymentSubCategory.Garage)
//                    {
//                        column.Item().Text(text =>
//                        {
//                            text.Span("Garage Type: ").SemiBold();
//                            text.Span($"{PayerModel.GarageType}").Underline();
//                        });
//                    }
//                    else if (Model.PaymentSubCategory == PaymentSubCategory.Training_Center)
//                    {
//                        column.Item().Text(text =>
//                        {
//                            text.Span("Issued License: ").SemiBold();
//                            text.Span($"{PayerModel.IssuedLicenseType}").Underline();
//                        });
//                    }
//                }
//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text(text =>
//                {
//                    text.Span("Date: ").SemiBold();
//                    text.Span($"{Model.ReceivedOn:dd/MM/yyyy}").Underline();
//                });
//                column.Item().Text(text =>
//                {
//                    text.Span("Order No: ").SemiBold();
//                    text.Span($"{Model.PaymentOrderId:D7}").Underline();
//                });

//            });
//        });

//    }

//    void ComposeCheckNoContainer(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//                column.Spacing(2);
//                column.Item().Text(text =>
//                {
//                    text.Span("Check No: ").SemiBold();
//                    text.Span($"______________");
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Spacing(2);
//                column.Item().Text(text =>
//                {
//                    if (Model.PaymentCategory == PaymentCategory.Vehicle)
//                    {
//                        text.Span("Service No: ").SemiBold();
//                        text.Span($"{VehicleModel.ServiceNumber}").Underline();
//                    }
//                    else if (Model.PaymentCategory == PaymentCategory.Driver)
//                    {
//                        text.Span("Registration No: ").SemiBold();
//                        text.Span($"A{Model.SourceId:D7}").Underline();
//                    }
//                    else if (Model.PaymentCategory == PaymentCategory.License)
//                    {
//                        text.Span("License No: ").SemiBold();
//                        text.Span($"D{Model.SourceId:D7}").Underline();
//                    }
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Spacing(2);
//                column.Item().AlignRight().Text(text =>
//                {
//                    text.Span("Total : ").SemiBold();
//                    text.Span($"{Model.Amount:N2}").Underline();
//                });

//            });
//        });
//    }
//    void ComposeAmountInWords(IContainer container)
//    {
//        var amount = (int)Model.Amount;
//        var cents = (int)((Model.Amount - Math.Truncate(Model.Amount)) * 100);

//        container.Row(row =>
//        {

//            row.AutoItem().Column(column =>
//            {
//                column.Item().Padding(5).Text(text =>
//                {
//                    text.Span("Amount in Words: ").SemiBold();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Background(Colors.Grey.Lighten3).Padding(5).Text($"{amount.ToWords(false)} birr and {cents.ToWords(false)} cents");
//            });

//        });
//    }
//    void ComposeTable(IContainer container)
//    {
//        container.Table(table =>
//        {
//            table.ColumnsDefinition(columns =>
//            {
//                //columns.ConstantColumn(25);
//                columns.RelativeColumn(3);
//                columns.RelativeColumn();
//            });

//            table.Header(header =>
//            {
//                //header.Cell().Element(CellStyle).Text("#");
//                header.Cell().Element(CellStyle).Padding(5).Text("Reason of Payment");
//                header.Cell().Element(CellStyle).Padding(5).AlignRight().Text("Amount");

//                static IContainer CellStyle(IContainer container)
//                {
//                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2);
//                }
//            });

//            //foreach (var item in Model.Items)
//            //{
//            //table.Cell().Element(CellStyle).Text("1");
//            var reasonDesc = Model.PaymentOrderTypeDescription;
//            if (Model.PaymentOrderDetails.Any())
//            {
//                reasonDesc = $"{reasonDesc} ({Model.PaymentOrderDetails.Count} Detail Payments)";
//            }
//            if (Model.ApplicableDateFrom.HasValue || Model.ApplicableDateTo.HasValue)
//            {
//                reasonDesc = $"{reasonDesc} (From {Model.ApplicableDateFrom:dd/MM/yyyy} to {Model.ApplicableDateTo:dd/MM/yyyy})";
//            }
//            table.Cell().Element(CellStyle).Text(reasonDesc);
//            table.Cell().Element(CellStyle).AlignRight().Text($"{Model.Amount:N2}");

//            static IContainer CellStyle(IContainer container)
//            {
//                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
//            }
//            //}
//            //foreach (var item in Model.PaymentOrderDetails)
//            //{
//            //	//table.Cell().Element(CellStyle).Text("1");
//            //	table.Cell().Element(CellStyle).Text(item.PaymentOrderTypeDescription);
//            //	table.Cell().Element(CellStyle).AlignRight().Text($"{item.Amount:N2}");
//            //}
//        });
//    }

//    void ComposePreparedBy(IContainer container)
//    {

//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//            });
//            row.RelativeItem().PaddingTop(10).BorderBottom(1).BorderColor(Colors.Black).Column(column =>
//            {
//                column.Item().Padding(5).Text($"{Model.ReceivedBy}");
//            });
//        });
//    }
//    void ComposePreparedByLabel(IContainer container)
//    {
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text("Cashier (Name and Signature)");
//            });
//        });
//    }
//    void ComposeRemark(IContainer container)
//    {
//        container.Row(row =>
//        {

//            row.AutoItem().Column(column =>
//            {
//                column.Item().Padding(5).Text(text =>
//                {
//                    text.Span("Remark: ").SemiBold();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Padding(5).Text($"{Model.Remark}");
//            });

//        });
//    }
//}

//public class PaymentOrderReportDocument : IDocument
//{
//    public PaymentOrderReadModel[] PaymentOrders { get; }
//    public LetterHeadReadModel LetterHeaderModel { get; }
//    public PaymentReportParameterDto ReportParameter { get; }
//    public PaymentOrderReportDocument(PaymentOrderReadModel[] payments, LetterHeadReadModel letterHeaderModel, PaymentReportParameterDto paymentReportParameterDto)
//    {
//        PaymentOrders = payments;
//        LetterHeaderModel = letterHeaderModel;
//        ReportParameter = paymentReportParameterDto;
//    }

//    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
//    public DocumentSettings GetSettings() => DocumentSettings.Default;

//    public void Compose(IDocumentContainer container)
//    {
//        container
//            .Page(page =>
//            {
//                page.Margin(50);

//                page.Header().Element(ComposeHeader);
//                page.Content().Element(ComposeContent);

//                page.Footer().AlignCenter().Text(x =>
//                {
//                    x.CurrentPageNumber();
//                    x.Span(" / ");
//                    x.TotalPages();
//                });
//            });
//    }

//    void ComposeHeader(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        container.Row(row =>
//        {
//            row.ConstantItem(50).Height(50).Placeholder();
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text($"{LetterHeaderModel.LocalLanguageTitle}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"{LetterHeaderModel.Title}").Style(titleStyle).AlignCenter();
//                column.Item().Text($"Payment Report").Style(titleStyle).AlignCenter().Underline();
//            });

//            row.ConstantItem(50).Height(50).Placeholder();
//        });
//    }
//    void ComposeContent(IContainer container)
//    {
//        var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

//        var totalAmount = PaymentOrders.Sum(p => p.Amount);
//        var amount = (int)totalAmount;
//        var cents = (int)(totalAmount - Math.Truncate(totalAmount));

//        container.PaddingVertical(40).Column(column =>
//        {
//            column.Spacing(5);

//            column.Item().Element(ComposeBodyHeader);
//            column.Item().Element(ComposeTable);
//            column.Item().PaddingRight(5).AlignRight().Text($"Total : {totalAmount:N2}").Bold();
//            //column.Item().Element(ComposeAmountInWords);
//            //column.Item().Element(ComposePreparedBy);
//            //column.Item().Element(ComposePreparedByLabel);
//        });
//    }

//    void ComposeBodyHeader(IContainer container)
//    {
//        string reportingPeriod = ReportParameter.Start.Date == ReportParameter.End.Date
//            ? $"{ReportParameter.Start:MMM dd, yyy}"
//            : $"{ReportParameter.Start:MMM dd, yyy} - {ReportParameter.End:MMM dd, yyyy}";
//        container.Row(row =>
//        {
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Text(text =>
//                {
//                    text.Span("Reporting Period: ").SemiBold();
//                    text.Span(reportingPeriod).Underline();
//                });
//            });
//        });
//    }
//    void ComposeTable(IContainer container)
//    {
//        container.Table(table =>
//        {
//            table.ColumnsDefinition(columns =>
//            {
//                columns.ConstantColumn(25);
//                columns.ConstantColumn(60);
//                columns.RelativeColumn(2);
//                columns.RelativeColumn(3);
//                columns.RelativeColumn(1);
//            });

//            table.Header(header =>
//            {
//                header.Cell().Element(CellStyle).Padding(5).Text("#");
//                header.Cell().Element(CellStyle).Padding(5).Text("Order No.");
//                header.Cell().Element(CellStyle).Padding(5).Text("Reference");
//                header.Cell().Element(CellStyle).Padding(5).Text("Reason of Payment");
//                header.Cell().Element(CellStyle).Padding(5).AlignRight().Text("Amount");
//                static IContainer CellStyle(IContainer container)
//                {
//                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2);
//                }
//            });

//            for (var i = 0; i < PaymentOrders.Length; i++)
//            {
//                var paymentOrder = PaymentOrders[i];
//                table.Cell().Element(CellStyle).Text($"{i + 1}");
//                table.Cell().Element(CellStyle).Text($"{paymentOrder.PaymentOrderId:D7}");
//                table.Cell().Element(CellStyle).Text(paymentOrder.PaymentReference);
//                table.Cell().Element(CellStyle).Text(paymentOrder.PaymentOrderTypeDescription);
//                table.Cell().Element(CellStyle).AlignRight().Text($"{paymentOrder.Amount:N2}");

//                static IContainer CellStyle(IContainer container)
//                {
//                    return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
//                }
//            }

//        });
//    }
//    void ComposeAmountInWords(IContainer container)
//    {
//        var totalAmount = PaymentOrders.Sum(p => p.Amount);
//        var amount = (int)totalAmount;
//        var cents = (int)((totalAmount - Math.Truncate(totalAmount)) * 100);

//        container.Row(row =>
//        {

//            row.AutoItem().Column(column =>
//            {
//                column.Item().Padding(5).Text(text =>
//                {
//                    text.Span("Amount in Words: ").SemiBold();
//                });

//            });
//            row.RelativeItem().Column(column =>
//            {
//                column.Item().Background(Colors.Grey.Lighten3).Padding(5).Text($"{amount.ToWords(false)} birr and {cents.ToWords(false)} cents");
//            });

//        });
//    }
//    //void ComposePreparedBy(IContainer container)
//    //{

//    //	container.Row(row =>
//    //	{
//    //		row.RelativeItem().Column(column =>
//    //		{
//    //		});
//    //		row.RelativeItem().PaddingTop(10).BorderBottom(1).BorderColor(Colors.Black).Column(column =>
//    //		{
//    //			column.Item().Padding(5).Text($"{Model.CreatedBy}");
//    //		});
//    //	});
//    //}
//    //void ComposePreparedByLabel(IContainer container)
//    //{
//    //	container.Row(row =>
//    //	{
//    //		row.RelativeItem().Column(column =>
//    //		{
//    //		});
//    //		row.RelativeItem().Column(column =>
//    //		{
//    //			column.Item().Text("Prepared by (Name and Signature)");
//    //		});
//    //	});
//    //}
//}
