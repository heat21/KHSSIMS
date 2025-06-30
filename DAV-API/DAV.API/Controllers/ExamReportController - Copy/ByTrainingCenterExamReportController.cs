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
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using System.Linq;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class ByTrainingCenterReportController : ControllerBase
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
        private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;
        public ByTrainingCenterReportController(
            IApplicantService applicantService,
            IExamService examService,
            IPracticalExamService examPracticalService,
            IExamPlaceService examPlaceService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService,
            IUserService userService,
            IApplicantExamScheduleRepository applicantExamScheduleRepository
            )
        {
            _applicantService = applicantService;
            _examService = examService;
            _examPracticalService = examPracticalService;
            _examPlaceService = examPlaceService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
            _userService = userService;
            _applicantExamScheduleRepository = applicantExamScheduleRepository;
        }
        [HttpPost("training-center")]
        [ProducesResponseType(typeof(List<ByTrainingCenterDto>), 200)]
        public async Task<IActionResult> Post([FromBody] TrainingCenterParam dto)
        {
            List<ByTrainingCenterDto> list = new();

            if (dto.ExamType == ExamType.Theory)
            {
				var exams = await _examService.GetExamByDateRange(dto.DateFrom.Value, dto.DateTo.Value);
				var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId??0);
                if (trainingCenter == null)
                {
                    return NotFound("Training center not found.");
                }

                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId??0) ?? new List<ApplicantDto>();
                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                //exams = await _examService.GetList() ?? new List<ExamDto>();
				exams = exams.Where(e => cAIds.Contains(e.ApplicantId)).ToList();
				var failed = exams.Where(e => cAIds.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail).ToList();

                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId??0) ?? new List<ApplicantDto>();
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                foreach (var e in exams)
                {
                    var applicant = centerApplicants.FirstOrDefault(x => x.ApplicantId == e.ApplicantId);
                    if (applicant == null)
                    {
                        continue;
                    }

                    var record = new ByTrainingCenterDto
                    {
                        FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}",
                        Gender = applicant.Gender,
                        ScheduleDay = XAPI.EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleYear = XAPI.EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        RegistrationNumber = applicant.ApplicantId,
                        Description = false
                    };
                    list.Add(record);
                }
            }
            else
            {
				//var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);
				var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId??0);
				var exam = await _examPracticalService.GetExamByDateRange(dto.DateFrom.Value, dto.DateTo.Value);
				if (trainingCenter == null)
                {
                    return NotFound("Training center not found.");
                }

                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId?? 0) ?? new List<ApplicantDto>();
                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                var exams = await _examPracticalService.GetList() ?? new List<PracticalExamDto>();
                var failed = exams.Where(e => cAIds.Contains(e.ApplicantId) && e.ExamStatus == ExamStatus.Fail).ToList();

                if (dto.LicenseTypeId != 0)
                {
                    var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId??0) ?? new List<ApplicantDto>();
                    var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                }

                foreach (var e in exams)
                {
                    var applicant = centerApplicants.FirstOrDefault(x => x.ApplicantId == e.ApplicantId);
                    if (applicant == null)
                    {
                        continue;
                    }

                    var record = new ByTrainingCenterDto
                    {
                        FullName = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}",
                        Gender = applicant.Gender,
                        ScheduleDay = XAPI.EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        ScheduleYear = XAPI.EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
                        RegistrationNumber = applicant.ApplicantId,
                        Description = false
                    };
                    list.Add(record);
                }
            }

            return Ok(list);
        }
    }
}



