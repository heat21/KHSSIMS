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
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/exam-score-single")]
    [ApiController]
    public class ExamScoreSingleController : ControllerBase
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
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IPracticalExamService _practicalExamService;
        private readonly IEducationLevelService _educationLevelService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IUserService _userService;

        public ExamScoreSingleController(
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
            IExamScheduleService examScheduleService,
            IUserService userService
            )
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
            _examScheduleService = examScheduleService;
            _userService = userService;
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ExamScoreSingleDto), 200)]

        public async Task<IActionResult> GetAll(int id)
        {
            var applicants = await _applicantService.GetById(id);
            var exams = await _examService.GetLastPassExamById(id);
            var failedExams = await _examService.GetAllFailExamById(id);
            //var examschedule = await _examScheduleService.GetById(id);
          //  var createdBy = await _userService.GetById(id);
            var theoryExam = exams.FirstOrDefault();
            if (theoryExam == null)
            {
                return NotFound("Theory exam not found.");
            }
            var practicalExams = await _practicalExamService.GetLastPassExamById(id);
            var practicalExam = practicalExams.FirstOrDefault();
            if (practicalExam == null)
            {
                return NotFound("Practical exam not found.");
            }
            var educationLevel = await _educationLevelService.GetById(applicants.Data.EducationLevelId);
            //var user = await _userService.GetByUserName(applicant.Data.CreatedBy);
            
            if (educationLevel == null || educationLevel.Data == null)
            {
                return NotFound("License education level not found.");
            }
            var trainingCenter = await _trainingCenterService.GetById(applicants.Data.TrainingCenterId);
            if (trainingCenter == null || trainingCenter.Data == null)
            {
                return NotFound("training center not found.");
            }
            var country = await _countryService.GetById(applicants.Data.CountryId);
            if (country == null || country.Data == null)
            {
                return NotFound("country not found.");
            }
            var region = await _regionService.GetById(applicants.Data.RegionId);
            if (region == null || region.Data == null)
            {
                return NotFound("region  not found.");
            }
            var zone = await _zoneService.GetById(applicants.Data.ZoneId);
            if (zone == null || zone.Data == null)
            {
                return NotFound("zone  not found.");
            }
            var wereda = await _weredaService.GetById(applicants.Data.WeredaId);
            if (wereda == null || wereda.Data == null)
            {
                return NotFound("wereda not found.");
            }

            var licensLevel = await _licenseLevelService.GetById(applicants.Data.LicenseLevelId);
            if (licensLevel == null || licensLevel.Data == null)
            {
                return NotFound("License level not found.");
            }
            var licenseType = await _licenseTypeService.GetById(theoryExam.LicenseTypeId);
            if (licenseType == null || licenseType.Data == null)
            {
                return NotFound("License Type not found.");
            }
            string practicalExamPlace = "";


            decimal theoryscore = 0;
            decimal practicalscore = 0;

            if (theoryExam != null)
            {
                theoryscore = theoryExam.Score;
            }

            if (practicalExam != null)
            {
                practicalscore = practicalExam.Score;
                var place = await _examPlaceService.GetById(practicalExam.ExamPlaceId);
                practicalExamPlace = place?.Data?.Place ?? "Unknown";
            }
            //var birthDay = applicants.Data.Date; // Assuming this is an integer value (1-30)
            //var birthMonth = applicants.Data.Month; // Assuming this is an integer value (1-13)
            //var birthYear = applicants.Data.Year; // Assuming this is an integer value (Ethiopian year)

            //var currentDate = GetEthiopianCurrentDate(); // Get the current date in the Ethiopian calendar
            //var age = CalculateAge(birthDay, birthMonth, birthYear, currentDate.Day, currentDate.Month, currentDate.Year);

            ExamScoreSingleDto record = new()
            {
                ApplicantId = applicants.Data.ApplicantId,
                FullNameLocal = $"{applicants.Data.FirstName} {applicants.Data.MiddleName} {applicants.Data.LastName}",
                FullNameEnglish = $"{applicants.Data.FirstNameEnglish} {applicants.Data.MiddleNameEnglish} {applicants.Data.LastNameEnglish}",
                PhoneNumber = applicants.Data.PhoneNumber,
                Email = applicants.Data.Email,
                HouseNumber = applicants.Data.HouseNumber,
                KebeleName = applicants.Data.KebeleName,
                Language = applicants.Data.Language,
                Blood = applicants.Data.Blood,
                Gender = applicants.Data.Gender,
                TheoreticalExam = applicants.Data.TheoreticalExam,
                Date = applicants.Data.Date,
                Year = applicants.Data.Year,
                RegistrationDay = applicants.Data.RegistrationDay,
                RegistrationMonth = applicants.Data.RegistrationMonth,
                RegistrationYear = applicants.Data.RegistrationYear,
                TriningTimefromDay = applicants.Data.TriningTimefromDay,
                TriningTimefromMonth = applicants.Data.TriningTimefromMonth,
                TriningTimefromYear = applicants.Data.TriningTimefromYear,
                TriningTimeUpToDay = applicants.Data.TriningTimeUpToDay,
                TriningTimeUpToMonth = applicants.Data.TriningTimeUpToMonth,
                TriningTimeUpToYear = applicants.Data.TriningTimeUpToYear,
                BirthPlace = applicants.Data.BirthPlace,
                HealthCheckUp = applicants.Data.HealthCheckUp,
                   Month = applicants.Data.Month,
                   RegistredFullName = applicants.Data.RegistredFullName ?? "NA",
                  VerifiedByFullName = applicants.Data.ModifiedBy ?? "Na",
                 ThoereticalScore = theoryscore,
                  PracticalScore = practicalscore,
                 TrainingCenter = trainingCenter?.Data?.TradeName ?? "",
                Country = country?.Data?.CountryLocalLanguageDescription ?? "",
                Region = region?.Data?.LocalLanguageDescription ?? "",
                Zone = zone?.Data?.LocalLanguageDescription ?? "",
                Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
                EducationLevel = educationLevel?.Data?.Name ?? "",
                LicenseLevel = licensLevel?.Data?.Name ?? "",
                LicenseType = licenseType?.Data?.Name ?? "",
                PracticalExamPlace = practicalExamPlace,
                VerifiedBy = practicalExam?.VerifiedBy?? "",
                NumberOfFials = practicalExam?.NumberFails ?? 0,
               ThoeryNumberFails = failedExams.Count(),
            // Assuming applicant is a collection of Applicant objects
              //ThoeryNumberFails = applicants?.Count(applicant => applicant.Status == ExamStatus.Fail) ?? 0,

            Age = (int)((DateTime.Today- applicants.Data.BirthDate).TotalDays/365),
                PracticalExamDay = practicalExam?.ExamDay ?? 0,
                PracticalExamMonth = practicalExam?.ExamMonth ?? 0,
                PracticalExamYear = practicalExam?.ExamYear ?? 0,
                VerificationDay = practicalExam?.VerficationDay?? 0,
                VerificationMonth = practicalExam?.VerficationMonth?? 0,
                VerificationYear = practicalExam?.VerficationYear ?? 0,
                ApplicantPhoto = applicants.Data.ApplicantPhoto,
                ExamDay =XAPI.EthiopicDateTime.GetEthiopicDay(theoryExam.ExamDate.Day, theoryExam.ExamDate.Month, theoryExam.ExamDate.Year), //examschedule.Data.ExamDay,
                ExamMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(theoryExam.ExamDate.Day, theoryExam.ExamDate.Month, theoryExam.ExamDate.Year), //examschedule.Data.ExamMonth,
                ExamYear = XAPI.EthiopicDateTime.GetEthiopicYear(theoryExam.ExamDate.Day, theoryExam.ExamDate.Month, theoryExam.ExamDate.Year) //examschedule.Data.ExamYear,
            };



            return Ok(record);
        }
        private DateTime GetEthiopianCurrentDate()
        {
            // Implement logic to get the current date in the Ethiopian calendar
            // This is just a placeholder implementation
            return new DateTime(2016, 10, 1); // Ethiopian date equivalent
        }

        private int CalculateAge(int birthDay, int birthMonth, int birthYear, int currentDay, int currentMonth, int currentYear)
        {
            int age = currentYear - birthYear;

            if (currentMonth < birthMonth || (currentMonth == birthMonth && currentDay < birthDay))
            {
                age--;
            }

            return age;
        }

    }
}



