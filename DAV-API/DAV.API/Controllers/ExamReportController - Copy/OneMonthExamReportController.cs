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
using static QuestPDF.Helpers.Colors;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Repositories.LMS.Examination.Schedule;


namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class OneMonthExamReportController : ControllerBase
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

        public OneMonthExamReportController(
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
        [HttpPost("monthly")]
        [ProducesResponseType(typeof(List<ReportForMonthDto>), 200)]
        public async Task<IActionResult> Post([FromBody] MonthParam dto)
        {
            List<ReportForMonthDto> list = [];


            if (dto.ExamType == ExamType.Theory)
            {
                //get theory exam by date range
                var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
                //fiter by type
                if (dto.LicenseTypeId != 0)
                {
                    var applicant = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                    var applicantIds = applicant.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }
                //filter by place
                if (dto.ExamPlaceId != 0)
                {
                    var schedules = await _examScheduleService.GetByExamPlaceId(dto.ExamPlaceId);
                    var sIds = schedules.Select(x => x.ExamScheduleId).ToList();
                    var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(sIds);
                    var apIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                    exams = exams.Where(e => apIds.Contains(e.ApplicantExamScheduleId)).ToList();
                }
                

                var record = new ReportForMonthDto
                {
                    Result = "Pass",
                    Total = exams.Count(x=>x.ExamStatus==ExamStatus.Pass),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Fail",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Fail),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Not taken",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.New),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Total",
                    Total = list.Sum(x => x.Total)
                };
                list.Add(record);


            }
            else
            {
                //get theory exam by date range
                var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
                //fiter by type
                if (dto.LicenseTypeId != 0)
                {
                    var applicant = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                    var applicantIds = applicant.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }
                //filter by place
                if (dto.ExamPlaceId != 0)
                {
                    exams = exams.Where(e => e.ExamPlaceId == dto.ExamPlaceId).ToList();
                }

                var record = new ReportForMonthDto
                {
                    Result = "Pass",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Pass),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Fail",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.Fail),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Not taken",
                    Total = exams.Count(x => x.ExamStatus == ExamStatus.New),
                };
                list.Add(record);
                record = new ReportForMonthDto
                {
                    Result = "Total",
                    Total = list.Sum(x => x.Total)
                };
                list.Add(record);

            }

            return Ok(list);
        }


    }
}



