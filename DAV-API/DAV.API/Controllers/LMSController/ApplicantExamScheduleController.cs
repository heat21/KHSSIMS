using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.Settings;
using DAV.Domain.Common;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain.Models.LMS.Examination.Schedule;
using Autofac.Core;
using DAV.Domain.Models.LMS.ApplicantRegistration;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/applicant-exam-schedule")]
    [ApiController]
    public class ApplicantExamScheduleController : BaseController
    {
        private readonly IApplicantExamScheduleService _applicantExamScheduleService;
        private readonly IApplicantAdditionalLicenseService _applicantAdditionalLicenseService;
        private readonly IExamService _examService;
        private readonly IExamScheduleService _examScheduleService;
        private readonly ILicenseService _licenseService;
        private readonly IApplicantService _applicantService;
        private readonly IPaymentOrderService _paymentOrderService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public ApplicantExamScheduleController(
            IApplicantExamScheduleService applicantExamScheduleService,
            IApplicantAdditionalLicenseService applicantAdditionalLicenseService,
            IExamService examService,
            IExamScheduleService examScheduleService,
            ILicenseService licenseService,
            IApplicantService applicantService,
            IPaymentOrderService paymentOrderService,
             IUserService user,
             IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _applicantExamScheduleService = applicantExamScheduleService;
            _applicantAdditionalLicenseService = applicantAdditionalLicenseService;
            _examScheduleService = examScheduleService;
            _examService = examService;
            _licenseService = licenseService;
            _applicantService = applicantService;
            _paymentOrderService = paymentOrderService;
            _user = user; ;
            _log = globalOperationLogService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantExamScheduleDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _applicantExamScheduleService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ApplicantExamScheduleDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _applicantExamScheduleService.GetList();
            return Ok(response);
        }

        [HttpGet("schedule-list/{id}")]
        [ProducesResponseType(typeof(List<ApplicantExamScheduleDto>), 200)]
        public async Task<IActionResult> GetScheduledApplicants(int id)
        {
            var response = await _applicantExamScheduleService.GetScheduedList(id);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ApplicantExamScheduleDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _applicantExamScheduleService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ApplicantExamScheduleDto), 200)]
        public async Task<IActionResult> Post([FromBody] ApplicantExamScheduleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Fetch the exam schedule to get the ExamType
                var examSchedule = await _examScheduleService.GetById(dto.ExamScheduleId);
                if (examSchedule.Data == null)
                {
                    return BadRequest("Invalid exam schedule ID.");
                }

                var examType = examSchedule.Data.ExamType;

                // Fetch all payments for the applicant
                var paymentResponse = await _paymentOrderService.GetListByCategoryAndSourceId(PaymentCategory.Driver, dto.ApplicantId);
                var paidList = paymentResponse.Where(p => p.IsPaid).OrderByDescending(x => x.PaymentOrderId).ToList();

                // Get the first paid item, if available
                var firstPaidItem = paidList.FirstOrDefault();
                

                if (!paidList.Any())
                {
                    return BadRequest("This applicant has not yet paid, scheduling is not allowed.");
                }

                int paymentOrderId = 0;
                PaymentSubCategory? subPayment = null;

                if (firstPaidItem != null)
                {
                    paymentOrderId = firstPaidItem.PaymentOrderId;
                    subPayment = firstPaidItem.PaymentSubCategory;
                }

                if (paymentOrderId == 0)
                {
                    return BadRequest($"Applicant has not paid for the {examType} exam schedule.");
                }

                // Determine exam scheduling eligibility based on payment
                if (subPayment == PaymentSubCategory.New_Applicant && (examType == ExamType.Practical || examType == ExamType.Theory))
                {
                    // Allows both types of exams
                }
                else if (subPayment== PaymentSubCategory.Fail_Theory_Exam && examType != ExamType.Theory)
                {
                    return BadRequest("This payment only allows scheduling for the Theory exam.");
                }
                else if (subPayment == PaymentSubCategory.Fail_Practical_Exam && examType != ExamType.Practical)
                {
                    return BadRequest("This payment only allows scheduling for the Practical exam.");
                }

                dto.PaymentOrderId = paymentOrderId;

                // Fetch applicant license information
                int licenseTypeId = 0;
                var examType2 = examSchedule.Data.ExamType;
                var licenses = new List<int>();
                var applicant = await _applicantService.GetById(dto.ApplicantId);
                if (applicant.Data != null)
                {
                    
                    var license = await _licenseService.GetByApplicantId(applicant.Data.ApplicantId);
                    var exams = await _examService.GetApplicantExamByLicenseTypeId(dto.ApplicantId, applicant.Data.LicenseTypeId);
                    if (exams.Count > 0 || license.Data == null)
                    {
                        licenses.Add(applicant.Data.LicenseTypeId);
                    }
                }

                var additionalLicense = await _applicantAdditionalLicenseService.GetApplicantAdditionalLicenses(dto.ApplicantId);
                foreach (var item in additionalLicense)
                {
                    licenses.Add(item.LicenseTypeId);
                }

                foreach (var item in licenses)
                {
                    var exams = await _examService.GetApplicantExamByLicenseTypeId(dto.ApplicantId, item);
                    if (exams.Count == 0)
                    {
                        licenseTypeId = item;
                    }

                    var pass = exams.Where(x => x.ExamStatus == ExamStatus.Pass).ToList();

                    if (pass.Count > 0)
                        continue;

                    var fail = exams.Where(x => x.ExamStatus == ExamStatus.Fail).ToList();

                    if (fail.Count > 0)
                    {
                        if (fail.Count >= 3)
                        {
                            var lastFail = fail.Max(x => x.ExamDate);
                            if ((DateTime.Today - lastFail).Days < 30)
                            {
                                return BadRequest($"Scheduling is blocked because the applicant has failed more than three times. Please try again in {30 - (DateTime.Today - lastFail).Days} days.");
                            }
                        }

                        licenseTypeId = item;
                        break;
                    }
                }


                //var examType2 = examSchedule.Data.ExamType  examType2 == ExamType.Theory;

                if (licenseTypeId == 0 && examSchedule.Data.ExamType== ExamType.Theory)
                {
                    return BadRequest("All applicant licenses are applied in Exam.");
                }

                // Create exam schedule
                var applicantResponse = await _applicantService.GetById(dto.ApplicantId);
                dto.FullName = $"{applicantResponse.Data.FirstName} {applicantResponse.Data.MiddleName} {applicantResponse.Data.LastName}";
                dto.LicenseTypeId = licenseTypeId;

                var response = await _applicantExamScheduleService.Create(dto);

                // Log the operation
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = user.UserName;

                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User created new Applicant Exam Schedule with this Applicant Id {dto.ApplicantId}",
                    Module = Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Exam Schedule Registration in License Management"
                });

                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                await _log.Create(new GlobalOperationLogDto
                {
                    UserName = User?.Identity?.Name ?? string.Empty,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    Description = "Error creating Applicant Exam Schedule.",
                    Module = Modules.LicenseManagment,
                    Status = "Failed",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Exam Schedule Registration in License Management"
                });

                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ApplicantExamScheduleDto), 200)]
        public async Task<IActionResult> Put([FromBody] ApplicantExamScheduleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Set the ModifiedDate to the current date
                if (_applicantExamScheduleService == null)
                {
                    throw new InvalidOperationException("AdditionalLicenseService is not initialized.");
                }

                var response = await _applicantExamScheduleService.Edit(dto);

                string preparedUserName = User?.Identity?.Name ?? string.Empty;

                if (_user == null)
                {
                    throw new InvalidOperationException("User service is not initialized.");
                }

               
                var applicantResponse = await _applicantService.GetById(dto.ApplicantId);
                dto.FullName = $"{applicantResponse.Data.FirstName} {applicantResponse.Data.MiddleName} {applicantResponse.Data.LastName}";
                response = await _applicantExamScheduleService.Edit(dto);
                var user = await _user.GetByUserName(preparedUserName);
                preparedUserName = $"{user?.UserName ?? "Unknown"}";

                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                  ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                if (_log == null)
                {
                    throw new InvalidOperationException("Log service is not initialized.");
                }

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User updated Applicant Exam Schedule Registration with Id {dto.ExamScheduleId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Exam Schedule Registration Update in License Management"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        // GET: api/ApplicantExamSchedule/exam-history/{applicantId}
        [HttpGet("exam-history/{applicantId}")]
        public async Task<IActionResult> GetExamHistory(int applicantId)
        {
            var examHistory = await _applicantExamScheduleService.GetExamHistory(applicantId);
            if (examHistory == null || !examHistory.Any())
            {
                return NotFound(new { Message = "No exam history found for this applicant." });
            }

            return Ok(examHistory);
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var appExamSchedule = await _applicantExamScheduleService.GetById(id);
                var exam = await _examService.GetApplicantExamByScheduleId(appExamSchedule.Data.ApplicantId, appExamSchedule.Data.ApplicantExamScheduleId);
                if (exam.Data != null)
                {
                    return BadRequest(new { message = "Can't delete an exam schedule that is already applied." });
                }
                else
                {
                    var response = await _applicantExamScheduleService.Delete(id);
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        // GET: api/ApplicantExamSchedule/applicants/{examScheduleId}
        [HttpGet("applicants/{examScheduleId}")]
        public async Task<ActionResult<List<Applicant>>> GetApplicantsByExamScheduleId(int examScheduleId)
        {
            var applicants = await _applicantExamScheduleService.GetApplicantsByExamScheduleIdAsync(examScheduleId);

            if (applicants == null || applicants.Count == 0)
            {
                return NotFound($"No applicants found for ExamScheduleId: {examScheduleId}");
            }

            return Ok(applicants);
        }
    }
}