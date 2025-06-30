using DAV.API.Controllers.Settings;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.LMSServices;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSServices.ExaminationService;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.Settings;
using DAV.Client.Models.LMS.ApplicantRegistration;
using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.ReadModel;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-print")]
    [ApiController]
    public class LicensePrintControllerController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly ILicenseService _licenseService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IZoneService _zoneService;
        private readonly IWeredaService _weredaService;
        private readonly IAdditionalLicenseService _additionalLicenseService;
        private readonly IApplicantAdditionalLicenseService _applicantadditionalLicenseService;
        private readonly IPracticalExamService _practicalExamService;
        private readonly IPaymentOrderService _paymentOrderService;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly ILetterHeaderService _letterHeaderService;
        private readonly ILicensePrintLogService _licensePrintLogService;
        private readonly IUserService _userService;
        private string? headerPhotoUrl = null;
        private string? backgroundPhotoUrl = null;
        private string? background2PhotoUrl = null;

        public LicensePrintControllerController(
            IApplicantService applicantService,
            IExamService examService,
            ILicenseService licenseService,
            ILicenseTypeService licenseTypeService,
            ILicenseLevelService licenseLevelService,
            ICountryService countryService,
            IRegionService regionService,
            IZoneService zoneService,
            IWeredaService weredaService,
            IAdditionalLicenseService additionalLicenseService,
            IApplicantAdditionalLicenseService applicantadditionalLicenseService,
            IPracticalExamService practicalExamService,
            ITrainingCenterService trainingCenterService,
            IPaymentOrderService paymentOrderService,
            IWebHostEnvironment hostEnvironment,
            ILicensePrintLogService licensePrintLogService,
            ILetterHeaderService letterHeaderService,
            IUserService userService)
        {
            _applicantService = applicantService;
            _examService = examService;
            _licenseService = licenseService;
            _licenseTypeService = licenseTypeService;
            _licenseLevelService = licenseLevelService;
            _countryService = countryService;
            _regionService = regionService;
            _zoneService = zoneService;
            _weredaService = weredaService;
            _additionalLicenseService = additionalLicenseService;
            _applicantadditionalLicenseService = applicantadditionalLicenseService;
            _practicalExamService = practicalExamService;
            _paymentOrderService = paymentOrderService;
            _hostEnvironment = hostEnvironment;
            _trainingCenterService = trainingCenterService;
            headerPhotoUrl = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "uploads", "templates", "Driving-License-Header.png");
            backgroundPhotoUrl = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "uploads", "templates", "wavy-bg.jpg");
            background2PhotoUrl = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "uploads", "templates", "transparent-layer.png");
            _letterHeaderService = letterHeaderService;
            _licensePrintLogService = licensePrintLogService;
            _userService = userService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LicensePrintDto), 200)]
        public async Task<IActionResult> GetAll(int id)
        {
            try
            {
                var response = await _licenseService.GetById(id);
                if (response?.Data == null)
                {
                    return BadRequest("License not found.");
                }

                // Check if payment has been made
                if (response.Data.PaymentOrderId == null || response.Data.PaymentOrderId == 0)
                {
                    int paymentOrderId = 0;
                    var paymentResponse = await _paymentOrderService.GetListByCategoryAndSourceId(PaymentCategory.License, id);
                    var paidList = paymentResponse?.Where(p => p.IsPaid).OrderBy(x => x.PaymentOrderId);

                    foreach (var item in paidList)
                    {
                        var appSched = await _licenseService.GetByPaymentId(item.PaymentOrderId);
                        if (appSched?.Data == null)
                        {
                            paymentOrderId = item.PaymentOrderId;
                            break;
                        }
                    }

                    if (paymentOrderId == 0)
                    {
                        return BadRequest("Applicant has not paid for the license.");
                    }
                    else
                    {
                        var license = response.Data;
                        license.PaymentOrderId = paymentOrderId;
                        await _licenseService.Edit(license);
                    }
                }

                var licenseDto = response.Data;
                if (licenseDto.ApplicantId != null)
                {
                    var practicalResponse = await _practicalExamService.GetPassByApplicantId((int)licenseDto.ApplicantId);
                    var theoreticalResponse = await _examService.GetById((int)licenseDto.ApplicantId);

                    if (practicalResponse?.Data?.ExamDate != null && theoreticalResponse?.Data?.ExamDate != null)
                    {
                        // Compare the practical and theoretical exam dates
                        var recentExamDate = practicalResponse.Data.ExamDate > theoreticalResponse.Data.ExamDate
                            ? practicalResponse.Data.ExamDate
                            : theoreticalResponse.Data.ExamDate;

                        // Assign the issue date from the most recent exam
                        if (recentExamDate == practicalResponse.Data.ExamDate)
                        {
                            licenseDto.IssueDay = practicalResponse.Data.ExamDay;
                            licenseDto.IssueMonth = practicalResponse.Data.ExamMonth;
                            licenseDto.IssueYear = practicalResponse.Data.ExamYear;
                        }
                        else
                        {
                            licenseDto.IssueDate = theoreticalResponse.Data.ExamDate;

                        }

                        var practicalexamDate = XAPI.EthiopicDateTime.GetGregorianDate(practicalResponse.Data.ExamDay, practicalResponse.Data.ExamMonth, practicalResponse.Data.ExamYear);
                        var expirationDate = recentExamDate.AddYears(2);

                        licenseDto.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                        licenseDto.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                        licenseDto.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                    }

                    var applicantAdditionalLicenses = await _applicantadditionalLicenseService.GetAllByLicenseTypeId(licenseDto.ApplicantId ?? 0);
                    var practicalExamApplicant = await _practicalExamService.GetLastByApplicantiId(licenseDto.ApplicantId ?? 0);

                    if (practicalExamApplicant != null)
                    {
                        foreach (var applicantAdditionalLicense in applicantAdditionalLicenses)
                        {
                            var additionalLicenseType = await _licenseTypeService.GetById(applicantAdditionalLicense.LicenseTypeId);
                            if (additionalLicenseType != null &&
                                applicantAdditionalLicense.ApplicantId == practicalExamApplicant.ApplicantId &&
                                applicantAdditionalLicense.LicenseTypeId == practicalExamApplicant.LicenseTypeId)
                            {
                                if (practicalExamApplicant.LicenseTypeId != null)
                                {
                                    licenseDto.ExpirationDay = practicalResponse.Data.ExamDay;
                                    licenseDto.ExpirationMonth = practicalResponse.Data.ExamMonth;
                                    licenseDto.ExpirationYear = practicalResponse.Data.ExamYear;

                                    var practicalexamDate = XAPI.EthiopicDateTime.GetGregorianDate(practicalExamApplicant.ExamDay, practicalExamApplicant.ExamMonth, practicalExamApplicant.ExamYear);
                                    var expirationDate = practicalexamDate.AddYears(2);

                                    licenseDto.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                                    licenseDto.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                                    licenseDto.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expirationDate.Day, expirationDate.Month, expirationDate.Year);
                                }
                            }
                        }
                    }

                    var allTypes = await _licenseTypeService.GetList();
                    var allApplicantTypes = await _practicalExamService.GetList();
                    var country = await _countryService.GetById(licenseDto.CountryId);
                    var applicantadditionalLicensetst = await _applicantadditionalLicenseService.GetById(licenseDto.LicenseTypeId);
                    var region = await _regionService.GetById(licenseDto.RegionId);
                    var zone = await _zoneService.GetById(licenseDto.ZoneId);
                    var wereda = await _weredaService.GetById(licenseDto.WeredaId);
                    var licenseType = await _licenseTypeService.GetById(licenseDto.LicenseTypeId);
                    var licenseLevel = await _licenseLevelService.GetById(licenseDto.LicenseLevelId ?? -1);
                    var applicant = licenseDto.ApplicantId.HasValue
                        ? await _applicantService.GetById(licenseDto.ApplicantId.Value)
                        : null;

                    var photoToDisplay = applicant?.Data?.ApplicantPhoto ?? licenseDto.Photo;
                    var additionalLicenses = await _additionalLicenseService.GetAllByLicenseId(licenseDto.LicenseId);
                    var otherTypes = additionalLicenses
                        .Select(item => allTypes.FirstOrDefault(t => t.LicenseTypeId == item.LicenseTypeId)?.Name)
                        .Where(name => name != null)
                        .ToList();

                    //var applicantadditionalLicense1 = await _applicantadditionalLicenseService.GetAllByLicenseTypeId(applicantadditionalLicensetst?.Data?.ApplicantId ?? 0);
                    //               var otherAppLicenseTypes = applicantadditionalLicense1
                    //                   .Select(item => allTypes.FirstOrDefault(t => t.LicenseTypeId == item.LicenseTypeId)?.Name)
                    //                   .Where(name => name != null)
                    //                   .ToList();
                    var record = new LicensePrintDto
                    {
                        ApplicantId = licenseDto?.ApplicantId,
                        LicenseId = licenseDto.LicenseId,
                        FullNameLocal = $"{licenseDto.FirstName} {licenseDto.MiddleName} {licenseDto.LastName}",
                        FullNameEnglish = $"{licenseDto.FirstNameEnglish} {licenseDto.MiddleNameEnglish} {licenseDto.LastNameEnglish}",
                        PhoneNumber = licenseDto.PhoneNumber,
                        Email = licenseDto.Email,
                        HouseNumber = licenseDto.HouseNumber,
                        KebeleName = licenseDto.KebeleName,
                        Gender = licenseDto.Gender,
                        Country = country?.Data?.NationalityLocalLanguageDescription ?? "",
                        Region = region?.Data?.LocalLanguageDescription ?? "",
                        Zone = zone?.Data?.LocalLanguageDescription ?? "",
                        Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
                        OrginalLicenseType = licenseType?.Data?.Name ?? "",
                        LicenseLevel = licenseLevel?.Data?.Name ?? "",
                        IssueDay = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenDay ?? 0 : licenseDto.IssueDay,
                        IssueMonth = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenMonth ?? 0 : licenseDto.IssueMonth,
                        IssueYear = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenYear ?? 0 : licenseDto.IssueYear,
                        ExpirationDay = licenseDto.ExpirationDay,
                        ExpirationMonth = licenseDto.ExpirationMonth,
                        ExpirationYear = licenseDto.ExpirationYear,
                        BirthDay = licenseDto.BirthDay,
                        BirthMonth = licenseDto.BirthMonth,
                        BirthYear = licenseDto.BirthYear,
                        ApplicantPhoto = photoToDisplay,
                    };

                    if (otherTypes.Any())
                    {
                        record.OrginalLicenseType += $" {string.Join(' ', otherTypes)}";
                    }
                    //if (otherAppLicenseTypes.Any())
                    //{
                    //	record.ApplicantAdditionalLiceseType += $" {string.Join(' ', applicantadditionalLicense1)}";
                    //}

                    return Ok(record);
                }

                return NotFound("Applicant not found for the given LicenseId.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("hard-paper-dual/{id}")]
        public async Task<IActionResult> GetLicensePrintDualLanguage(int id, bool isPrintMode, string? userName)
        {
            var response = await _licenseService.GetById(id);
            var letterHeader = (await _letterHeaderService.GetList()).FirstOrDefault();
            string? signatureUrl = null;
            if (response.Data == null)
            {
                return BadRequest("License not found.");
            }
            // Check if payment has been made
            if (response.Data.PaymentOrderId == null || response.Data.PaymentOrderId == 0)
            {
                int paymentOrderId = 0;
                var paymentResponse = await _paymentOrderService.GetListByCategoryAndSourceId(PaymentCategory.License, id);
                var paidList = paymentResponse.Where(p => p.IsPaid).OrderBy(x => x.PaymentOrderId);

                foreach (var item in paidList)
                {
                    var appSched = await _licenseService.GetByPaymentId(item.PaymentOrderId);
                    if (appSched.Data == null)
                    {
                        paymentOrderId = item.PaymentOrderId;
                        break;
                    }
                }

                if (paymentOrderId == 0)
                {
                    return BadRequest("Applicant has not paid for the license.");
                }
                else
                {
                    var license = response.Data;
                    license.PaymentOrderId = paymentOrderId;
                    await _licenseService.Edit(license);
                }
            }
            // Continue with license information retrieval
            var licenseDto = response.Data;
            var applicant = licenseDto.ApplicantId.HasValue
                ? (await _applicantService.GetById(licenseDto.ApplicantId.Value))?.Data
                : null;
            string? bloodType = applicant?.Blood switch
            {
                Applicant.BloodType.A_Positive => "A+",
                Applicant.BloodType.A_Negative => "A-",
                Applicant.BloodType.B_Positive => "B+",
                Applicant.BloodType.B_Negative => "B-",
                Applicant.BloodType.AB_Positive => "AB+",
                Applicant.BloodType.AB_Negative => "AB-",
                Applicant.BloodType.O_Positive => "O+",
                Applicant.BloodType.O_Negative => "O-",
                _ => string.Empty
            };

            if (licenseDto.Photo is not null)
            {
                var rootPath = _hostEnvironment.ContentRootPath;
                string fullPhotoUrl = System.IO.Path.Combine(rootPath, licenseDto.Photo);
                licenseDto.Photo = fullPhotoUrl;
            }
            if (letterHeader?.ManagerSignature is not null)
            {
                var rootPath = _hostEnvironment.ContentRootPath;
                string fullPhotoUrl = System.IO.Path.Combine(rootPath, "uploads", "signature", letterHeader.ManagerSignature);
                signatureUrl = fullPhotoUrl;
            }
            if (licenseDto.ApplicantId != null)
            {
                var trainingCenterId = (await _applicantService.GetById(licenseDto.ApplicantId.Value))?.Data?.TrainingCenterId;
                if (trainingCenterId is not null)
                {
                    var trainingCenter = (await _trainingCenterService.GetById(trainingCenterId.Value))?.Data;
                    licenseDto.TrainingCenter = $"{trainingCenter?.BrandName}/{trainingCenter?.TradeName}";
                }
                //var practicalResponse = await _practicalExamService.GetPassByApplicantId((int)licenseDto.ApplicantId);
                //if (practicalResponse.Data != null)
                //{
                //	licenseDto.IssueDay = practicalResponse.Data.ExamDay;
                //	licenseDto.IssueMonth = practicalResponse.Data.ExamMonth;
                //	licenseDto.IssueYear = practicalResponse.Data.ExamYear;

                //	var expire = XAPI.EthiopicDateTime.GetGregorianDate(licenseDto.IssueDay, licenseDto.IssueMonth, licenseDto.IssueYear);

                //	expire = expire.AddYears(2);
                //	licenseDto.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expire.Day, expire.Month, expire.Year);
                //	licenseDto.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expire.Day, expire.Month, expire.Year);
                //	licenseDto.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expire.Day, expire.Month, expire.Year);
                //}
                if (licenseDto.ExpirationDate == null)
                {
                    licenseDto.ExpirationDate = XAPI.EthiopicDateTime.GetGregorianDate(licenseDto.ExpirationDay, licenseDto.ExpirationMonth, licenseDto.ExpirationYear);
                }
            }


            var allTypes = await _licenseTypeService.GetList();
            var country = await _countryService.GetById(licenseDto.CountryId);
            var region = await _regionService.GetById(licenseDto.RegionId);
            var zone = await _zoneService.GetById(licenseDto.ZoneId);
            var wereda = await _weredaService.GetById(licenseDto.WeredaId);
            var licenseType = await _licenseTypeService.GetById(licenseDto.LicenseTypeId);
            var licenseLevel = await _licenseLevelService.GetById(licenseDto.LicenseLevelId ?? -1);

            // Handle photo display

            var photoToDisplay = applicant?.ApplicantPhoto ?? licenseDto.Photo;

            // Compile additional license types if available
            var additionalLicenses = await _additionalLicenseService.GetAllByLicenseId(licenseDto.LicenseId);
            var otherTypes = additionalLicenses
                .Select(item => allTypes.FirstOrDefault(t => t.LicenseTypeId == item.LicenseTypeId)?.Name)
                .Where(name => name != null)
                .ToList();

            var record = new LicensePrintDto
            {
                ApplicantId = licenseDto?.ApplicantId,
                LicenseId = licenseDto.LicenseId,
                FullNameLocal = $"{licenseDto.FirstName} {licenseDto.MiddleName} {licenseDto.LastName}",
                FullNameEnglish = $"{licenseDto.FirstNameEnglish} {licenseDto.MiddleNameEnglish} {licenseDto.LastNameEnglish}",
                PhoneNumber = licenseDto.PhoneNumber,
                Email = licenseDto.Email,
                HouseNumber = licenseDto.HouseNumber,
                KebeleName = licenseDto.KebeleName,
                Gender = licenseDto.Gender,
                Country = country?.Data?.NationalityLocalLanguageDescription ?? "",
                Region = region?.Data?.LocalLanguageDescription ?? "",
                Zone = zone?.Data?.LocalLanguageDescription ?? "",
                Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
                OrginalLicenseType = licenseType?.Data?.Name ?? "",
                LicenseLevel = licenseLevel?.Data?.Name ?? "",
                IssueDate = licenseDto.IssueDate,
                IssueDay = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenDay ?? 0 : licenseDto.IssueDay,
                IssueMonth = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenMonth ?? 0 : licenseDto.IssueMonth,
                IssueYear = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenYear ?? 0 : licenseDto.IssueYear,
                //// Conditionally set the issue date fields
                //ExpirationDay = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto. ?? 0 : licenseDto.ExpirationDay,
                //ExpirationMonth = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenMonth ?? 0 : licenseDto.ExpirationMonth,
                //ExpirationYear = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenYear ?? 0 : licenseDto.ExpirationYear,

                ExpirationDay = licenseDto.ExpirationDay,
                ExpirationMonth = licenseDto.ExpirationMonth,
                ExpirationYear = licenseDto.ExpirationYear,
                ExpirationDate = licenseDto.ExpirationDate,

                BirthDate = licenseDto.BirthDate,
                BirthDay = licenseDto.BirthDay,
                BirthMonth = licenseDto.BirthMonth,
                BirthYear = licenseDto.BirthYear,
                Photo = licenseDto.Photo,
                LicenseHeaderPhotoUrl = headerPhotoUrl,
                LicenseBackgroundPhotoUrl = backgroundPhotoUrl,
                LicenseBackground2PhotoUrl = background2PhotoUrl,
                TrainingCenter = licenseDto.TrainingCenter,
                ApplicantPhoto = photoToDisplay,
                OldLicenseNumber = licenseDto.OldLicenseNumber,
                BloodType = bloodType,
                ManagerSignature = signatureUrl,

                //IsTemporary = !licenseDto.IsTransfered.GetValueOrDefault()
                //IsTemporary = licenseDto.RegistrationType == RegistrationType.NewLicense
                IsTemporary = (licenseDto.ExpirationYear - licenseDto.IssueYear) == 2
            };

            if (otherTypes.Any())
            {
                record.OrginalLicenseType += $" {string.Join(' ', otherTypes)}";
            }
            if (isPrintMode && userName is null)
            {
                return NotFound();
            }
            if (isPrintMode && userName is not null)
            {
                var user = await _userService.GetByUserName(userName);
                record.IssuerFullName = $"{user?.FirstName} {user?.MiddleName} {user?.LastName}";
                var guid = Guid.NewGuid();
                var printLog = new LicensePrintLogDto
                {
                    LicenseId = licenseDto.LicenseId,
                    PrintableLicenseType = PrintableLicenseType.New,
                    LicensePrintLogId = guid,
                    NormalizedLicensePrintLogId = guid.ToString().ToUpper(),
                    PrintedBy = userName,
                    PrintedOn = DateTime.Now
                };
                var result = await _licensePrintLogService.Create(printLog);
                if (result.IsSuccess)
                {
                    var document = new LicensePrintDocument(record, isPrintMode, printLog);
                    var pdfBytes = document.GeneratePdf();
                    return File(pdfBytes, "application/pdf", "license-print.pdf");
                }
                return NotFound();
            }
            else
            {
                var document = new LicensePrintDocument(record, isPrintMode);
                var pdfBytes = document.GeneratePdf();
                return File(pdfBytes, "application/pdf", "license-print.pdf");
            }
        }

        #region one language printable
        //[HttpGet("hard-paper-one/{id}")]
        //public async Task<IActionResult> GetLicensePrintOneLanguage(int id)
        //{
        //	var response = await _licenseService.GetById(id);
        //	if (response.Data == null)
        //	{
        //		return BadRequest("License not found.");
        //	}

        //	if (response.Data.PaymentOrderId == null || response.Data.PaymentOrderId == 0)
        //	{
        //		int paymentOrderId = 0;
        //		var paymentResponse = await _paymentOrderService.GetListByCategoryAndSourceId(PaymentCategory.License, id);
        //		var paidList = paymentResponse.Where(p => p.IsPaid).OrderBy(x => x.PaymentOrderId);

        //		foreach (var item in paidList)
        //		{
        //			var appSched = await _licenseService.GetByPaymentId(item.PaymentOrderId);
        //			if (appSched.Data == null)
        //			{
        //				paymentOrderId = item.PaymentOrderId;
        //				break;
        //			}
        //		}

        //		if (paymentOrderId == 0)
        //		{
        //			return BadRequest("Applicant has not paid for the license.");
        //		}
        //		else
        //		{
        //			var license = response.Data;
        //			license.PaymentOrderId = paymentOrderId;
        //			await _licenseService.Edit(license);
        //		}
        //	}

        //	var licenseDto = response.Data;
        //	if (licenseDto.Photo is not null)
        //	{
        //		var rootPath = _hostEnvironment.ContentRootPath;
        //		string fullPhotoUrl = System.IO.Path.Combine(rootPath, licenseDto.Photo);
        //		licenseDto.Photo = fullPhotoUrl;
        //	}
        //	if (licenseDto.ApplicantId != null)
        //	{
        //		var trainingCenterId = (await _applicantService.GetById(licenseDto.ApplicantId.Value))?.Data?.TrainingCenterId;
        //		if (trainingCenterId is not null)
        //		{
        //			licenseDto.TrainingCenter = (await _trainingCenterService.GetById(trainingCenterId.Value))?.Data?.BrandName;
        //		}
        //		var practicalResponse = await _practicalExamService.GetPassByApplicantId((int)licenseDto.ApplicantId);
        //		if (practicalResponse.Data != null)
        //		{
        //			licenseDto.IssueDay = practicalResponse.Data.ExamDay;
        //			licenseDto.IssueMonth = practicalResponse.Data.ExamMonth;
        //			licenseDto.IssueYear = practicalResponse.Data.ExamYear;

        //			var expire = XAPI.EthiopicDateTime.GetGregorianDate(licenseDto.IssueDay, licenseDto.IssueMonth, licenseDto.IssueYear);

        //			expire = expire.AddYears(2);
        //			licenseDto.ExpirationDay = XAPI.EthiopicDateTime.GetEthiopicDay(expire.Day, expire.Month, expire.Year);
        //			licenseDto.ExpirationMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(expire.Day, expire.Month, expire.Year);
        //			licenseDto.ExpirationYear = XAPI.EthiopicDateTime.GetEthiopicYear(expire.Day, expire.Month, expire.Year);
        //		}
        //	}


        //	var allTypes = await _licenseTypeService.GetList();
        //	var country = await _countryService.GetById(licenseDto.CountryId);
        //	var region = await _regionService.GetById(licenseDto.RegionId);
        //	var zone = await _zoneService.GetById(licenseDto.ZoneId);
        //	var wereda = await _weredaService.GetById(licenseDto.WeredaId);
        //	var licenseType = await _licenseTypeService.GetById(licenseDto.LicenseTypeId);
        //	var licenseLevel = await _licenseLevelService.GetById(licenseDto.LicenseLevelId ?? -1);

        //	// Handle photo display
        //	var applicant = licenseDto.ApplicantId.HasValue
        //		? await _applicantService.GetById(licenseDto.ApplicantId.Value)
        //		: null;
        //	var photoToDisplay = applicant?.Data?.ApplicantPhoto ?? licenseDto.Photo;

        //	// Compile additional license types if available
        //	var additionalLicenses = await _additionalLicenseService.GetAllByLicenseId(licenseDto.LicenseId);
        //	var otherTypes = additionalLicenses
        //		.Select(item => allTypes.FirstOrDefault(t => t.LicenseTypeId == item.LicenseTypeId)?.Name)
        //		.Where(name => name != null)
        //		.ToList();

        //	var record = new LicensePrintDto
        //	{
        //		ApplicantId = licenseDto?.ApplicantId,
        //		LicenseId = licenseDto.LicenseId,
        //		FullNameLocal = $"{licenseDto.FirstName} {licenseDto.MiddleName} {licenseDto.LastName}",
        //		FullNameEnglish = $"{licenseDto.FirstNameEnglish} {licenseDto.MiddleNameEnglish} {licenseDto.LastNameEnglish}",
        //		PhoneNumber = licenseDto.PhoneNumber,
        //		Email = licenseDto.Email,
        //		HouseNumber = licenseDto.HouseNumber,
        //		KebeleName = licenseDto.KebeleName,
        //		Gender = licenseDto.Gender,
        //		Country = country?.Data?.NationalityLocalLanguageDescription ?? "",
        //		Region = region?.Data?.LocalLanguageDescription ?? "",
        //		Zone = zone?.Data?.LocalLanguageDescription ?? "",
        //		Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
        //		OrginalLicenseType = licenseType?.Data?.Name ?? "",
        //		LicenseLevel = licenseLevel?.Data?.Name ?? "",
        //		IssueDay = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenDay ?? 0 : licenseDto.IssueDay,
        //		IssueMonth = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenMonth ?? 0 : licenseDto.IssueMonth,
        //		IssueYear = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenYear ?? 0 : licenseDto.IssueYear,
        //		//// Conditionally set the issue date fields
        //		//ExpirationDay = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto. ?? 0 : licenseDto.ExpirationDay,
        //		//ExpirationMonth = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenMonth ?? 0 : licenseDto.ExpirationMonth,
        //		//ExpirationYear = (licenseDto.RegistrationType == RegistrationType.TransferLicense) ? licenseDto.LastGivenYear ?? 0 : licenseDto.ExpirationYear,

        //		ExpirationDay = licenseDto.ExpirationDay,
        //		ExpirationMonth = licenseDto.ExpirationMonth,
        //		ExpirationYear = licenseDto.ExpirationYear,

        //		BirthDay = licenseDto.BirthDay,
        //		BirthMonth = licenseDto.BirthMonth,
        //		BirthYear = licenseDto.BirthYear,
        //		Photo = licenseDto.Photo,
        //		LicenseHeaderPhotoUrl = headerPhotoUrl,
        //		TrainingCenter = licenseDto.TrainingCenter,
        //		ApplicantPhoto = photoToDisplay  // Use the selected photo
        //	};

        //	if (otherTypes.Any())
        //	{
        //		record.OrginalLicenseType += $" {string.Join(' ', otherTypes)}";
        //	}

        //	var document = new LicensePrintMonoLanguageDocument(record);

        //	var pdfBytes = document.GeneratePdf();
        //	return File(pdfBytes, "application/pdf", "license-print.pdf");
        //}
        #endregion
    }
    public class LicensePrintDocument : IDocument
    {
        public LicensePrintDto License { get; }
        public LicensePrintLogDto? LicensePrintLog { get; }
        //public LetterHeadReadModel LetterHeaderModel { get; }
        public bool IsPrintMode { get; }
        public LicensePrintDocument(LicensePrintDto license, bool isPrintMode = false, LicensePrintLogDto? licensePrintLog = null)
        {
            License = license;
            IsPrintMode = isPrintMode;
            LicensePrintLog = licensePrintLog;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {

            var style = TextStyle.Default.FontSize(7);
            container
                .Page(page =>
                {
                    page.DefaultTextStyle(style);
                    page.Size(width: 8.5f, height: 5.5f, unit: Unit.Centimetre);

                    if (File.Exists(License.LicenseBackgroundPhotoUrl))
                    {
                        page.Background()
                           .ExtendHorizontal()
                           .ExtendVertical()
                           .Image(Image.FromFile(License.LicenseBackgroundPhotoUrl!)).FitArea();
                    }

                    //page.Margin(1, Unit.Millimetre);
                    //page.Content().Element(ComposeContent);
                    page.Content().Layers(layers =>
                    {
                        layers.PrimaryLayer().Element(ComposeContent);
                        if (File.Exists(License.LicenseBackground2PhotoUrl))
                        {
                            layers.Layer()
                                .AlignMiddle()
                                .AlignCenter()
                                .Image(Image.FromFile(License.LicenseBackground2PhotoUrl!)).FitArea();
                        }
                    });
                    if (License.IsTemporary)
                    {
                        page.Foreground()
                            .ShowOnce()
                            .ExtendHorizontal()
                            .ExtendVertical()
                            .AlignCenter()
                            .AlignBottom()
                            .PaddingBottom(1.25f, Unit.Centimetre)
                            .Container().Element(cn =>
                            {
                                cn.Column(cl =>
                                {
                                    cl.Item().Rotate(-30).Text("Temporary").FontSize(14).FontColor(Colors.Red.Medium);
                                });
                            });
                    }
                });
        }

        void ComposeContent(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(12).SemiBold();
            container.Column(column =>
            {
                column.Item().PaddingHorizontal(2).PaddingTop(2).Element(ComposeHeader);
                column.Item().PaddingHorizontal(2).Element(ComposeLicenseNoContainer);
                column.Item().PaddingHorizontal(2).Element(ComposeTable);
                column.Item().PaddingHorizontal(2).Element(ComposeAddressContainer);
                column.Item().PageBreak();
                if (IsPrintMode)
                {
                    // rotate for back and front page print
                    column.Item().Extend().AlignBottom().RotateLeft().RotateLeft().Element(ComposeBackPage);
                }
                else
                {
                    column.Item().Element(ComposeBackPage);
                }
            });

        }
        void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    if (File.Exists(License.LicenseHeaderPhotoUrl))
                    {
                        column.Item().Height(1, Unit.Centimetre).Image($"{License.LicenseHeaderPhotoUrl}").FitWidth();
                    }
                    else
                    {
                        column.Item().Height(1, Unit.Centimetre).Background(Colors.Blue.Medium).Placeholder("");
                    }
                });
                //row.ConstantItem(100).Height(50).Placeholder();
            });

        }

        void ComposeLicenseNoContainer(IContainer container)
        {
            container.Row(row =>
            {
                row.AutoItem().Element(BorderBottomElementStyle).Column(column =>
                {
                    column.Spacing(2);
                    column.Item().Text(text =>
                    {
                        text.Span($"ትግራይ");
                        text.Span($" መቐለ ዞን");
                        text.Span($" Tigray");
                        text.Span($" Mekelle Zone");
                    });
                });
                row.RelativeItem().Column(column =>
                {
                    column.Spacing(2);
                    column.Item().AlignRight().Text(text =>
                        {
                            text.Span("የመንጃ ፈቃድ ቁ/License No: ").SemiBold();
                            text.Span($"D{License.LicenseId:D6}").Underline();
                        });
                });
            });
        }
        void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(2.2f, Unit.Centimetre);
                    columns.RelativeColumn();
                });
                //table.Cell().Height(2.2f, Unit.Centimetre).Background(Colors.Grey.Lighten2);
                table.Cell().Element(ComposeLeftPanel);
                table.Cell().Element(ComposeMainInformation);

            });
        }
        static IContainer BorderBottomElementStyle(IContainer container)
        {
            return container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(1);
        }
        static IContainer BorderTopElementStyle(IContainer container)
        {
            return container.BorderTop(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(1);
        }
        void ComposeLeftPanel(IContainer container)
        {
            //if (License.Photo is not null)
            //{
            //	FileInfo fileInfo = new FileInfo(License.Photo!);

            //	byte[] data = new byte[fileInfo.Length];

            //	using (FileStream fs = fileInfo.OpenRead())
            //	{
            //		fs.Read(data, 0, data.Length);
            //	}
            //}
            container.Column(column =>
            {
                column.Spacing(0);
                if (License.Photo is not null && File.Exists(License.Photo))
                {
                    column.Item().Element(BorderTopElementStyle).Height(2.2f, Unit.Centimetre).Width(2.2f, Unit.Centimetre).Image($"{License.Photo}");
                }
                else
                {
                    column.Item().Height(2.2f, Unit.Centimetre).Placeholder();
                }
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(35);
                        columns.RelativeColumn();
                    });
                    table.Cell().Column(innerColumn =>
                    {
                        innerColumn.Item().Row(row =>
                        {
                            row.RelativeItem().Text("የደም ዓይነት");
                        });
                        innerColumn.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Blood Type");
                        });
                    });
                    table.Cell().Column(innerColumn =>
                    {
                        innerColumn.Item().AlignCenter().PaddingTop(3).Text($"{License.BloodType}").SemiBold().FontSize(10).FontColor(Colors.Red.Lighten1);
                    });
                });
            });
        }
        void ComposeMainInformation(IContainer container)
        {
            var genderShort = License.Gender == Domain.Models.Settings.Gender.Male
                ? "ወ"
                : "ሴ";
            var genderShortEng = License.Gender == Domain.Models.Settings.Gender.Male
                ? "M"
                : "F";
            container.Column(column =>
            {
                column.Spacing(0.1f);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);
                        columns.RelativeColumn();
                    });

                    table.Cell().Text("ስም");
                    table.Cell().Element(BorderBottomElementStyle).AlignLeft().Text($"{License.FullNameLocal}").FontSize(8).SemiBold();
                    table.Cell().Text("Name");
                    table.Cell().Element(BorderBottomElementStyle).AlignLeft().Text($"{License.FullNameEnglish}").FontSize(8).Bold();
                    table.Cell().Text("ስልክ/Tel");
                    table.Cell().Element(BorderBottomElementStyle).AlignLeft().Text($"{License.PhoneNumber}").Bold();

                });
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });
                    table.Cell().Table(innerTable =>
                    {
                        innerTable.ColumnsDefinition(innerColumns =>
                        {
                            innerColumns.ConstantColumn(35);
                            //innerColumns.RelativeColumn();
                            innerColumns.RelativeColumn();
                        });
                        innerTable.Cell().Text("የልደት ቀን");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.BirthDay}/{License.BirthMonth}/{License.BirthYear}").Bold();
                        innerTable.Cell().Text("ዜግነት");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.Country}").Bold();
                        innerTable.Cell().Text("ፆታ");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{genderShort}").Bold();
                        innerTable.Cell().Text("የተሰጠበት");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.IssueDay}/{License.IssueMonth}/{License.IssueYear}").Bold();
                        innerTable.Cell().Text("የሚያበቃበት");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.ExpirationDay}/{License.ExpirationMonth}/{License.ExpirationYear}").Bold();

                    });
                    table.Cell().Table(innerTable =>
                    {
                        innerTable.ColumnsDefinition(innerColumns =>
                        {
                            //innerColumns.RelativeColumn();
                            innerColumns.ConstantColumn(35);
                            innerColumns.RelativeColumn();
                        });
                        innerTable.Cell().Text("DoB");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.BirthDate:dd/MM/yyyy}").Bold();
                        innerTable.Cell().Text("Nation.");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.Country}").Bold();
                        innerTable.Cell().Text("Sex");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{genderShortEng}").Bold();
                        innerTable.Cell().Text("Iss. Date");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.IssueDate:dd/MM/yyyy}").Bold();
                        innerTable.Cell().Text("Exp. Date");
                        innerTable.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.ExpirationDate:dd/MM/yyyy}").Bold();
                    });
                });
                column.Item().Row(row =>
                {
                    row.AutoItem().Text("ደረጃ/Grade");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.OrginalLicenseType}").Bold();
                });
                //column.Item().Row(row =>
                //{
                //	row.RelativeItem().Text($"ክልል፡{License.Region}፤ዞን፡{License.Zone}፤ወረዳ፡{License.Wereda}፤ቀበሌ፡{License.KebeleName}");
                //});
                //column.Item().Row(row =>
                //{
                //	row.RelativeItem().Text($"Region:{License.Region},Zone:{License.Zone},Woreda:{License.Wereda},Kebele:{License.KebeleName}");
                //});

            });

        }
        void ComposeAddressContainer(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().AlignCenter().PaddingTop(1).Text($"ክልል፡{License.Region}፤ዞን፡{License.Zone}፤ወረዳ፡{License.Wereda}፤ቀበሌ፡{License.KebeleName}");
                });
            });
        }
        void ComposeBackPage(IContainer container)
        {
            //container.Height(5.5f, Unit.Centimetre);
            container.Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Height(0.3f, Unit.Centimetre);
                    });
                });
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        if (IsPrintMode && LicensePrintLog is not null)
                        {
                            column.Item().Height(1.3f, Unit.Centimetre).Background(Colors.Black)
                            .Text($"{LicensePrintLog!.NormalizedLicensePrintLogId} ").FontColor(Colors.White).AlignRight();
                        }
                        else
                        {
                            column.Item().Height(1.3f, Unit.Centimetre).Background(Colors.Black);
                        }

                    });
                });
                column.Item().PaddingLeft(2).Element(ComposeBackTable);
            });
        }
        void ComposeBackTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.ConstantColumn(2, Unit.Centimetre);
                });
                table.Cell().Element(leftColumn =>
                {
                    //leftColumn.PaddingLeft(2);
                    leftColumn.Column(column =>
                    {
                        bool isValidSignature = File.Exists(License.ManagerSignature);
                        column.Spacing(2);
                        if (isValidSignature)
                        {
                            column.Spacing(1.5f);
                            column.Item().Height(0.1f, Unit.Centimetre);
                        }
                        else
                        {
                            column.Spacing(2);
                            column.Item().Height(0.5f, Unit.Centimetre);
                        }
                        column.Item().AlignCenter().Text("የሰለጠነበት ተቋም/Training Institution");
                        column.Item().AlignCenter().Text($"{License.TrainingCenter}").SemiBold();
                        column.Item().Element(BorderBottomElementStyle);
                        column.Item().AlignCenter().Text("የሰጪ ስም/Issued by");
                        if (isValidSignature)
                        {
                            column.Item().AlignCenter().Width(2, Unit.Centimetre).Height(1, Unit.Centimetre).Image(License.ManagerSignature!);
                        }
                        else
                        {
                            column.Item().AlignCenter().Text($"{License.IssuerFullName}").Bold();
                        }
                        column.Item().Element(BorderBottomElementStyle);

                        if (License.OldLicenseNumber is not null)
                        {
                            column.Item().AlignCenter().Text("የበፊት የመ.ፈ.ቁ./O.L.No");
                            column.Item().AlignCenter().Text($"{License.OldLicenseNumber}").Bold();
                            column.Item().Element(BorderBottomElementStyle);
                        }
                    });

                });
                table.Cell().Element(rightColumn =>
                {
                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"የአሽከርካሪው ስም፡ {License.FullNameLocal}፣ የመንጃ ፈቃድ ቁጥር፡ ትግራይ-መቀለ ዞን-{License.OrginalLicenseType}-{License.LicenseId:D6}", QRCodeGenerator.ECCLevel.L))
                    using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                    {
                        byte[] qrCodeImage = qrCode.GetGraphic(20);

                        rightColumn.Column(column =>
                        {
                            column.Item().Height(0.5f, Unit.Centimetre);
                            //column.Item().Height(2, Unit.Centimetre).Width(2, Unit.Centimetre).Image(qrCodeImage);

                            column.Item().Height(2, Unit.Centimetre).Width(2, Unit.Centimetre).Layers(layer =>
                            {
                                // Bottom layer: QR code
                                layer.PrimaryLayer().Image(qrCodeImage);

                                // Top layer: watermark
                                //layer
                                //    .Layer()
                                //    .AlignCenter()
                                //    .AlignMiddle()
                                //    .Rotate(45)
                                //    .Text("SECURED")
                                //        .FontSize(7)
                                //        .FontColor(Colors.Grey.Lighten3)
                                //        .SemiBold();
                            });
                        });
                    }
                });
            });
        }
    }

    public class LicensePrintMonoLanguageDocument : IDocument
    {
        public LicensePrintDto License { get; }
        public LicensePrintMonoLanguageDocument(LicensePrintDto license)
        {
            License = license;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            var style = TextStyle.Default.FontSize(7);
            container
                .Page(page =>
                {
                    page.DefaultTextStyle(style);
                    page.Size(width: 8.5f, height: 5.5f, unit: Unit.Centimetre);
                    page.Margin(1, Unit.Millimetre);
                    page.Content().Element(ComposeContent);
                });
        }

        void ComposeContent(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(12).SemiBold();
            container.PaddingVertical(0).Column(column =>
            {
                column.Spacing(5);
                column.Item().Element(ComposeHeader);
                column.Item().Element(ComposeLicenseNoContainer);
                column.Item().Element(ComposeTable);

                column.Item().PageBreak();
                column.Item().Element(ComposeBackPage);
            });

        }
        void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    if (File.Exists(License.LicenseHeaderPhotoUrl))
                    {
                        column.Item().Height(1, Unit.Centimetre).Image($"{License.LicenseHeaderPhotoUrl}").FitWidth();
                    }
                    else
                    {
                        column.Item().Height(1, Unit.Centimetre).Background(Colors.Blue.Medium).Placeholder($"");
                    }
                });
            });

        }

        void ComposeLicenseNoContainer(IContainer container)
        {
            container.Row(row =>
            {
                row.Spacing(5);

                row.AutoItem().Column(column =>
                {
                    column.Spacing(5);
                    column.Item().Text(text =>
                    {
                        text.Span($"ክልል: ");
                        text.Span($"{License.Region}").Underline();
                    });
                });
                row.AutoItem().Column(column =>
                {
                    column.Spacing(5);
                    column.Item().Text(text =>
                    {
                        text.Span($"ዞን: ");
                        text.Span($"{License.Zone}").Underline();
                    });
                });
                row.RelativeItem().Column(column =>
                {
                    column.Spacing(2);
                    column.Item().AlignRight().Text(text =>
                        {
                            text.Span("የመንጃ ፈቃድ ቁ/License No: ").SemiBold();
                            text.Span($"{License.LicenseId:D6}").Underline();
                        });
                });
            });
        }
        void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.ConstantColumn(2.2f, Unit.Centimetre);
                });
                table.Cell().Element(ComposeMainInformation);
                table.Cell().Element(ComposeRightPanel);
            });
        }
        static IContainer BorderBottomElementStyle(IContainer container)
        {
            return container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(1);
        }
        void ComposeRightPanel(IContainer container)
        {
            container.Column(column =>
            {
                column.Spacing(5);
                if (License.Photo is not null && File.Exists(License.Photo))
                {
                    column.Item().Height(2.2f, Unit.Centimetre).Width(2.2f, Unit.Centimetre).Image($"{License.Photo}");
                }
                else
                {
                    column.Item().Height(2.2f, Unit.Centimetre).Placeholder();
                }
                //column.Item().Table(table =>
                //{
                //	table.ColumnsDefinition(columns =>
                //	{
                //		columns.ConstantColumn(35);
                //		columns.RelativeColumn();
                //	});
                //	table.Cell().Column(innerColumn =>
                //	{
                //		innerColumn.Item().Row(row =>
                //		{
                //			row.RelativeItem().Text("የደም ዓይነት");
                //		});
                //		innerColumn.Item().Row(row =>
                //		{
                //			row.RelativeItem().Text("Blood Type");
                //		});
                //	});
                //	table.Cell().Column(innerColumn =>
                //	{
                //		innerColumn.Item().AlignCenter().PaddingTop(5).Text($"A+").SemiBold().FontColor(Colors.Red.Lighten1);
                //	});
                //});
            });
        }
        void ComposeMainInformation(IContainer container)
        {
            var genderShort = License.Gender == Domain.Models.Settings.Gender.Male
                ? "ወ"
                : "ሴ";
            container.Column(column =>
            {
                column.Spacing(5);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(20);
                        columns.RelativeColumn();
                    });

                    table.Cell().Text("ስም: ");
                    table.Cell().Element(BorderBottomElementStyle).AlignLeft().Text($"{License.FullNameLocal}").SemiBold();
                    //table.Cell().Text("ስልክ");
                    //table.Cell().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.PhoneNumber}");
                });
                column.Item().Row(row =>
                {
                    row.Spacing(2);
                    row.AutoItem().Text("የልደት ቀን: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.BirthDay}/{License.BirthMonth}/{License.BirthYear}");
                    row.AutoItem().Text("ፆታ: ");
                    row.AutoItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{genderShort}");
                    row.AutoItem().Text("ዜግነት: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.Country}");

                });

                column.Item().Row(row =>
                {
                    row.Spacing(2);
                    row.AutoItem().Text("የተሰጠበ ቀን: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.IssueDay}/{License.IssueMonth}/{License.IssueYear}");
                    row.AutoItem().Text("የምያበቃበት ቀን: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.ExpirationDay}/{License.ExpirationMonth}/{License.ExpirationYear}");

                });

                column.Item().Row(row =>
                {
                    row.Spacing(2);
                    row.AutoItem().Text("ክ/ከተማ/ወረዳ: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.Wereda}");
                    row.AutoItem().Text("ቀበሌ: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.KebeleName}");

                });
                column.Item().Row(row =>
                {
                    row.Spacing(2);
                    row.AutoItem().Text("የቤት ቁ: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.HouseNumber}");
                    row.AutoItem().Text("ስልክ: ");
                    row.RelativeItem().Element(BorderBottomElementStyle).AlignCenter().Text($"{License.PhoneNumber}");

                });
                column.Item().Row(row =>
                {
                    row.RelativeItem().AlignCenter().Text($"{License.OrginalLicenseType}").SemiBold();
                });
            });
        }

        void ComposeBackPage(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Height(0.5f, Unit.Centimetre);
                    });
                });
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Height(1.5f, Unit.Centimetre).Background(Colors.Black);
                    });
                });
                column.Item().Element(ComposeBackTable);
            });
        }
        void ComposeBackTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.ConstantColumn(2, Unit.Centimetre);
                });
                table.Cell().Element(leftColumn =>
                {
                    leftColumn.Column(column =>
                    {
                        column.Spacing(2);
                        column.Item().Height(0.5f, Unit.Centimetre);
                        column.Item().AlignCenter().Text("የሰለጠነበት ተቋም/Training Institution");
                        column.Item().AlignCenter().Text($"{License.TrainingCenter}").SemiBold();
                        column.Item().Element(BorderBottomElementStyle);
                        column.Item().AlignCenter().Text("የሰጪ ስም");
                        column.Item().AlignCenter().Text("--");
                        column.Item().Element(BorderBottomElementStyle);
                    });

                });
                table.Cell().Element(rightColumn =>
                {
                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"የአሽከርካሪው ስም፡ {License.FullNameLocal}፣ የመንጃ ፈቃድ ቁጥር፡ {License.Region}-{License.OrginalLicenseType}-{License.LicenseId:D6}", QRCodeGenerator.ECCLevel.Q))
                    using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                    {
                        byte[] qrCodeImage = qrCode.GetGraphic(20);

                        rightColumn.Column(column =>
                        {
                            column.Item().Height(0.5f, Unit.Centimetre);
                            column.Item().Height(2, Unit.Centimetre).Width(2, Unit.Centimetre).Image(qrCodeImage);
                        });
                    }

                });

            });
        }
    }
}
