using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using Microsoft.AspNetCore.StaticFiles;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-renewal")]
    [ApiController]
    public class LicenseRenewalController : BaseController
    {
        private readonly ILicenseRenewalService _LicenseRenewalService;
        private readonly ILicenseService _LicenseService;
        private readonly IApplicantDocumentService _ApplicantDocumentService;
        private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger

        public LicenseRenewalController(ILicenseRenewalService LicenseRenewalService, IApplicantDocumentService applicantDocumentService, ILicenseService licenseService,
            ILogger<ApplicantDocumentController> logger)
        {
            SetUserClaims();
            _LicenseRenewalService = LicenseRenewalService;
            _LicenseService = licenseService;
            _ApplicantDocumentService = applicantDocumentService ?? throw new ArgumentNullException(nameof(applicantDocumentService));
            _logger = logger;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseRenewalDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _LicenseRenewalService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<LicenseRenewalDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _LicenseRenewalService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseRenewalDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _LicenseRenewalService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseRenewalDto), 200)]
        public async Task<IActionResult> Post([FromBody] LicenseRenewalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var license = await _LicenseService.GetById(dto.LicenseId);
                if (license == null)
                {
                    return BadRequest("License not found");
                }

                // Check if the ExpirationDate is null
                if (license.Data.ExpirationDate == null)
                {
                    return BadRequest("License expiration date is missing.");
                }

                // Calculate the years since the last renewal
                var yearsSinceLastRenewal = (DateTime.Today - license.Data.ExpirationDate.Value).TotalDays / 365.25;

                // Set IsInjuncted based on expiration
                if (yearsSinceLastRenewal > 1)
                {
                    license.Data.IsInjuncted = true; // Set to true if expired for more than 1 year
                }
                else
                {
                    license.Data.IsInjuncted = false; // Set to false otherwise
                }

                // Check 60 days for renewal
                if (dto.Reason == RenewalReason.Expired)
                {
                    var currentDate = DateTime.Today;
                    var daysRemaining = (license.Data.ExpirationDate.Value - currentDate).TotalDays;

                    // Allow renewal only if the license has 60 or fewer days remaining
                    if (daysRemaining > 60)
                    {
                        return BadRequest(new { message = "License is not allowed to be renewed as it has more than 60 remaining days." });
                    }
                }

                // Create the renewal
                var response = await _LicenseRenewalService.Create(dto);

                if (response.IsSuccess && dto.Reason == RenewalReason.Expired)
                {
                    DateTime expireDate = license.Data.ExpirationDate.Value;

                    // Add 4 years to the expiration date
                    expireDate = expireDate.AddYears(4);

                    var record = new LicenseDto
                    {
                        LicenseId = license.Data.LicenseId,
                        ApplicantId = license.Data.ApplicantId,
                        FirstName = license.Data.FirstName,
                        FirstNameEnglish = license.Data.FirstNameEnglish,
                        PhoneNumber = license.Data.PhoneNumber,
                        HouseNumber = license.Data.HouseNumber,
                        Gender = license.Data.Gender,
                        Nationality = license.Data.Nationality,
                        Region = license.Data.Region,
                        Zone = license.Data.Zone,
                        Wereda = license.Data.Wereda,
                        KebeleName = license.Data.KebeleName,
                        OldLicenseNumber = license.Data.OldLicenseNumber,
                        LicenseTypeId = license.Data.LicenseTypeId,
                        LicenseLevelId = license.Data.LicenseLevelId,
                        Photo = license.Data.Photo,
                        IssueDate = license.Data.IssueDate,
                        ExpirationDate = expireDate,
                        BirthDate = license.Data.BirthDate,
                        Email = license.Data.Email,
                        MiddleName = license.Data.MiddleName,
                        MiddleNameEnglish = license.Data.MiddleNameEnglish,
                        LastName = license.Data.LastName,
                        LastNameEnglish = license.Data.MiddleNameEnglish,
                        BirthDay = license.Data.BirthDay,
                        BirthMonth = license.Data.BirthMonth,
                        BirthYear = license.Data.BirthYear,
                        VerifiedByFullName = license.Data.VerifiedByFullName,
                        CountryId = license.Data.CountryId,
                        RegionId = license.Data.RegionId,
                        ZoneId = license.Data.ZoneId,
                        WeredaId = license.Data.WeredaId,
                        KebeleId = license.Data.KebeleId,
                        IssueDay = license.Data.IssueDay,
                        IssueMonth = license.Data.IssueMonth,
                        IssueYear = license.Data.IssueYear,
                        ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expireDate.Day, expireDate.Month, expireDate.Year),
                        ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expireDate.Day, expireDate.Month, expireDate.Year),
                        ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expireDate.Day, expireDate.Month, expireDate.Year),
                        SupplierPlace = license.Data.SupplierPlace,
                        LicenseNumber = license.Data.LicenseNumber,
                        PaymentOrderId = license.Data.PaymentOrderId,
                        RegistrationType = RegistrationType.NewLicense,
                        IsActive = license.Data.IsActive,
                        TrainingCenter = license.Data.TrainingCenter,
                        TheoreticalResult = license.Data.TheoreticalResult,
                        PracticalResult = license.Data.PracticalResult,
                        PaymentAmount = license.Data.PaymentAmount,
                        PaymentDate = license.Data.PaymentDate,
                        TrainingCenterId = license.Data.TrainingCenterId,
                        PracticalExamDate = license.Data.PracticalExamDate,
                        ThoreticalExamDate = license.Data.ThoreticalExamDate,
                        CreatedBy = license.Data.CreatedBy,
                        CreatedDate = license.Data.CreatedDate,
                        ModifiedBy = User.Identity.Name,
                        ModifiedDate = DateTime.Now,
                        LastGivenDate = license.Data.LastGivenDate,
                        LastGivenDay = license.Data.LastGivenDay,
                        LastGivenMonth = license.Data.LastGivenMonth,
                        LastGivenYear = license.Data.LastGivenYear,
                        LastRenewalDate = license.Data.LastRenewalDate,
                        LastRenewalDay = license.Data.LastRenewalDay,
                        LastRenewalMonth = license.Data.LastRenewalMonth,
                        LastRenewalYear = license.Data.LastRenewalYear,
                        ThoreticalExamDay = license.Data.ThoreticalExamDay,
                        ThoreticalExamMonth = license.Data.ThoreticalExamMonth,
                        ThoreticalExamYear = license.Data.ThoreticalExamYear,
                        PaymentDay = license.Data.PaymentDay,
                        PaymentMonth = license.Data.PaymentMonth,
                        PaymentYear = license.Data.PaymentYear,
                        PracticalExamDay = license.Data.PracticalExamDay,
                        PracticalExamMonth = license.Data.PracticalExamMonth,
                        PracticalExamYear = license.Data.PracticalExamYear,
                        IsInjuncted = license.Data.IsInjuncted // Include IsInjuncted in the update
                    };

                    var updateResponse = await _LicenseService.Edit(record);

                    if (!updateResponse.IsSuccess)
                    {
                        return BadRequest(new { message = updateResponse.Message });
                    }
                }

                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseRenewalDto), 200)]
        public async Task<IActionResult> Put([FromBody] LicenseRenewalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _LicenseRenewalService.Edit(dto);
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
                var response = await _LicenseRenewalService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //[HttpPost("photo")]
        //[ProducesResponseType(typeof(ResultMessageDto), 201)]
        //[ProducesResponseType(typeof(LicensePhotoDto), 200)]
        //public async Task<IActionResult> PostPhoto([FromForm] LicensePhotoDto dto)
        //{
        //    if (dto.File == null || dto.File.Size == 0)
        //    {
        //        return BadRequest("No file uploaded.");
        //    }
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    try
        //    {
        //        var rootPath = Directory.GetCurrentDirectory();
        //        var uploadsFolder = Path.Combine(rootPath, $"uploads\\license\\{dto.LicenseRenewalId}");

        //        // Create the uploads folder if it doesn't exist
        //        if (!Directory.Exists(uploadsFolder))
        //        {
        //            Directory.CreateDirectory(uploadsFolder);
        //        }

        //        // Construct the file path
        //        var filePath = Path.Combine(uploadsFolder, dto.File.Name);

        //        // Save the uploaded file to the specified path
        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await dto.File.OpenReadStream().CopyToAsync(stream);
        //        }

        //        // Update the DTO with file details
        //        var getresponse = await _LicenseRenewalService.GetById(dto.LicenseRenewalId);
        //        LicenseDto licenseDto = getresponse.Data;
        //        licenseDto.Photo = filePath;
        //        var editresponse = await _LicenseRenewalService.Edit(licenseDto);
        //        return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);

        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception using ILogger
        //        _logger.LogError(ex, "Error uploading file: {Message}", ex.Message);

        //        // Handle exceptions and return appropriate error response
        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
        //    }
        //}

        //private string GetContentType(string fileName)
        //{
        //    var provider = new FileExtensionContentTypeProvider();
        //    if (!provider.TryGetContentType(fileName, out var contentType))
        //    {
        //        contentType = "application/octet-stream";
        //    }
        //    return contentType;
        //}

    }
}
