using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.Settings;
using DAV.Domain.Models.LMS.Examination;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.LMS;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using AutoMapper;
using DAV.Domain.Common.UnitOfWork;
using DAV.Infrastructure.Utility;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-transfer")]
    [ApiController]
    public class LicenseTransferController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IZoneService _zoneService;
        private readonly IWeredaService _weredaService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private readonly IPracticalExamService _practicalExamService;
        private readonly ILicenseService _licenseService;
        private readonly IAdditionalLicenseService _additionalLicenseService;
        private readonly IApplicantAdditionalLicenseService _applicantAdditionalLicenseService;
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LicenseTransferController(
            IApplicantService applicantService,
            IExamService examService,
            ICountryService countryService,
            IRegionService regionService,
            IZoneService zoneService,
            IWeredaService weredaService,
            ILicenseTypeService licenseTypeService,
            ILicenseLevelService licenseLevelService,
            IPracticalExamService practicalExamService,
            IEducationLevelService educationLevelService,
            ILicenseService licenseService,
            IAdditionalLicenseService additionalLicenseService,
            IApplicantAdditionalLicenseService applicantAdditionalLicenseService,
            IUserService userService, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _applicantService = applicantService;
            _examService = examService;
            _countryService = countryService;
            _regionService = regionService;
            _zoneService = zoneService;
            _weredaService = weredaService;
            _licenseTypeService = licenseTypeService;
            _licenseLevelService = licenseLevelService;
            _practicalExamService = practicalExamService;
            _licenseService = licenseService;
            _additionalLicenseService = additionalLicenseService;
            _userService = userService;
            _applicantAdditionalLicenseService = applicantAdditionalLicenseService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TransferLicenseDto), 200)]
        public async Task<IActionResult> GetAll(int id)
        {
            // Fetch the latest practical exam for the applicant
            var latestPracticalExam = await _practicalExamService.GetLastByApplicantiId(id);
            if (latestPracticalExam == null)
            {
                return NotFound("No passed practical exams found for the applicant.");
            }

            var applicant = await _applicantService.GetById(latestPracticalExam.ApplicantId);
            if (applicant == null || applicant.Data == null)
            {
                return BadRequest("Applicant not found");
            }

            var exam = await _examService.GetPassExamByLicenseTypeId(latestPracticalExam.ApplicantId, latestPracticalExam.LicenseTypeId);
            if (exam == null || exam.Data == null)
            {
                return BadRequest("Applicant has not passed the Theoretical Exam.");
            }

            var license = await _licenseService.GetByApplicantId(latestPracticalExam.ApplicantId);

            if (license.Data != null)
            {
                // Check if the license type is already associated with the applicant
                if (latestPracticalExam.LicenseTypeId != license.Data.LicenseTypeId)
                {
                    var additional = await _additionalLicenseService.GetByLicenseAndLicenseTypeId(license.Data.LicenseId, latestPracticalExam.LicenseTypeId);

                    if (additional.Data == null)
                    {
                        DateTime newIssueDate = DateTime.Now;
                        DateTime newExpireDate = DateTime.Now;

                        newIssueDate = exam.Data.ExamDate > latestPracticalExam.ExamDate ? exam.Data.ExamDate : latestPracticalExam.ExamDate;
                        newExpireDate = newIssueDate.AddYears(2);

                        DateTime expireDate = newExpireDate > license.Data.ExpirationDate ? newExpireDate : (DateTime)license.Data.ExpirationDate;

                        // Fetch all license types
                        var allLicenseTypes = await _licenseTypeService.GetList();

                        // Get the main license type
                        var mainLicenseType = allLicenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == license.Data.LicenseTypeId);

                        // Get the additional license type
                        var additionalLicenseType = allLicenseTypes.FirstOrDefault(lt => lt.LicenseTypeId == latestPracticalExam.LicenseTypeId);

                        // Combine license types
                        var licenseTypesList = new List<string> { mainLicenseType.Name };
                        if (!string.IsNullOrEmpty(license.Data.LicenseTypes))
                        {
                            licenseTypesList.AddRange(license.Data.LicenseTypes.Split(','));
                        }
                        licenseTypesList.Add(additionalLicenseType.Name);

                        var licenseTypeNames = string.Join(",", licenseTypesList.Distinct());

                        // Update the license with the new license types
                        var record = new LicenseDto
                        {
                            LicenseId = license.Data.LicenseId,
                            ApplicantId = license.Data.ApplicantId,
                            FirstName = $"{license.Data.FirstName} {license.Data.MiddleName} {license.Data.LastName}",
                            FirstNameEnglish = $"{license.Data.FirstNameEnglish} {license.Data.MiddleNameEnglish} {license.Data.LastNameEnglish}",
                            PhoneNumber = license.Data.PhoneNumber,
                            HouseNumber = license.Data.HouseNumber,
                            Gender = license.Data.Gender,
                            Nationality = license.Data.Nationality,
                            Region = license.Data.Region,
                            Zone = license.Data.Zone,
                            Wereda = license.Data.Wereda,
                            KebeleName = license.Data.KebeleName,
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
                            LicenseTypes = licenseTypeNames // Add the combined license types to the DTO
                        };

                        var updateResponse = await _licenseService.Edit(record);

                        // Create the additional license record
                        var additionalLicense = new AdditionalLicenseDto
                        {
                            LicenseId = license.Data.LicenseId,
                            LicenseTypeId = latestPracticalExam.LicenseTypeId,
                        };
                        var additionalLicenseResponse = await _additionalLicenseService.Create(additionalLicense);

                        if (updateResponse.IsSuccess && additionalLicenseResponse.IsSuccess)
                        {
                            var transferLicenseRecord = new TransferLicenseDto
                            {
                                ApplicantId = license.Data.ApplicantId ?? 0,
                                FullNameLocal = $"{license.Data.FirstName} {license.Data.MiddleName} {license.Data.LastName}",
                                FullNameEnglish = $"{license.Data.FirstNameEnglish} {license.Data.MiddleNameEnglish} {license.Data.LastNameEnglish}",
                                PhoneNumber = license.Data.PhoneNumber,
                                HouseNumber = license.Data.HouseNumber,
                                Gender = license.Data.Gender,
                                Nationality = license?.Data?.Nationality,
                                Region = license?.Data?.Region,
                                Zone = license?.Data?.Zone,
                                Wereda = license?.Data?.Wereda,
                                Kebele = license.Data?.KebeleName,
                                ProfileImage = license.Data?.Photo,
                                IssueDate = license.Data.IssueDate,
                                ExpirDate = expireDate,
                                IssueDay = license.Data.IssueDay,
                                IssueMonth = license.Data.IssueMonth,
                                IssueYear = license.Data.IssueYear,
                                ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expireDate.Day, expireDate.Month, expireDate.Year),
                                ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expireDate.Day, expireDate.Month, expireDate.Year),
                                ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expireDate.Day, expireDate.Month, expireDate.Year),
                                Year = license.Data.BirthYear,
                                Month = license.Data.BirthMonth,
                                Date = license.Data.BirthDay,
                                LicenseNumber = license.Data.LicenseNumber,
                                LicenseTypes = licenseTypeNames // Add the combined license types to the DTO
                            };

                            return Ok(transferLicenseRecord);
                        }
                        else
                        {
                            return BadRequest("Failed to transfer license.");
                        }
                    }
                    else
                    {
                        return BadRequest("Applicant already has this license type as additional license.");
                    }
                }
                else
                {
                    return BadRequest("Applicant already has this license type as main license.");
                }
            }
            else
            {
                // Create a new license if it doesn't exist
                DateTime issueDate = DateTime.Now;
                DateTime expireDate = DateTime.Now;

                issueDate = exam.Data.ExamDate > latestPracticalExam.ExamDate ? exam.Data.ExamDate : latestPracticalExam.ExamDate;
                expireDate = issueDate.AddYears(2);

                var country = await _countryService.GetById(applicant.Data.CountryId);
                var region = await _regionService.GetById(applicant.Data.RegionId);
                var zone = await _zoneService.GetById(applicant.Data.ZoneId);
                var wereda = await _weredaService.GetById(applicant.Data.WeredaId);
                var licenseLevel = await _licenseLevelService.GetById(applicant.Data.LicenseLevelId);
                var licenseType = await _licenseTypeService.GetById(latestPracticalExam.LicenseTypeId);

                var recordCreate = new LicenseDto
                {
                    ApplicantId = applicant.Data.ApplicantId,
                    FullNameLocal = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
                    FullNameEnglish = $"{applicant.Data.FirstNameEnglish} {applicant.Data.MiddleNameEnglish} {applicant.Data.LastNameEnglish}",
                    PhoneNumber = applicant.Data.PhoneNumber,
                    HouseNumber = applicant.Data.HouseNumber,
                    Gender = applicant.Data.Gender,
                    Nationality = country?.Data?.NationalityLocalLanguageDescription,
                    Region = region?.Data?.LocalLanguageDescription,
                    Zone = zone?.Data?.LocalLanguageDescription,
                    Wereda = wereda?.Data?.LocalLanguageDescription,
                    KebeleName = applicant.Data.KebeleName,
                    LicenseTypeId = applicant.Data.LicenseTypeId,
                    LicenseLevelId = applicant.Data.LicenseLevelId,
                    Photo = applicant.Data.ApplicantPhoto,
                    IssueDate = issueDate,
                    ExpirationDate = expireDate,
                    Email = applicant.Data.Email,
                    FirstName = applicant.Data.FirstName,
                    FirstNameEnglish = applicant.Data.FirstNameEnglish,
                    MiddleName = applicant.Data.MiddleName,
                    MiddleNameEnglish = applicant.Data.MiddleNameEnglish,
                    LastName = applicant.Data.LastName,
                    LastNameEnglish = applicant.Data.MiddleNameEnglish,
                    IssueDay = XAPI.EthiopicDateTime.GetEthiopicDay(issueDate.Day, issueDate.Month, issueDate.Year),
                    IssueMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(issueDate.Day, issueDate.Month, issueDate.Year),
                    IssueYear = XAPI.EthiopicDateTime.GetEthiopicYear(issueDate.Day, issueDate.Month, issueDate.Year),
                    ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expireDate.Day, expireDate.Month, expireDate.Year),
                    ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expireDate.Day, expireDate.Month, expireDate.Year),
                    ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expireDate.Day, expireDate.Month, expireDate.Year),
                    BirthDate = applicant.Data.BirthDate,
                    BirthDay = applicant.Data.Year,
                    BirthMonth = applicant.Data.Month,
                    BirthYear = applicant.Data.Year,
                    CreatedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now,
                    CountryId = applicant.Data.CountryId,
                    RegionId = applicant.Data.RegionId,
                    ZoneId = applicant.Data.ZoneId,
                    WeredaId = applicant.Data.WeredaId,
                    TrainingCenterId = applicant.Data.TrainingCenterId,
                    PracticalExamDate = latestPracticalExam.ExamDate,
                    ThoreticalExamDate = exam.Data.ExamDate,
                    LicenseNumber = "NA",
                    SupplierPlace = "NA",
                   // LicenseTypes = mainLicenseType  // Add the main license type
                };

                var createResponse = await _licenseService.Create(recordCreate);

                if (createResponse.IsSuccess)
                {
                    var transferLicenseRecord = new TransferLicenseDto
                    {
                        ApplicantId = applicant.Data.ApplicantId,
                        FullNameLocal = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
                        FullNameEnglish = $"{applicant.Data.FirstNameEnglish} {applicant.Data.MiddleNameEnglish} {applicant.Data.LastNameEnglish}",
                        PhoneNumber = applicant.Data.PhoneNumber,
                        HouseNumber = applicant.Data.HouseNumber,
                        Gender = applicant.Data.Gender,
                        Nationality = country?.Data?.NationalityLocalLanguageDescription,
                        Region = region?.Data?.LocalLanguageDescription,
                        Zone = zone?.Data?.LocalLanguageDescription,
                        Wereda = wereda?.Data?.LocalLanguageDescription,
                        Kebele = applicant.Data.KebeleName,
                        LicenseLevel = licenseLevel?.Data?.Name,
                        LicenseType = licenseType?.Data?.Name,
                        ProfileImage = applicant.Data.ApplicantPhoto,
                        IssueDate = issueDate,
                        ExpirDate = expireDate,
                        IssueDay = XAPI.EthiopicDateTime.GetEthiopicDay(issueDate.Day, issueDate.Month, issueDate.Year),
                        IssueMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(issueDate.Day, issueDate.Month, issueDate.Year),
                        IssueYear = XAPI.EthiopicDateTime.GetEthiopicYear(issueDate.Day, issueDate.Month, issueDate.Year),
                        ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expireDate.Day, expireDate.Month, expireDate.Year),
                        ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expireDate.Day, expireDate.Month, expireDate.Year),
                        ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expireDate.Day, expireDate.Month, expireDate.Year),
                        Year = applicant.Data.Year,
                        Month = applicant.Data.Month,
                        Date = applicant.Data.Date,
                        LicenseNumber = "NA",
                       // LicenseTypes = licenseType // Add the main license type
                    };

                    return Ok(transferLicenseRecord);
                }
                else
                {
                    return BadRequest("Failed to transfer license.");
                }
            }
        }
    }
}