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
using Autofac.Builder;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System.Collections.Generic;
using System.Linq;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using Microsoft.Extensions.Logging;
using DAV.Domain.Repositories.LMS.Examination.Schedule;

namespace DAV.API.Controllers.ExamReportController
{
    [Route("api/report/exam")]
    [ApiController]
    public class ExamPassFailReportController : ControllerBase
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
        private readonly ILogger<ExamPassFailReportController> _logger;

        public ExamPassFailReportController(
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
            IUserService userService,
            ILogger<ExamPassFailReportController> logger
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
            _logger = logger;
        }

        [HttpPost("exam-pass-fail")]
        [ProducesResponseType(typeof(List<PassFailReportDto>), 200)]
        public async Task<IActionResult> Post([FromBody] ExamPassFailParam dto)
        {
            List<PassFailReportDto> list = new List<PassFailReportDto>();

            try
            {
                _logger.LogInformation("Starting ExamPassFailReport with parameters: {@dto}", dto);

                if (dto.ExamType == ExamType.Theory)
                {
                    _logger.LogInformation("Fetching theory exams within date range.");
                    var exams = await _examService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

                    if (dto.LicenseTypeId != 0)
                    {
                        var applicants = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                        if (applicants.Any())
                        {
                            var applicantIds = applicants.Select(x => x.ApplicantId).ToList();
                            exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                        }
                        else
                        {
                            _logger.LogWarning("No applicants found for LicenseTypeId: {LicenseTypeId}", dto.LicenseTypeId);
                        }
                    }


                    if (dto.ExamPlaceId != 0)
                    {
                        _logger.LogInformation("Filtering exams by ExamPlaceId: {ExamPlaceId}", dto.ExamPlaceId);
                        var schedules = await _examScheduleService.GetByExamPlaceId(dto.ExamPlaceId);
                        var sIds = schedules.Select(x => x.ExamScheduleId).ToList();
                        var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(sIds);
                        var apIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                        exams = exams.Where(e => apIds.Contains(e.ApplicantExamScheduleId)).ToList();
                    }

                    if (dto.ExamShiftId != 0)
                    {
                        _logger.LogInformation("Filtering exams by ExamShiftId: {ExamShiftId}", dto.ExamShiftId);
                        var schedules = await _examScheduleService.GetByShiftId(dto.ExamShiftId);
                        var sIds = schedules.Select(x => x.ExamScheduleId).ToList();
                        var applicantSchedules = await _applicantExamScheduleRepository.GetBySchedulesId(sIds);
                        var apIds = applicantSchedules.Select(x => x.ApplicantExamScheduleId).ToList();
                        exams = exams.Where(e => apIds.Contains(e.ApplicantExamScheduleId)).ToList();
                    }

                    var trainingCenters = await _trainingCenterService.GetList();
                    _logger.LogInformation("Fetched {Count} training centers.", trainingCenters.Count);

                    foreach (var c in trainingCenters)
                    {
                        var centerApplicants = await _applicantService.GetByCenterId(c.TrainingCenterId);
                        var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                        var cExams = exams.Where(e => cAIds.Contains(e.ApplicantId)).ToList();

                        var record = new PassFailReportDto
                        {
                            TrainingCenter = c.TradeName,
                            Passed = cExams.Count(x => x.ExamStatus == ExamStatus.Pass),
                            Failed = cExams.Count(x => x.ExamStatus == ExamStatus.Fail),
                            NotTakingExam = cExams.Count(x => x.ExamStatus == ExamStatus.New)
                        };
                        record.Total = record.Passed + record.Failed + record.NotTakingExam;

                        if (record.Total > 0)
                        {
                            record.PercentPassed = Math.Round((record.Passed / (Decimal)record.Total) * 100,2);
                            record.PercentFailed = Math.Round((record.Failed / (Decimal)record.Total) * 100, 2);
                            record.PercentNotTakingExam = Math.Round((record.NotTakingExam / (Decimal)record.Total) * 100, 2);
                        }
                        list.Add(record);
                    }
                }
                else
                {
                    _logger.LogInformation("Fetching practical exams within date range.");
                    var exams = await _examPracticalService.GetExamByDateRange(dto.DateFrom, dto.DateTo);

                    if (dto.LicenseTypeId != 0)
                    {
                        _logger.LogInformation("Filtering exams by LicenseTypeId: {LicenseTypeId}", dto.LicenseTypeId);
                        var applicant = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
                        var applicantIds = applicant.Select(x => x.ApplicantId).ToList();
                        exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
                    }

                    if (dto.ExamPlaceId != 0)
                    {
                        _logger.LogInformation("Filtering practical exams by ExamPlaceId: {ExamPlaceId}", dto.ExamPlaceId);
                        exams = exams.Where(e => e.ExamPlaceId == dto.ExamPlaceId).ToList();
                    }

                    var trainingCenters = await _trainingCenterService.GetList();
                    _logger.LogInformation("Fetched {Count} training centers.", trainingCenters.Count);

                    foreach (var c in trainingCenters)
                    {
                        var centerApplicants = await _applicantService.GetByCenterId(c.TrainingCenterId);
                        var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
                        var cExams = exams.Where(e => cAIds.Contains(e.ApplicantId)).ToList();

                        var record = new PassFailReportDto
                        {
                            TrainingCenter = c.TradeName,
                            Passed = cExams.Count(x => x.ExamStatus == ExamStatus.Pass),
                            Failed = cExams.Count(x => x.ExamStatus == ExamStatus.Fail),
                            NotTakingExam = cExams.Count(x => x.ExamStatus == ExamStatus.New)
                        };
                        record.Total = record.Passed + record.Failed + record.NotTakingExam;

                        if (record.Total > 0)
                        {
                            record.PercentPassed = (record.Passed / (Decimal)(double)record.Total) * 100;
                            record.PercentFailed = (record.Failed / (Decimal)(double)record.Total) * 100;
                            record.PercentNotTakingExam = (record.NotTakingExam / (Decimal)(double)record.Total) * 100;
                        }
                        list.Add(record);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred while generating the pass/fail report: {Message}", ex.Message);
                _logger.LogError("Stack Trace: {StackTrace}", ex.StackTrace);
                return StatusCode(500, "Internal server error");
            }

            return Ok(list);
        }
    }
}
