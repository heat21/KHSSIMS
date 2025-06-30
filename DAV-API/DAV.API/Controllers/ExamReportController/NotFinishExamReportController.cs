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
using DAV.Application.Common;
using DAV.Application.Dtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class NotFinishExamReportController : ControllerBase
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
        private readonly IUserService _userService;

        public NotFinishExamReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
           IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            ILicenseLevelService licenseLevelService,
            IExamScheduleService examScheduleService,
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
            _userService = userService;
        }
        [HttpPost("not-finish")]
        [ProducesResponseType(typeof(List<ExamNotFinshedReportDto>), 200)]
        public async Task<IActionResult> Post([FromBody] NotFinishParam dto)
        {
            List<ExamNotFinshedReportDto> list = new();

            // Retrieve license types
            var licenseTypes = await _licenseTypeService.GetList();

            // Retrieve exams by date range
            var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
            var practicalExams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

            foreach (var licenseType in licenseTypes)
            {
                // Get applicants for the current license type
                var applicants = await _applicantService.GetByLicenseTypeId(licenseType.LicenseTypeId);
                var applicantIds = applicants.Select(x => x.ApplicantId).ToList();

                // Filter not-finished theory and practical exams for these applicants
                var licenseTypeExams = exams.Where(e => applicantIds.Contains(e.ApplicantId))
                                            .Where(x => x.ExamStatus == ExamStatus.New)
                                            .ToList();

                var licenseTypePracticalExams = practicalExams.Where(e => applicantIds.Contains(e.ApplicantId))
                                                              .Where(x => x.ExamStatus == ExamStatus.New)
                                                              .ToList();

                // Create a report entry for this license type
                var record = new ExamNotFinshedReportDto
                {
                    LicenseType = licenseType.Name,
                    DetailDtos = new List<ExamNoFinshedDetailDto>()
                };

                // Add theory count
                var theory = new ExamNoFinshedDetailDto
                {
                    ExamType = ExamType.Theory.ToString(),
                    Total = licenseTypeExams.Count // Count of not-finished theory exams
                };
                record.DetailDtos.Add(theory);

                // Add practical count
                var practical = new ExamNoFinshedDetailDto
                {
                    ExamType = ExamType.Practical.ToString(),
                    Total = licenseTypePracticalExams.Count // Count of not-finished practical exams
                };
                record.DetailDtos.Add(practical);

                // Add the record to the report list
                list.Add(record);
            }

            return Ok(list);
        }
    }
    }



