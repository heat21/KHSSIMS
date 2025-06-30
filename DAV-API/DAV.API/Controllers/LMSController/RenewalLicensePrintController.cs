using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Domain.Models.LMS.Examination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.Settings;
using Autofac.Builder;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using Microsoft.Extensions.Logging;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-renewal-print")]
    [ApiController]
    public class RenewalLicensePrintController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IZoneService _zoneService;
        private readonly IWeredaService _weredaService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private readonly ILicenseService _licenseService;
        private readonly ILicenseRenewalService _licenseRenewalService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IPracticalExamService _practicalExamService;
        private readonly IEducationLevelService _educationLevelService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IUserService _userService;
        private readonly ILogger<RenewalLicensePrintController> _logger;

        public RenewalLicensePrintController(
            IApplicantService applicantService,
            IExamService examService,
            ICountryService countryService,
            IRegionService regionService,
            IZoneService zoneService,
            IWeredaService weredaService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            IPracticalExamService practicalExamService,
            IEducationLevelService educationLevelService,
            ILicenseLevelService licenseLevelService,
            ILicenseService licenseService,
            ILicenseRenewalService licenseRenewalService,
            IExamScheduleService examScheduleService,
            IUserService userService,
            ILogger<RenewalLicensePrintController> logger)
        {
            _applicantService = applicantService;
            _examService = examService;
            _countryService = countryService;
            _regionService = regionService;
            _zoneService = zoneService;
            _weredaService = weredaService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _practicalExamService = practicalExamService;
            _educationLevelService = educationLevelService;
            _licenseLevelService = licenseLevelService;
            _licenseService = licenseService;
            _licenseRenewalService = licenseRenewalService;
            _examScheduleService = examScheduleService;
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RenewalprintDto), 200)]
        public async Task<IActionResult> GetAll(int id)
        {
            _logger.LogInformation("Starting GetAll method in RenewalLicensePrintController with id: {Id}", id);

            //var applicants = await _applicantService.GetById(id);
            //if (applicants == null || applicants.Data == null)
            //{
            //    _logger.LogWarning("Applicant not found for id: {Id}", id);
            //    return NotFound("Applicant not found.");
            //}


           
            var licenseRenewal = await _licenseRenewalService.GetById(id);
            if (licenseRenewal == null || licenseRenewal.Data == null)
            {
                _logger.LogWarning("License Renewal not found for id: {Id}", id);
                return NotFound("License Renewal not found.");
            }
            //var license = await _licenseService.GetById(license.LicenseId);
            

            var license = await _licenseService.GetById(id);
            if (license == null || license.Data == null)
            {
                _logger.LogWarning("License not found for id: {Id}", id);
                return BadRequest("License not found.");
            }
           // var r = await _regionService.GetById(licenseDto.RegionId);
            if (license == null || license.Data == null)
            {
                _logger.LogWarning("License not found for id: {Id}", id);
                return BadRequest("License not found.");
            }
            // var license = await _licenseService.GetById(licenseRenewal.LicenseId);

            _logger.LogInformation("Successfully fetched License and Applicant data for id: {Id}", id);
           // var licenseType = await _licenseTypeService.GetById(licenseRenewal.LicenseId);
            var country = await _countryService.GetById(license.Data.CountryId);
            var region = await _regionService.GetById(license.Data.RegionId);
            var zone = await _zoneService.GetById(license.Data.ZoneId);
            var wereda = await _weredaService.GetById(license.Data.WeredaId);
           // var licenseLevel = await _licenseLevelService.GetById(license.Data.LicenseLevelId);
            var licenseType = await _licenseTypeService.GetById(license.Data.LicenseTypeId);

            _logger.LogInformation("Successfully fetched all related data for id: {Id}", id);

            RenewalprintDto record = new()
            {
                FulNameLocal = $"{license.Data.FirstName} {license.Data.MiddleName} {license.Data.LastName}",
                FullNameEnglish = $"{license.Data.FirstNameEnglish} {license.Data.MiddleNameEnglish} {license.Data.LastNameEnglish}",
                LicenseNumber = licenseRenewal.Data.LicenseId,
                Kebele = license.Data.KebeleName ?? "",
                Gender = license.Data.Gender,
                LicenseId = license.Data.LicenseId,
                Photo = license.Data.Photo ?? "",
                PhoneNumber = license.Data.PhoneNumber ?? "",
                Region = region?.Data?.LocalLanguageDescription ?? "",
                Nationality = country?.Data?.NationalityLocalLanguageDescription ?? "",
                Zone = zone?.Data?.LocalLanguageDescription ?? "",
                Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
              //  LicenseLevel = licenseLevel?.Data?.Name ?? "",
                LicenseType = licenseType?.Data?.Name ?? "",
                IssueDay = license.Data?.IssueDay ?? 0,
                IssueMonth = license.Data?.IssueMonth ?? 0,
                IssueYear = license.Data?.IssueYear ?? 0, 
                RenewalDay = licenseRenewal.Data?.RenewalDay ?? 0,
                RenewalMonth = licenseRenewal.Data?.RenewalMonth ?? 0,
                RenewalYear = licenseRenewal.Data?.RenewalYear?? 0,
                ExpirationDay = licenseRenewal.Data?.RenewalUpToDay ?? 0,
                ExpirationMonth = licenseRenewal.Data?.RenewalUpToMonth ?? 0,
                ExpirationYear = licenseRenewal.Data?.RenewalUpToYear ?? 0,
                BirthDay = license.Data?.BirthDay ?? 0,
                BirthMonth = license.Data?.BirthMonth ?? 0,
                BirthYear = license.Data?.BirthYear ?? 0
            };

            _logger.LogInformation("Successfully created RenewalPrintDto for id: {Id}", id);
            return Ok(record);
        }
    }
}
