//using DAV.Application.Dtos.LMS.ExaminationDtos;
//using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
//using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
//using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
//using DAV.Application.Services.LMSSrvices.ExaminationService;
//using DAV.Application.Services.LMSSrvices;
//using DAV.Domain.Models.LMS.Examination;
//using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using DAV.Application.Services.Settings;
//using Autofac.Builder;
//using DAV.Domain.Models.LMS.DrivingLicense;
//using DAV.Application.Services.AuthServices;
//using DAV.Application.Dtos.LMS.ReportDtos;
//using DAV.Domain.Models.LMS.Examination.Schedule;
//using DAV.Application.Services.LMSServices.ApplicantRegistrationService;

//namespace DAV.API.Controllers.ExamReportController
//{
//    [Route("api/reports")]
//    [ApiController]
//    public class ByTrainingCenterRepController : ControllerBase
//    {
//        private readonly IApplicantService _applicantService;
//        private readonly IExamService _examService;
//        private readonly IPracticalExamService _examPracticalService;
//        private readonly IExamPlaceService _examPlaceService;
//        private readonly IExamShiftService _examShiftService;
//        private readonly ILicenseTypeService _licenseTypeService;
//        private readonly ILicenseLevelService _licenseLevelService;
//        private readonly ITrainingCenterService _trainingCenterService;
//        private readonly IExamScheduleService _examScheduleService;
//        private readonly IUserService _userService;

//        public ByTrainingCenterRepController(
//            IApplicantService applicantService,
//            IExamService examService,
//            IPracticalExamService examPracticalService,
//            IExamPlaceService examPlaceService,
//            ILicenseTypeService licenseTypeService,
//            ITrainingCenterService trainingCenterService,
//            IUserService userService
//            )
//        {
//            _applicantService = applicantService;
//            _examService = examService;
//            _examPracticalService = examPracticalService;
//            _examPlaceService = examPlaceService;
//            _licenseTypeService = licenseTypeService;
//            _trainingCenterService = trainingCenterService;
//            _userService = userService;
//        }
//        [HttpPost("training-center")]
//        [ProducesResponseType(typeof(List<ByTrainingCenterDto>), 200)]
//        public async Task<IActionResult> Post([FromBody] TrainingCenterParam dto)
//        {
//            List<ByTrainingCenterDto> list = [];


//            if (dto.ExamType == ExamType.Theory)
//            {
//                var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId);
//                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId);
//                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
//                var exams = await _examService.GetList();
//                var failed = exams.Where(e => cAIds.Contains(e.ApplicantId)).Where(x => x.ExamStatus == ExamStatus.Fail).ToList();
//                //fiter by type
//                if (dto.LicenseTypeId != 0)
//                {
//                    var applicant = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
//                    var applicantIds = applicant.Select(x => x.ApplicantId).ToList();
//                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
//                }               

//                foreach(var e in exams)
//                {
//                    var applicant= centerApplicants.Where(x=>x.ApplicantId==e.ApplicantId).FirstOrDefault();
//                    var record = new ByTrainingCenterDto
//                    {
//                        FullName = $"{applicant?.FirstName} {applicant?.MiddleName} {applicant?.LastName}",
//                        Gender = applicant.Gender,
//                        ScheduleDay = XAPI.EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day,e.ExamDate.Month,e.ExamDate.Year),
//                        ScheduleMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
//                        ScheduleYear = XAPI.EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
//                        RegistrationNumber = applicant.ApplicantId,
//                        Description=false
//                    };
//                    list.Add(record);               
//                }              
               

//            }
//            else
//            {
//                var trainingCenter = await _trainingCenterService.GetById(dto.TrainingCenterId);
//                var centerApplicants = await _applicantService.GetByCenterId(dto.TrainingCenterId);
//                var cAIds = centerApplicants.Select(x => x.ApplicantId).ToList();
//                var exams = await _examPracticalService.GetList();
//                var failed = exams.Where(e => cAIds.Contains(e.ApplicantId)).Where(x => x.ExamStatus == ExamStatus.Fail).ToList();
//                //fiter by type
//                if (dto.LicenseTypeId != 0)
//                {
//                    var applicant = await _applicantService.GetByLicenseTypeId(dto.LicenseTypeId);
//                    var applicantIds = applicant.Select(x => x.ApplicantId).ToList();
//                    exams = exams.Where(e => applicantIds.Contains(e.ApplicantId)).ToList();
//                }

//                foreach (var e in exams)
//                {
//                    var applicant = centerApplicants.Where(x => x.ApplicantId == e.ApplicantId).FirstOrDefault();
//                    var record = new ByTrainingCenterDto
//                    {
//                        FullName = $"{applicant?.FirstName} {applicant?.MiddleName} {applicant?.LastName}",
//                        Gender = applicant.Gender,
//                        ScheduleDay = XAPI.EthiopicDateTime.GetEthiopicDay(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
//                        ScheduleMonth = XAPI.EthiopicDateTime.GetEthiopicMonth(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
//                        ScheduleYear = XAPI.EthiopicDateTime.GetEthiopicYear(e.ExamDate.Day, e.ExamDate.Month, e.ExamDate.Year),
//                        RegistrationNumber = applicant.ApplicantId,
//                        Description = false
//                    };
//                    list.Add(record);
//                }

//            }

//            return Ok(list);
//        }


//    }
//}



