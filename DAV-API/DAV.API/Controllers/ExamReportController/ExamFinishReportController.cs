using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Domain.Models.LMS.Examination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class ExamFininshReportController : ControllerBase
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

        public ExamFininshReportController(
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

        [HttpPost("finish")]
        [ProducesResponseType(typeof(List<ExamFinshedReportDto>), 200)]
        public async Task<IActionResult> Post([FromBody] FinishParam dto)
        {
            List<ExamFinshedReportDto> list = new();

            // Retrieve exams and license types
            var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
            var practicalExams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
            var licenseTypes = await _licenseTypeService.GetList();

            foreach (var licenseType in licenseTypes)
            {
                // Filter applicants for the current license type
                var applicants = await _applicantService.GetByLicenseTypeId(licenseType.LicenseTypeId);
                var applicantIds = applicants.Select(x => x.ApplicantId).ToList();

                // Filter exams and practical exams for these applicants
                var licenseTypeExams = exams.Where(e => applicantIds.Contains(e.ApplicantId))
                                            .Where(x => x.ExamStatus != ExamStatus.New).ToList();

                var licenseTypePracticalExams = practicalExams.Where(e => applicantIds.Contains(e.ApplicantId))
                                                              .Where(x => x.ExamStatus != ExamStatus.New).ToList();

                // Create the report entry for this license type
                var record = new ExamFinshedReportDto
                {
                    LicenseType = licenseType.Name,
                    DetailDtos = new List<ExamFinshedDetailDto>()
                };

                // Add theory count
                var theory = new ExamFinshedDetailDto
                {
                    ExamType = ExamType.Theory.ToString(),
                    Total = licenseTypeExams.Count // Count of theory exams
                };
                record.DetailDtos.Add(theory);

                // Add practical count
                var practical = new ExamFinshedDetailDto
                {
                    ExamType = ExamType.Practical.ToString(),
                    Total = licenseTypePracticalExams.Count // Count of practical exams
                };
                record.DetailDtos.Add(practical);

                // Add total count
                //var total = new ExamFinshedDetailDto
                //{
                //    ExamType = "Total",
                //    Total = licenseTypeExams.Count + licenseTypePracticalExams.Count // Sum of theory and practical
                //};
                //record.DetailDtos.Add(total);

                // Add the record to the report list
                list.Add(record);
            }

            return Ok(list);
        }
    }
}
