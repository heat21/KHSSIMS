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
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Domain.Models.Settings;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Repositories.LMS.Examination.Schedule;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/report/exam")]
    [ApiController]
    public class ByGenderExamReportController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IPracticalExamService _examPracticalService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ILicenseLevelService _licenseLevelService;
        private readonly ITrainingCenterService _trainingCenterService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleService _applicantExamScheduleService;
        private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;
        private readonly IUserService _userService;

        public ByGenderExamReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            ILicenseLevelService licenseLevelService,
            IExamScheduleService examScheduleService,
            IApplicantExamScheduleService applicantExamScheduleService,
            IApplicantExamScheduleRepository applicantExamScheduleRepository,
            IUserService userService
            )
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _licenseLevelService = licenseLevelService;
            _examScheduleService = examScheduleService;
            _applicantExamScheduleService = applicantExamScheduleService;
            _applicantExamScheduleRepository = applicantExamScheduleRepository;
            _userService = userService;
        }

        [HttpPost("gender")]
        [ProducesResponseType(typeof(List<ByGenderReportDto>), 200)]
        public async Task<IActionResult> Post([FromBody] GenderParam dto)
        {
            List<ByGenderReportDto> list = new List<ByGenderReportDto>();
            List<int> maleApplicants;
            List<int> femaleApplicants;

            // Determine male and female applicants based on LicenseTypeId filter
            if (dto.LicenseTypeId.HasValue && dto.LicenseTypeId != 0)
            {
                var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId.Value);
                maleApplicants = applicants.Where(x => x.Gender == Gender.Male).Select(x => x.ApplicantId).ToList();
                femaleApplicants = applicants.Where(x => x.Gender == Gender.Female).Select(x => x.ApplicantId).ToList();
            }
            else
            {
                var allApplicantsWithGender = await _applicantExamScheduleRepository.GetSchedulesWithGender();
                maleApplicants = allApplicantsWithGender.Where(x => x.Gender == Gender.Male).Select(x => x.ApplicantId).ToList();
                femaleApplicants = allApplicantsWithGender.Where(x => x.Gender == Gender.Female).Select(x => x.ApplicantId).ToList();
            }

            bool processTheory = !dto.ExamType.HasValue || dto.ExamType == ExamType.Theory;
            bool processPractical = !dto.ExamType.HasValue || dto.ExamType == ExamType.Practical;

            List<ExamDto> theoryExams = new List<ExamDto>();
            List<PracticalExamDto> practicalExams = new List<PracticalExamDto>();

            // Process Theory exams
            if (processTheory)
            {
                var exams = dto.DateFrom.HasValue && dto.DateTo.HasValue
                    ? await _examService.GetExamByDateRange(dto.DateFrom.Value, dto.DateTo.Value)
                    : await _examService.GetAllExams();

                if (dto.ExamPlaceId.HasValue && dto.ExamPlaceId != 0)
                {
                    var schedules = await _examScheduleService.GetByExamPlaceId(dto.ExamPlaceId.Value);
                    var sIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(sIds);
                    var apIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => apIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                if (dto.ExamShiftId.HasValue && dto.ExamShiftId != 0)
                {
                    var schedules = await _examScheduleService.GetByShiftId(dto.ExamShiftId.Value);
                    var sIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(sIds);
                    var apIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => apIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }

                theoryExams = exams;
            }

            // Process Practical exams
            if (processPractical)
            {
                var exams = dto.DateFrom.HasValue && dto.DateTo.HasValue
                    ? await _examPracticalService.GetExamByDateRange(dto.DateFrom.Value, dto.DateTo.Value)
                    : await _examPracticalService.GetAllExams();

                if (dto.ExamPlaceId.HasValue && dto.ExamPlaceId != 0)
                {
                    exams = exams.Where(e => e.ExamPlaceId == dto.ExamPlaceId.Value).ToList();
                }

                practicalExams = exams;
            }

            // Calculate combined counts
            int passMale = theoryExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass) +
                           practicalExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass);
            int passFemale = theoryExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass) +
                             practicalExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Pass);
            int passTotal = theoryExams.Count(e => e.ExamStatus == ExamStatus.Pass) + practicalExams.Count(e => e.ExamStatus == ExamStatus.Pass);

            int failMale = theoryExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail) +
                           practicalExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail);
            int failFemale = theoryExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail) +
                             practicalExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail);
            int failTotal = theoryExams.Count(e => e.ExamStatus == ExamStatus.Fail) + practicalExams.Count(e => e.ExamStatus == ExamStatus.Fail);

            int notTakenMale = theoryExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New) +
                               practicalExams.Count(e => maleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New);
            int notTakenFemale = theoryExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New) +
                                 practicalExams.Count(e => femaleApplicants.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.New);
            int notTakenTotal = theoryExams.Count(e => e.ExamStatus == ExamStatus.New) + practicalExams.Count(e => e.ExamStatus == ExamStatus.New);

            int totalMale = theoryExams.Count(e => maleApplicants.Contains(e.ApplicantId)) + practicalExams.Count(e => maleApplicants.Contains(e.ApplicantId));
            int totalFemale = theoryExams.Count(e => femaleApplicants.Contains(e.ApplicantId)) + practicalExams.Count(e => femaleApplicants.Contains(e.ApplicantId));
            int totalTotal = theoryExams.Count + practicalExams.Count;

            list.Add(new ByGenderReportDto { Result = "Pass", Male = passMale, Female = passFemale, Total = passTotal });
            list.Add(new ByGenderReportDto { Result = "Fail", Male = failMale, Female = failFemale, Total = failTotal });
            list.Add(new ByGenderReportDto { Result = "Not taken", Male = notTakenMale, Female = notTakenFemale, Total = notTakenTotal });
            list.Add(new ByGenderReportDto { Result = "Total", Male = totalMale, Female = totalFemale, Total = totalTotal });

            return Ok(list);
        }
    }
}