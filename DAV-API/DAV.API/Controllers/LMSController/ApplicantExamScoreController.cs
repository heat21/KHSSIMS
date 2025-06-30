using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Domain.Models.LMS.Examination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/applicant-exam")]
    [ApiController]
    public class ApplicantExamScoreController : ControllerBase
    {
        private readonly IApplicantService _applicantService;
        private readonly IExamService _examService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly IApplicantExamScheduleService _applicantExamScheduleService;
        private readonly IExamPlaceService _examPlaceService;
        private readonly IExamShiftService _examShiftService;
        private readonly ILicenseTypeService _licenseTypeService;
        private readonly ITrainingCenterService _trainingCenterService;
        public ApplicantExamScoreController(IApplicantService applicantService,
            IExamService examService,
            IExamScheduleService examScheduleService,
            IApplicantExamScheduleService applicantExamScheduleService,
            IExamPlaceService examPlaceService,
            IExamShiftService examShiftService,
            ILicenseTypeService licenseTypeService,
            ITrainingCenterService trainingCenterService
            )
        {
            _applicantService = applicantService;
            _examService = examService;
            _examScheduleService = examScheduleService;
            _applicantExamScheduleService = applicantExamScheduleService;
            _examPlaceService = examPlaceService;
            _examShiftService = examShiftService;
            _licenseTypeService = licenseTypeService;
            _trainingCenterService = trainingCenterService;
        }
        [HttpGet("{id}")]
        
        [ProducesResponseType(typeof(ExamScoreDto), 200)]
        public async Task<IActionResult> GetAll(int id)
        {
            // Get exam details
            var exam = await _examService.GetById(id);
            if (exam?.Data == null)
            {
                return NotFound("Exam not found.");
            }

            // Get applicant schedule details
            var applicantSchedule = await _applicantExamScheduleService.GetById(exam.Data.ApplicantExamScheduleId);
            if (applicantSchedule?.Data == null)
            {
                return NotFound("Applicant schedule not found.");
            }

            // Get exam schedule details
            var schedule = await _examScheduleService.GetById(applicantSchedule.Data.ExamScheduleId);
            if (schedule?.Data == null)
            {
                return NotFound("Exam schedule not found.");
            }

            // Get exam place details
            var place = await _examPlaceService.GetById(schedule.Data.ExamPlaceId);
            if (place?.Data == null)
            {
                return NotFound("Exam place not found.");
            }

            // Get exam shift details
            var shift = await _examShiftService.GetById(schedule.Data.ExamShiftId);
            if (shift?.Data == null)
            {
                return NotFound("Exam shift not found.");
            }

            // Get list of scheduled applicants
            var list = await _applicantExamScheduleService.GetScheduedList(applicantSchedule.Data.ExamScheduleId);
            if (list == null)
            {
                return NotFound("Scheduled applicants not found.");
            }

            // Create the record to be returned
            ExamScoreDto record = new ExamScoreDto
            {
                ExamId = schedule.Data.ExamScheduleId,
                ExamDay = schedule.Data.ExamDay,
                ExamMonth = schedule.Data.ExamMonth,
                ExamYear = schedule.Data.ExamYear,
                ExamType = "",
                ExamPlace = place.Data.Place ?? "NA",
                ExamShift = shift.Data.Name ?? "NA",
                TrainingCenter = "",
                LicenseType = "" // To be populated for each applicant
            };

            // Process each applicant
            foreach (var applicant in list)
            {
                var applicantData = await _applicantService.GetById(applicant.ApplicantId);
                if (applicantData?.Data == null)
                {
                    continue; // Skip if applicant data not found
                }

                var applicantResult = await _examService.GetApplicantExamByScheduleId(applicant.ApplicantId, applicant.ApplicantExamScheduleId);

                // Check for null before accessing license type
                var licenseType = applicantResult?.Data != null
                    ? await _licenseTypeService.GetById(applicantResult.Data.LicenseTypeId)
                    : null;
                if (licenseType == null)
                {
                    licenseType= applicantData?.Data != null
                    ? await _licenseTypeService.GetById(applicantData.Data.LicenseTypeId)
                    : null;
                }

                // Check for null before accessing training center
                var trainingCenter = await _trainingCenterService.GetById(applicantData.Data.TrainingCenterId);

                // Create applicant exam details
                ApplicantExam app = new ApplicantExam
                {
                    ApplicantId = applicant.ApplicantId,
                    FullName = $"{applicantData.Data.FirstName} {applicantData.Data.MiddleName} {applicantData.Data.LastName}",
                    TrainingCenter = trainingCenter?.Data?.TradeName ?? "Unknown",
                    LicenseType = licenseType?.Data?.Name ?? "Unknown", // Use exam's LicenseTypeId
                };

                if (applicantResult?.Data != null)
                {
                    if (applicantResult.Data.ExamStatus != ExamStatus.New)
                    {
                        app.Score = applicantResult.Data.Score;
                        app.ExamStatus = applicantResult.Data.ExamStatus.ToString();
                    }
                    else
                    {
                        app.Score = 0;
                        app.ExamStatus = "Incomplete";
                    }
                }
                else
                {
                    app.Score = 0;
                    app.ExamStatus = "Not Taken";
                }

                record.Applicants.Add(app);
            }

            return Ok(record);
        }
    }
}