//using AutoMapper;
//using Azure.Core;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
//using DAV.Application.Dtos.LMS.ExaminationDtos;
//using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
//using DAV.Application.Dtos.VMS;
//using DAV.Application.Services.AuthServices;
//using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
//using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
//using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
//using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
//using DAV.Application.Services.LMSSrvices.ExaminationService;
//using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
//using DAV.Application.Services.LMSSrvices.ExamSettinginationService;
//using DAV.Application.Services.VMSServices;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Models.LMS.ApplicantRegistration;
//using DAV.Domain.Models.LMS.Examination;
//using DAV.Domain.Models.LMS.Examination.Schedule;
//using DAV.Infrastructure.Migrations;
//using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
//using Humanizer;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Identity.Client;
//using System.Net;
//using System.Net.NetworkInformation;
//using System.Net.Sockets;
//using Language = DAV.Domain.Models.LMS.Examination.Language;
//using ThoeryExamType = DAV.Domain.Models.LMS.Examination.ThoeryExamType;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Linq;

//namespace DAV.API.Controllers.LMSController
//{
//	[Route("api/exam-start")]
//	[ApiController]
//	public class ExamStartController : ControllerBase
//	{
//		private readonly IApplicantService _applicantService;
//		private readonly IQuestionService _questionService;
//		private readonly IExamService _examService;
//		private readonly IExamDetailService _examDetailService;
//		private readonly IExamScheduleService _examScheduleService;
//		private readonly IApplicantExamScheduleService _applicantExamScheduleService;
//		private readonly IExamSettingService _examSettingService;
//		private readonly IExamSettingCategoryService _examSettingCategoryService;
//		private readonly IApplicantAdditionalLicenseService _AddtionalService;
//		private readonly ILicenseLevelService _licenseLevelService;
//		private readonly ILicenseTypeService _licenseTypeService;
//		private readonly IExamPlaceService _examPlaceService;
//		private readonly IGlobalOperationLogService _log;
//		private readonly IUserService _user;

//		public ExamStartController(
//			IApplicantService applicantService,
//			IQuestionService questionService,
//			IExamService examService,
//			IExamDetailService examDetailService,
//			IExamScheduleService examScheduleService,
//			IApplicantExamScheduleService applicantExamScheduleService,
//			IExamSettingService examSettingService,
//			IExamSettingCategoryService examSettingCategoryService,
//			ILicenseLevelService licenseLevelService,
//			ILicenseTypeService licenseTypeService,
//			IExamPlaceService examPlaceService,
//			IApplicantAdditionalLicenseService additionalService, IUserService user, IGlobalOperationLogService globalOperationLogService
//			)
//		{
//			_applicantService = applicantService;
//			_questionService = questionService;
//			_examService = examService;
//			_examDetailService = examDetailService;
//			_examScheduleService = examScheduleService;
//			_applicantExamScheduleService = applicantExamScheduleService;
//			_examSettingService = examSettingService;
//			_examSettingCategoryService = examSettingCategoryService;
//			_licenseLevelService = licenseLevelService;
//			_licenseTypeService = licenseTypeService;
//			_examPlaceService = examPlaceService;
//			_AddtionalService = additionalService;
//			_user = user; ;
//			_log = globalOperationLogService;
//		}

//		[HttpGet]
//		[ProducesResponseType(typeof(List<ExamStartDto>), 200)]
//		public async Task<IActionResult> GetAll()
//		{
//			var examQuestions = new List<ExamStartDto>();
//			var languages = await _questionService.GetList();

//			return Ok(examQuestions);
//		}

//		[HttpPost("start")]
//		[ProducesResponseType(typeof(ApiItemResponse<ExamStartResponseDto>), 200)]
//		public async Task<IActionResult> StartExam([FromBody] ExamStartRequestDto request)
//		{
//			try
//			{

//				var applicantSchedule = await _applicantExamScheduleService.GetOpenByApplicantId(request.ApplicantId);
//				if (applicantSchedule.Data == null)
//				{
//					return BadRequest(new { message = "You don't have an open exam schedule" });
//				}

//				if (applicantSchedule.Data != null)
//				{
//					if (applicantSchedule.Data.Status == ScheduleStatus.Expired)
//					{
//						return BadRequest(new { message = "Exam schedule is expired already" });
//					}
//				}

//				var applicant = await _applicantService.GetById(request.ApplicantId);

//				var examSchedule = await _examScheduleService.GetById(applicantSchedule.Data.ExamScheduleId);
//				if (examSchedule.Data == null)
//				{
//					return BadRequest(new { message = "Exam schedule not found" });
//				}

//				if (examSchedule.Data != null)
//				{
//					DateTime dateTimeToCheck = examSchedule.Data.ExamDate.Add(examSchedule.Data.StartTime.GetValueOrDefault(TimeOnly.MinValue).ToTimeSpan());
//					TimeSpan timeDifference = DateTime.Now - dateTimeToCheck;
//					if (timeDifference.TotalHours > 48)
//					{
//						#region expire applicant exam schedule
//						ApplicantExamScheduleDto applicantExamScheduleDto = applicantSchedule.Data;
//						applicantExamScheduleDto.Status = ScheduleStatus.Expired;
//						var updateExamScheduleDto = await _applicantExamScheduleService.Edit(applicantExamScheduleDto);
//						#endregion
//						return BadRequest(new { message = "Exam schedule is expired " });
//					}

//				}

//				var examSetting = await _examSettingService.GetList();
//				var examCatSetting = await _examSettingCategoryService.GetListByLicenseTypeId(applicant.Data.LicenseTypeId);

//				var currentTime = TimeOnly.FromDateTime(DateTime.Now);
//				var duration = examSetting?.FirstOrDefault()?.TimeDurationInMinute ?? 0;

//				#region check if user took trial exam
//				var trialExam = await _examService.GetApplicantTrialExamByScheduleId(request.ApplicantId);
//				if (trialExam.Data != null)
//				{
//					// return existing exam start response
//					if (trialExam.Data.ExamStatus == ExamStatus.New)
//					{
//						var examStartReponse = new ExamStartResponseDto
//						{
//							ExamId = trialExam.Data.ExamId,
//							ApplicantId = applicant.Data.ApplicantId,
//							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//							ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//							Language = request.Language,
//							LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//							ThoeryExamType = trialExam.Data.ThoeryExamType,
//						};
//						string preparedUserName = User?.Identity?.Name ?? string.Empty;
//						var user = await _user.GetByUserName(preparedUserName);
//						preparedUserName = user.UserName;

//						string ipAddress = GetUserIp(HttpContext);

//						await _log.Create(new GlobalOperationLogDto
//						{
//							UserName = preparedUserName,
//							IpAddress = ipAddress,
//							Description = $"User Applicant with ID {applicant.Data.ApplicantId} started the exam on {applicant.Data.Date}.",
//							Module = (Application.Dtos.VMS.Modules)Modules.TrafficManagment,
//							Status = "Success",
//							TimeAccessed = DateTime.Now,
//							Type = "Applicant took theory exam"
//						});

//						return Ok(examStartReponse);
//					}
//				}
//				else
//				{
//					var trialExamDto = new ExamDto
//					{
//						ExamPlaceId = examSchedule.Data.ExamPlaceId,
//						ExamDate = examSchedule.Data.ExamDate,
//						Score = 0,
//						Step = 0,
//						ExamDuration = duration,
//						ExamStartingTime = currentTime,
//						ExamEndingTime = currentTime.AddMinutes(duration),
//						ExamStatus = ExamStatus.New,
//						ThoeryExamType = ThoeryExamType.TrialExam,
//						ApplicantId = request.ApplicantId,
//						ApplicantExamScheduleId = applicantSchedule.Data.ApplicantExamScheduleId,
//					};

//					var trialexam = await _examService.Create(trialExamDto);

//					var selectedTrilQuestions = new List<SelectedQuestionDto>();
//					int numOdTrialQ = 10;
//					var qInCategory = await _questionService.GetByLicenseId(applicant.Data.Language, applicant.Data.LicenseTypeId);

//					var qInCat = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer }).ToList();

//					var rnd = new Random();
//					var shuffledQuestions = qInCat.OrderBy(x => rnd.Next()).ToList();
//					var selectedQInCat = shuffledQuestions.Take(numOdTrialQ).ToList();

//					selectedTrilQuestions.AddRange(selectedQInCat.Select(q => new SelectedQuestionDto { QuestionId = q.QuestionId, Answer = q.Answer }));

//					var createTrialExam = await _examService.GetApplicantCreatedTrialExamByScheduleId(request.ApplicantId, applicantSchedule.Data.ApplicantExamScheduleId);
//					if (createTrialExam.Data != null)
//					{
//						foreach (var question in selectedTrilQuestions)
//						{
//							var examDetailDto = new ExamDetailDto
//							{
//								ExamId = createTrialExam.Data.ExamId,
//								QuestionId = question.QuestionId,
//								CorrectAnswer = question.Answer,
//								UserAnswer = 0,
//							};

//							var examDetail = await _examDetailService.Create(examDetailDto);
//						}

//						var examStartReponse = new ExamStartResponseDto
//						{
//							ExamId = createTrialExam.Data.ExamId,
//							ApplicantId = applicant.Data.ApplicantId,
//							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//							ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//							Language = request.Language,
//							LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//							ThoeryExamType = createTrialExam.Data.ThoeryExamType,
//						};

//						return Ok(examStartReponse);
//					}
//					else
//					{
//						return BadRequest(new { message = "Trial exam creation error." });
//					}
//				}
//				#endregion


//				var realExam = await _examService.GetApplicantExamByScheduleId(request.ApplicantId, applicantSchedule.Data.ApplicantExamScheduleId);

//				if (realExam.Data != null)
//				{
//					// return existing exam start response
//					if (realExam.Data.ExamStatus == ExamStatus.New)
//					{
//						var examStartReponse = new ExamStartResponseDto
//						{
//							ExamId = realExam.Data.ExamId,
//							ApplicantId = applicant.Data.ApplicantId,
//							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//							ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//							Language = request.Language,
//							LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//							ThoeryExamType = realExam.Data.ThoeryExamType
//						};

//						return Ok(examStartReponse);
//					}
//					else
//					{
//						return BadRequest(new { message = "You have already taken the exam." });
//					}
//				}

//				int licenseTypeId = applicant.Data.LicenseTypeId;
//				if (applicantSchedule.Data.LicenseTypeId != 0)
//					licenseTypeId = applicantSchedule.Data.LicenseTypeId;

//				var examDto = new ExamDto
//				{
//					ExamPlaceId = examSchedule.Data.ExamPlaceId,
//					ExamDate = examSchedule.Data.ExamDate,
//					Score = 0,
//					Step = duration,
//					ExamDuration = duration,
//					ExamStartingTime = currentTime,
//					ExamEndingTime = currentTime.AddMinutes(duration),
//					ExamStatus = ExamStatus.New,
//					ThoeryExamType = ThoeryExamType.RealExam,
//					ApplicantId = request.ApplicantId,
//					ApplicantExamScheduleId = applicantSchedule.Data.ApplicantExamScheduleId,
//					LicenseTypeId = licenseTypeId,
//				};

//				var exam = await _examService.Create(examDto);

//				var selectedQuestions = new List<SelectedQuestionDto>();
//				int totalQ = examCatSetting.Sum(x => x.NumberOfQuestion);
//				int numofQinCat = 0;
//				foreach (var cat in examCatSetting)
//				{
//					numofQinCat = cat.NumberOfQuestion;
//					var qInCategory = await _questionService.GetByCategoryLicenseId(cat.QuestionCategoryId, applicant.Data.Language, licenseTypeId);

//					var qInCat = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer }).ToList();

//					var rnd = new Random();
//					var shuffledQuestions = qInCat.OrderBy(x => rnd.Next()).ToList();
//					var selectedQInCat = shuffledQuestions.Take(numofQinCat).ToList();

//					selectedQuestions.AddRange(selectedQInCat.Select(q => new SelectedQuestionDto { QuestionId = q.QuestionId, Answer = q.Answer }));
//				}

//				#region missing question in category
//				if (selectedQuestions.Count < totalQ)
//				{
//					int difference = totalQ - selectedQuestions.Count;
//					var qInCategory = await _questionService.GetByLicenseId(applicant.Data.Language, licenseTypeId);
//					var qInCat = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer }).ToList();

//					var rnd = new Random();
//					var shuffledQuestions = qInCat.OrderBy(x => rnd.Next()).ToList();
//					var selectedQInCat = shuffledQuestions.Take(difference).ToList();

//					selectedQuestions.AddRange(selectedQInCat.Select(q => new SelectedQuestionDto { QuestionId = q.QuestionId, Answer = q.Answer }));
//				}
//				#endregion

//				var createExam = await _examService.GetApplicantCreatedExamByScheduleId(request.ApplicantId, applicantSchedule.Data.ApplicantExamScheduleId);
//				if (createExam.Data != null)
//				{
//					foreach (var question in selectedQuestions)
//					{
//						var examDetailDto = new ExamDetailDto
//						{
//							ExamId = createExam.Data.ExamId,
//							QuestionId = question.QuestionId,
//							CorrectAnswer = question.Answer,
//							UserAnswer = 0,
//						};

//						var examDetail = await _examDetailService.Create(examDetailDto);
//					}

//					var examStartReponse = new ExamStartResponseDto
//					{
//						ExamId = createExam.Data.ExamId,
//						ApplicantId = applicant.Data.ApplicantId,
//						FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//						ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//						Language = request.Language,
//						LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//						ThoeryExamType = createExam.Data.ThoeryExamType

//					};

//					return Ok(examStartReponse);
//				}
//				else
//				{
//					return BadRequest(new { message = "Exam creation error." });
//				}

//			}
//			catch (Exception ex)
//			{
//				return BadRequest(new { message = ex.Message });
//			}
//		}

//		private string GetUserIp(HttpContext context)
//		{
//			string? ip = null;

//			var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
//			if (!string.IsNullOrEmpty(xForwardedFor))
//			{
//				ip = xForwardedFor.Split(',')
//					.Select(entry => entry.Trim())
//					.FirstOrDefault(entry => !string.IsNullOrEmpty(entry));
//			}

//			if (string.IsNullOrEmpty(ip))
//			{
//				var remoteIp = context.Connection.RemoteIpAddress;
//				if (remoteIp != null)
//				{
//					string remoteIpString = remoteIp.MapToIPv4().ToString();

//					if (IPAddress.IsLoopback(remoteIp))
//					{
//						return "Unknown";
//					}

//					ip = remoteIpString;
//				}
//			}

//			return !string.IsNullOrEmpty(ip) && IPAddress.TryParse(ip, out _) ? ip : "Unknown";
//		}





//		[HttpPost]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> Post([FromBody] ExamAnswerDto dto)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}
//			try
//			{
//				// var response = await _questionService.Create(dto);
//				return CreatedAtRoute("", new { id = 7 }, null);
//			}
//			catch (Exception)
//			{
//				throw;
//			}
//		}

//		[HttpGet("registration-verify/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<NextQuestionDto>), 200)]
//		public async Task<IActionResult> VerifyApplicant(int id)
//		{
//			try
//			{
//				var response = await _applicantService.GetById(id);
//				return Ok(response);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpPost("answer-question")]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> AnswerPost([FromBody] ExamAnswerDto examAnswer)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}
//			try
//			{
//				var response = await _examDetailService.GetById(examAnswer.ExamDetailId);
//				ExamDetailDto dto = new()
//				{
//					ExamDetailId = response.Data.ExamDetailId,
//					ExamId = response.Data.ExamId,
//					UserAnswer = examAnswer.UserAnswer,
//					QuestionId = response.Data.QuestionId,
//					CorrectAnswer = response.Data.CorrectAnswer,

//				};
//				var editresponse = await _examDetailService.Edit(dto);
//				#region update minute in exam
//				if (examAnswer.Minutes != null)
//				{
//					var examdetailresponse = await _examDetailService.GetById(examAnswer.ExamDetailId);
//					var examResponse = await _examService.GetById(examdetailresponse.Data.ExamId);
//					ExamDto examDto = examResponse.Data;
//					examDto.Step = (int)examAnswer.Minutes;
//					var updateExam = await _examService.Edit(examDto);
//				}
//				#endregion
//				return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}
//		[HttpPost("finish-exam")]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> FininshAnswerPost([FromBody] ExamAnswerDto examAnswer)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}
//			try
//			{
//				var examSetting = await _examSettingService.GetList();
//				decimal passMark = examSetting.FirstOrDefault().PassMark;
//				var examdetailresponse = await _examDetailService.GetById(examAnswer.ExamDetailId);
//				var questions = await _examDetailService.GetListByExamId(examdetailresponse.Data.ExamId);
//				var correctAnswers = questions.Where(x => x.UserAnswer == x.CorrectAnswer).Where(x => x.UserAnswer != 0).ToList();
//				decimal score = ((decimal)correctAnswers.Count() / questions.Count()) * 100;


//				#region update exam status
//				var examResponse = await _examService.GetById(examdetailresponse.Data.ExamId);
//				ExamDto examDto = examResponse.Data;
//				examDto.Score = score;
//				examDto.ExamStatus = score >= passMark ? ExamStatus.Pass : ExamStatus.Fail;
//				var updateExam = await _examService.Edit(examDto);
//				#endregion
//				if (examResponse.Data.ThoeryExamType == ThoeryExamType.RealExam)
//				{
//					#region close applicant exam schedule
//					var appScheduleResponse = await _applicantExamScheduleService.GetById(examResponse.Data.ApplicantExamScheduleId);
//					ApplicantExamScheduleDto applicantExamScheduleDto = appScheduleResponse.Data;
//					applicantExamScheduleDto.Status = ScheduleStatus.Close;
//					var updateExamScheduleDto = await _applicantExamScheduleService.Edit(applicantExamScheduleDto);
//					#endregion
//				}
//				var examFinishReponse = new ExamResultDto
//				{
//					ExamId = examdetailresponse.Data.ExamId,
//					PassMark = passMark,
//					Score = Math.Round(score, 2),
//					IsPassed = score >= passMark ? true : false,
//				};




//				string preparedUserName = User?.Identity?.Name ?? string.Empty;
//				var user = await _user.GetByUserName(preparedUserName);
//				preparedUserName = user.UserName;

//				string ipAddress = GetUserIp(HttpContext);
//				await _log.Create(new GlobalOperationLogDto
//				{
//					UserName = preparedUserName,
//					IpAddress = ipAddress,
//					Description = $"User  Applicant with id {examDto.ApplicantId} Start Exam with {examDto.ExamStartingTime} time and   Finsh Exam with this Time {examDto.ExamEndingTime}",
//					Module = (Application.Dtos.VMS.Modules)Modules.TrafficManagment,
//					Status = "Success",
//					//MacAddress = macAddress,
//					TimeAccessed = DateTime.Now,
//					Type = "the Applicant took this Thoery exam type "
//				});

//				return Ok(examFinishReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}









//		[HttpGet("exam-result/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ExamResultDto>), 200)]
//		public async Task<IActionResult> GetExamResult(int id)
//		{
//			try
//			{
//				var examSetting = await _examSettingService.GetList();
//				decimal passMark = examSetting.FirstOrDefault().PassMark;
//				var questions = await _examDetailService.GetListByExamId(id);
//				var correctAnswers = questions.Where(x => x.UserAnswer == x.CorrectAnswer).Where(x => x.UserAnswer != 0).ToList();
//				decimal score = ((decimal)correctAnswers.Count() / questions.Count()) * 100;

//				var examFinishReponse = new ExamResultDto
//				{
//					ExamId = id,
//					PassMark = passMark,
//					Score = Math.Round(score, 2),
//					IsPassed = score >= passMark ? true : false,
//				};

//				return Ok(examFinishReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpGet("applicant-profile/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ApplicantProfile>), 200)]
//		public async Task<IActionResult> GetApplicantProfile(int id)
//		{
//			try
//			{
//				var applicant = await _applicantService.GetById(id);
//				var applicantSchedule = await _applicantExamScheduleService.GetOpenByApplicantId(id);
//				if (applicantSchedule.Data == null)
//				{
//					return BadRequest(new { message = "You don't have an open exam schedule" });
//				}

//				int licenseTypeId = applicant.Data.LicenseTypeId;
//				if (applicantSchedule.Data.LicenseTypeId != 0)
//					licenseTypeId = applicantSchedule.Data.LicenseTypeId;

//				var examStartReponse = new ApplicantProfile
//				{

//					ApplicantId = applicant.Data.ApplicantId,
//					FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//					ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//					LicenseType = _licenseTypeService.GetById(licenseTypeId).Result.Data.Name
//				};

//				return Ok(examStartReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpGet("applicant-profile-exam/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ApplicantProfile>), 200)]
//		public async Task<IActionResult> GetApplicantProfileByExamId(int id)
//		{
//			try
//			{
//				// Get the exam by its ID
//				var exam = await _examService.GetById(id);

//				// Get the applicant data from the exam
//				var applicant = await _applicantService.GetById(exam.Data.ApplicantId);

//				// Get the primary license type of the applicant
//				var licenseType = await _licenseTypeService.GetById(applicant.Data.LicenseTypeId);

//				//// Get any additional licenses for the applicant (returns a list)
//				//var additionalLicenses = await _AddtionalService.GetApplicantAdditionalLicenses(applicant.Data.ApplicantId);

//				//// Determine which LicenseTypeId to use
//				//int licenseTypeIdToUse = applicant.Data.LicenseTypeId;

//				//// If there's an additional license, use its LicenseTypeId
//				//if (additionalLicenses != null && additionalLicenses.Any())
//				//{
//				//    // Choose the first additional license's LicenseTypeId (or modify this logic as needed)
//				//    var additionalLicense = additionalLicenses.FirstOrDefault(); // Get the first additional license, if any
//				//    if (additionalLicense != null && additionalLicense.LicenseTypeId!=0)
//				//    {
//				//        licenseTypeIdToUse = additionalLicense.LicenseTypeId;
//				//    }
//				//}

//				// Fetch the LicenseType data for the determined LicenseTypeId
//				int licenseTypeId = applicant.Data.LicenseTypeId;
//				if (exam.Data.LicenseTypeId != 0)
//					licenseTypeId = exam.Data.LicenseTypeId;

//				var selectedLicenseType = await _licenseTypeService.GetById(licenseTypeId);

//				// Prepare the response with the selected LicenseType
//				var examStartResponse = new ApplicantProfile
//				{
//					TimeDurationInMinute = exam.Data.Step, // exam settings (step duration)
//					ApplicantId = applicant.Data.ApplicantId,
//					FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//					ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//					LicenseType = selectedLicenseType?.Data?.Name ?? "0", // Use the selected LicenseType name
//					ThoeryExamType = exam.Data.ThoeryExamType
//				};

//				return Ok(examStartResponse);
//			}
//			catch (Exception ex)
//			{
//				// Handle any errors
//				return BadRequest($"An error occurred: {ex.Message}");
//			}



//		}
//	}



//	public class ExamAnswerDto
//	{
//		public int ExamDetailId { get; set; }
//		public int? UserAnswer { get; set; }
//		public int? Minutes { get; set; }
//	}
//	public class ExamResultDto
//	{
//		public int ExamId { get; set; }
//		public decimal Score { get; set; }
//		public bool IsPassed { get; set; }
//		public decimal PassMark { get; set; }
//	}
//	public class ApplicantProfile
//	{
//		public int ApplicantId { get; set; }
//		public string? FullName { get; set; }
//		public string? ApplicantPhoto { get; set; }
//		public string LicenseType { get; set; }
//		public int TimeDurationInMinute { get; set; }
//		public ThoeryExamType ThoeryExamType { get; set; }
//	}
//}


// exam start with approval..... 
//using AutoMapper;
//using Azure.Core;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
//using DAV.Application.Dtos.LMS.ExaminationDtos;
//using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
//using DAV.Application.Dtos.VMS;
//using DAV.Application.Services.AuthServices;
//using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
//using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
//using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
//using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
//using DAV.Application.Services.LMSSrvices.ExaminationService;
//using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
//using DAV.Application.Services.LMSSrvices.ExamSettinginationService;
//using DAV.Application.Services.VMSServices;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Models.LMS.ApplicantRegistration;
//using DAV.Domain.Models.LMS.Examination;
//using DAV.Domain.Models.LMS.Examination.Schedule;
//using DAV.Infrastructure.Migrations;
//using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
//using Humanizer;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Identity.Client;
//using System.Net;
//using System.Net.NetworkInformation;
//using System.Net.Sockets;
//using Language = DAV.Domain.Models.LMS.Examination.Language;
//using ThoeryExamType = DAV.Domain.Models.LMS.Examination.ThoeryExamType;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Linq;
//using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
//using System.Collections.Generic;

//namespace DAV.API.Controllers.LMSController
//{
//	[Route("api/exam-start")]
//	[ApiController]
//	public class ExamStartController : ControllerBase
//	{
//		private readonly IApplicantService _applicantService;
//		private readonly IQuestionService _questionService;
//		private readonly IExamService _examService;
//		private readonly IExamDetailService _examDetailService;
//		private readonly IExamScheduleService _examScheduleService;
//		private readonly IApplicantExamScheduleService _applicantExamScheduleService;
//		private readonly IExamSettingService _examSettingService;
//		private readonly IExamSettingCategoryService _examSettingCategoryService;
//		private readonly IApplicantAdditionalLicenseService _AddtionalService;
//		private readonly ILicenseLevelService _licenseLevelService;
//		private readonly ILicenseTypeService _licenseTypeService;
//		private readonly IExamPlaceService _examPlaceService;
//		private readonly IGlobalOperationLogService _log;
//		private readonly IUserService _user;

//		public ExamStartController(
//			IApplicantService applicantService,
//			IQuestionService questionService,
//			IExamService examService,
//			IExamDetailService examDetailService,
//			IExamScheduleService examScheduleService,
//			IApplicantExamScheduleService applicantExamScheduleService,
//			IExamSettingService examSettingService,
//			IExamSettingCategoryService examSettingCategoryService,
//			ILicenseLevelService licenseLevelService,
//			ILicenseTypeService licenseTypeService,
//			IExamPlaceService examPlaceService,
//			IApplicantAdditionalLicenseService additionalService, IUserService user, IGlobalOperationLogService globalOperationLogService
//			)
//		{
//			_applicantService = applicantService;
//			_questionService = questionService;
//			_examService = examService;
//			_examDetailService = examDetailService;
//			_examScheduleService = examScheduleService;
//			_applicantExamScheduleService = applicantExamScheduleService;
//			_examSettingService = examSettingService;
//			_examSettingCategoryService = examSettingCategoryService;
//			_licenseLevelService = licenseLevelService;
//			_licenseTypeService = licenseTypeService;
//			_examPlaceService = examPlaceService;
//			_AddtionalService = additionalService;
//			_user = user; ;
//			_log = globalOperationLogService;
//		}

//		[HttpGet]
//		[ProducesResponseType(typeof(List<ExamStartDto>), 200)]
//		public async Task<IActionResult> GetAll()
//		{
//			var examQuestions = new List<ExamStartDto>();
//			var languages = await _questionService.GetList();

//			return Ok(examQuestions);
//		}

//		[HttpPost("start")]
//		[ProducesResponseType(typeof(ApiItemResponse<ExamStartResponseDto>), 200)]
//		public async Task<IActionResult> StartExam([FromBody] ExamStartRequestDto request)
//		{
//			try
//			{

//				var applicantSchedule = await _applicantExamScheduleService.GetOpenByApplicantId(request.ApplicantId);
//				if (applicantSchedule.Data == null)
//				{
//					return BadRequest(new { message = "You don't have an open exam schedule" });
//				}

//				if (applicantSchedule.Data != null)
//				{
//					if (applicantSchedule.Data.Status == ScheduleStatus.Expired)
//					{
//						return BadRequest(new { message = "Exam schedule is expired already" });
//					}
//				}

//				var applicant = await _applicantService.GetById(request.ApplicantId);

//				var examSchedule = await _examScheduleService.GetById(applicantSchedule.Data.ExamScheduleId);
//				if (examSchedule.Data == null)
//				{
//					return BadRequest(new { message = "Exam schedule not found" });
//				}

//				if (examSchedule.Data != null)
//				{
//					DateTime dateTimeToCheck = examSchedule.Data.ExamDate.Add(examSchedule.Data.StartTime.GetValueOrDefault(TimeOnly.MinValue).ToTimeSpan());
//					TimeSpan timeDifference = DateTime.Now - dateTimeToCheck;
//					if (timeDifference.TotalHours > 48)
//					{
//						#region expire applicant exam schedule
//						ApplicantExamScheduleDto applicantExamScheduleDto = applicantSchedule.Data;
//						applicantExamScheduleDto.Status = ScheduleStatus.Expired;
//						var updateExamScheduleDto = await _applicantExamScheduleService.Edit(applicantExamScheduleDto);
//						#endregion
//						return BadRequest(new { message = "Exam schedule is expired " });
//					}

//				}

//				var examSetting = await _examSettingService.GetList();
//				var examCatSetting = await _examSettingCategoryService.GetListByLicenseTypeId(applicant.Data.LicenseTypeId);

//				var currentTime = TimeOnly.FromDateTime(DateTime.Now);
//				var duration = examSetting?.FirstOrDefault()?.TimeDurationInMinute ?? 0;
//				#region check if user took trial exam
//				// Check if a trial exam already exists for the applicant
//				var trialExamResponse = await _examService.GetApplicantTrialExamByScheduleId(request.ApplicantId);

//				if (trialExamResponse.Data != null)
//				{
//					// If the trial exam exists and is new, return the existing exam start response
//					if (trialExamResponse.Data.ExamStatus == ExamStatus.New)
//					{
//						var examStartResponse = new ExamStartResponseDto
//						{
//							ExamId = trialExamResponse.Data.ExamId,
//							ApplicantId = applicant.Data.ApplicantId,
//							FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//							ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//							Language = request.Language,
//							LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//							ThoeryExamType = trialExamResponse.Data.ThoeryExamType,
//						};

//						return Ok(examStartResponse);
//					}
//				}
//				else
//				{
//					// No trial exam found, so create a new trial exam
//					var trialExamDto = new ExamDto
//					{
//						ExamPlaceId = examSchedule.Data.ExamPlaceId,
//						ExamDate = examSchedule.Data.ExamDate,
//						Score = 0,
//						Step = 0,
//						ExamDuration = duration,
//						ExamStartingTime = currentTime,
//						ExamEndingTime = currentTime.AddMinutes(duration),
//						ExamStatus = ExamStatus.New,
//						ThoeryExamType = ThoeryExamType.TrialExam,
//						ApplicantId = request.ApplicantId,
//						ApplicantExamScheduleId = applicantSchedule.Data.ApplicantExamScheduleId,
//					};

//					// Create the trial exam
//					var trialExamCreationResult = await _examService.Create(trialExamDto);

//					// Fetch the created trial exam
//					var createdTrialExam = await _examService.GetApplicantTrialExamByScheduleId(request.ApplicantId);

//					if (createdTrialExam.Data == null || createdTrialExam.Data.ExamId == 0)
//					{
//						return BadRequest(new { message = "Trial exam retrieval failed after creation." });
//					}

//					// Select trial questions
//					var selectedTrialQuestions = new List<SelectedQuestionDto>();
//					int numOfTrialQ = 10;
//					var qInCategory = await _questionService.GetByLicenseId(applicant.Data.Language, applicant.Data.LicenseTypeId);

//					var qInCat = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer })
//						.ToList();

//					var rnd = new Random();
//					var shuffledQuestions = qInCat.OrderBy(x => rnd.Next()).ToList();
//					var selectedQInCat = shuffledQuestions.Take(numOfTrialQ).ToList();

//					selectedTrialQuestions.AddRange(selectedQInCat.Select(q => new SelectedQuestionDto { QuestionId = q.QuestionId, Answer = q.Answer }));

//					// Create exam details for each selected question
//					foreach (var question in selectedTrialQuestions)
//					{
//						var examDetailDto = new ExamDetailDto
//						{
//							ExamId = createdTrialExam.Data.ExamId,  // Use the newly created trial exam ID
//							QuestionId = question.QuestionId,
//							CorrectAnswer = question.Answer,
//							UserAnswer = 0,  // Default to 0 (user hasn't answered yet)
//						};

//						try
//						{
//							var examDetail = await _examDetailService.Create(examDetailDto);

//							if (examDetail != null)
//							{
//							}
//							else
//							{
//							}
//						}
//						catch (Exception ex)
//						{
//							// Log the error if there's any failure during ExamDetail creation
//						}
//					}

//					// Return the exam start response
//					var examStartResponse = new ExamStartResponseDto
//					{
//						ExamId = createdTrialExam.Data.ExamId,
//						ApplicantId = applicant.Data.ApplicantId,
//						FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//						ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//						Language = request.Language,
//						LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//						ThoeryExamType = createdTrialExam.Data.ThoeryExamType,
//					};

//					return Ok(examStartResponse);
//				}
//				#endregion



//				var realExam = await _examService.GetApplicantExamByScheduleId(request.ApplicantId, applicantSchedule.Data.ApplicantExamScheduleId);
//				int licenseTypeId = applicantSchedule.Data.LicenseTypeId != 0 ? applicantSchedule.Data.LicenseTypeId : applicant.Data.LicenseTypeId;

//				if (realExam.Data == null)
//				{
//					var newExamDto = new ExamDto
//					{
//						ExamDate = applicantSchedule.Data.CreatedDate,
//						ExamStatus = ExamStatus.New,
//						IsRequestSent = true,
//						IsApproved = false,
//						ExamPlaceId = examSchedule.Data.ExamPlaceId,
//						Score = 0,
//						Step = duration,
//						ExamDuration = duration,
//						ExamStartingTime = currentTime,
//						ExamEndingTime = currentTime.AddMinutes(duration),
//						ThoeryExamType = ThoeryExamType.RealExam,
//						ApplicantId = request.ApplicantId,
//						ApplicantExamScheduleId = applicantSchedule.Data.ApplicantExamScheduleId,
//						LicenseTypeId = licenseTypeId,
//						RequestDate = DateTime.Now
//					};
//					await _examService.Create(newExamDto);
//					return BadRequest(new { message = "Your exam request has been created. Please wait for approval." });
//				}

//				if (!realExam.Data.IsRequestSent || !realExam.Data.IsApproved)
//				{
//					return BadRequest(new { message = "Your exam request is pending approval. Please wait before starting the exam." });
//				}

//				realExam.Data.ExamDuration = duration;
//				realExam.Data.ExamStartingTime = currentTime;
//				realExam.Data.ExamEndingTime = currentTime.AddMinutes(duration);
//				await _examService.Edit(realExam.Data);

//				//if (realExam.Data.ExamStatus == ExamStatus.New)
//				//{
//				//	return Ok(new ExamStartResponseDto
//				//	{
//				//		ExamId = realExam.Data.ExamId,
//				//		ApplicantId = applicant.Data.ApplicantId,
//				//		FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//				//		ApplicantPhoto = applicant.Data.ApplicantPhoto,
//				//		Language = request.Language,
//				//		LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//				//		ThoeryExamType = realExam.Data.ThoeryExamType
//				//	});
//				//}

//				var selectedQuestions = new List<SelectedQuestionDto>();
//				int totalQ = examCatSetting.Sum(x => x.NumberOfQuestion);

//				foreach (var cat in examCatSetting)
//				{
//					var qInCategory = await _questionService.GetByCategoryLicenseId(cat.QuestionCategoryId, applicant.Data.Language, licenseTypeId);
//					var shuffledQuestions = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer })
//						.OrderBy(x => new Random().Next()).Take(cat.NumberOfQuestion).ToList();
//					selectedQuestions.AddRange(shuffledQuestions);
//				}

//				if (selectedQuestions.Count < totalQ)
//				{
//					int difference = totalQ - selectedQuestions.Count;
//					var qInCategory = await _questionService.GetByLicenseId(applicant.Data.Language, licenseTypeId);
//					var shuffledQuestions = qInCategory
//						.Select(x => new SelectedQuestionDto { QuestionId = x.QuestionId, Answer = x.Answer })
//						.OrderBy(x => new Random().Next()).Take(difference).ToList();
//					selectedQuestions.AddRange(shuffledQuestions);
//				}

//				var createExam = await _examService.GetApplicantCreatedExamByScheduleId(request.ApplicantId, applicantSchedule.Data.ApplicantExamScheduleId);
//				if (createExam.Data != null)
//				{
//					foreach (var question in selectedQuestions)
//					{
//						var examDetailDto = new ExamDetailDto
//						{
//							ExamId = createExam.Data.ExamId,
//							QuestionId = question.QuestionId,
//							CorrectAnswer = question.Answer,
//							UserAnswer = 0,
//						};
//						await _examDetailService.Create(examDetailDto);
//					}

//					return Ok(new ExamStartResponseDto
//					{
//						ExamId = createExam.Data.ExamId,
//						ApplicantId = applicant.Data.ApplicantId,
//						FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//						ApplicantPhoto = applicant.Data.ApplicantPhoto,
//						Language = request.Language,
//						LicenseType = _licenseTypeService.GetById(applicant.Data.LicenseTypeId).Result.Data.Name,
//						ThoeryExamType = createExam.Data.ThoeryExamType
//					});
//				}
//				string preparedUserName = User?.Identity?.Name ?? string.Empty;
//				var user = await _user.GetByUserName(preparedUserName);
//				preparedUserName = user.UserName;

//				string ipAddress = GetUserIp(HttpContext);

//				await _log.Create(new GlobalOperationLogDto
//				{
//					UserName = preparedUserName,
//					IpAddress = ipAddress,
//					Description = $"User Applicant with ID {applicant.Data.ApplicantId} started the exam on {applicant.Data.Date}.",
//					Module = (Application.Dtos.VMS.Modules)Modules.TrafficManagment,
//					Status = "Success",
//					TimeAccessed = DateTime.Now,
//					Type = "Applicant took theory exam"
//				});


//				return BadRequest(new { message = "Exam creation error." });
//			}
//			catch (Exception ex)
//			{
//				return BadRequest(new { message = ex.Message });
//			}
//		}

//		private string GetUserIp(HttpContext context)
//		{
//			string? ip = null;

//			var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
//			if (!string.IsNullOrEmpty(xForwardedFor))
//			{
//				ip = xForwardedFor.Split(',')
//					.Select(entry => entry.Trim())
//					.FirstOrDefault(entry => !string.IsNullOrEmpty(entry));
//			}

//			if (string.IsNullOrEmpty(ip))
//			{
//				var remoteIp = context.Connection.RemoteIpAddress;
//				if (remoteIp != null)
//				{
//					string remoteIpString = remoteIp.MapToIPv4().ToString();

//					if (IPAddress.IsLoopback(remoteIp))
//					{
//						return "Unknown";
//					}

//					ip = remoteIpString;
//				}
//			}

//			return !string.IsNullOrEmpty(ip) && IPAddress.TryParse(ip, out _) ? ip : "Unknown";
//		}



//		[HttpGet("pending-requests")]
//		[ProducesResponseType(typeof(ApiDetailResponse<ExamDto>), 200)]
//		public async Task<IActionResult> GetPendingRequests()
//		{
//			var response = await _examService.GetPendingRequests();
//			return Ok(response);
//		}
//		[HttpPost("approve/{examId}")]
//		[ProducesResponseType(typeof(SuccessResponse<ExamDto>), 200)]
//		public async Task<IActionResult> ApproveExam(int examId)
//		{
//			var response = await _examService.ApproveExam(examId);
//			return response.Success ? Ok(response) : BadRequest(response);
//		}

//		[HttpPost]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> Post([FromBody] ExamAnswerDto dto)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}
//			try
//			{
//				// var response = await _questionService.Create(dto);
//				return CreatedAtRoute("", new { id = 7 }, null);
//			}
//			catch (Exception)
//			{
//				throw;
//			}
//		}

//		[HttpGet("registration-verify/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<NextQuestionDto>), 200)]
//		public async Task<IActionResult> VerifyApplicant(int id)
//		{
//			try
//			{
//				var response = await _applicantService.GetById(id);
//				return Ok(response);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpPost("answer-question")]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> AnswerPost([FromBody] ExamAnswerDto examAnswer)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}

//			try
//			{
//				var response = await _examDetailService.GetById(examAnswer.ExamDetailId);

//				if (response.Data == null)
//				{
//					return NotFound(new { message = "ExamDetail not found." });
//				}

//				ExamDetailDto dto = new()
//				{
//					ExamDetailId = response.Data.ExamDetailId,
//					ExamId = response.Data.ExamId,
//					UserAnswer = examAnswer.UserAnswer,
//					QuestionId = response.Data.QuestionId,
//					CorrectAnswer = response.Data.CorrectAnswer,
//				};

//				var editResponse = await _examDetailService.Edit(dto);

//				// Update the exam with the elapsed minutes (if provided)
//				if (examAnswer.Minutes != null)
//				{
//					var examdetailResponse = await _examDetailService.GetById(examAnswer.ExamDetailId);
//					var examResponse = await _examService.GetById(examdetailResponse.Data.ExamId);
//					ExamDto examDto = examResponse.Data;
//					examDto.Step = (int)examAnswer.Minutes;  // Store the elapsed time
//					var updateExam = await _examService.Edit(examDto);
//				}

//				return CreatedAtRoute("", new { id = editResponse.Id }, editResponse); // Return the updated ExamDetail
//			}
//			catch (Exception ex)
//			{
//				// Log or handle the exception as needed
//				return StatusCode(500, new { message = "An error occurred while processing your request." });
//			}
//		}

//		[HttpPost("finish-exam")]
//		[ProducesResponseType(typeof(ResultMessageDto), 201)]
//		[ProducesResponseType(typeof(ExamAnswerDto), 200)]
//		public async Task<IActionResult> FininshAnswerPost([FromBody] ExamAnswerDto examAnswer)
//		{
//			if (!ModelState.IsValid)
//			{
//				return BadRequest(ModelState);
//			}
//			try
//			{
//				var examSetting = await _examSettingService.GetList();
//				decimal passMark = examSetting.FirstOrDefault().PassMark;
//				var examdetailresponse = await _examDetailService.GetById(examAnswer.ExamDetailId);
//				var questions = await _examDetailService.GetListByExamId(examdetailresponse.Data.ExamId);
//				var correctAnswers = questions.Where(x => x.UserAnswer == x.CorrectAnswer).Where(x => x.UserAnswer != 0).ToList();
//				decimal score = ((decimal)correctAnswers.Count() / questions.Count()) * 100;


//				#region update exam status
//				var examResponse = await _examService.GetById(examdetailresponse.Data.ExamId);
//				ExamDto examDto = examResponse.Data;
//				examDto.Score = score;
//				examDto.ExamStatus = score >= passMark ? ExamStatus.Pass : ExamStatus.Fail;
//				var updateExam = await _examService.Edit(examDto);
//				#endregion
//				if (examResponse.Data.ThoeryExamType == ThoeryExamType.RealExam)
//				{
//					#region close applicant exam schedule
//					var appScheduleResponse = await _applicantExamScheduleService.GetById(examResponse.Data.ApplicantExamScheduleId);
//					ApplicantExamScheduleDto applicantExamScheduleDto = appScheduleResponse.Data;
//					applicantExamScheduleDto.Status = ScheduleStatus.Close;
//					var updateExamScheduleDto = await _applicantExamScheduleService.Edit(applicantExamScheduleDto);
//					#endregion
//				}
//				var examFinishReponse = new ExamResultDto
//				{
//					ExamId = examdetailresponse.Data.ExamId,
//					PassMark = passMark,
//					Score = Math.Round(score, 2),
//					IsPassed = score >= passMark ? true : false,
//				};




//				string preparedUserName = User?.Identity?.Name ?? string.Empty;
//				var user = await _user.GetByUserName(preparedUserName);
//				preparedUserName = user.UserName;

//				string ipAddress = GetUserIp(HttpContext);
//				await _log.Create(new GlobalOperationLogDto
//				{
//					UserName = preparedUserName,
//					IpAddress = ipAddress,
//					Description = $"User  Applicant with id {examDto.ApplicantId} Start Exam with {examDto.ExamStartingTime} time and   Finsh Exam with this Time {examDto.ExamEndingTime}",
//					Module = (Application.Dtos.VMS.Modules)Modules.TrafficManagment,
//					Status = "Success",
//					//MacAddress = macAddress,
//					TimeAccessed = DateTime.Now,
//					Type = "the Applicant took this Thoery exam type "
//				});

//				return Ok(examFinishReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}









//		[HttpGet("exam-result/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ExamResultDto>), 200)]
//		public async Task<IActionResult> GetExamResult(int id)
//		{
//			try
//			{
//				var examSetting = await _examSettingService.GetList();
//				decimal passMark = examSetting.FirstOrDefault().PassMark;
//				var questions = await _examDetailService.GetListByExamId(id);
//				var correctAnswers = questions.Where(x => x.UserAnswer == x.CorrectAnswer).Where(x => x.UserAnswer != 0).ToList();
//				decimal score = ((decimal)correctAnswers.Count() / questions.Count()) * 100;

//				var examFinishReponse = new ExamResultDto
//				{
//					ExamId = id,
//					PassMark = passMark,
//					Score = Math.Round(score, 2),
//					IsPassed = score >= passMark ? true : false,
//				};

//				return Ok(examFinishReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpGet("applicant-profile/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ApplicantProfile>), 200)]
//		public async Task<IActionResult> GetApplicantProfile(int id)
//		{
//			try
//			{
//				var applicant = await _applicantService.GetById(id);
//				var applicantSchedule = await _applicantExamScheduleService.GetOpenByApplicantId(id);
//				if (applicantSchedule.Data == null)
//				{
//					return BadRequest(new { message = "You don't have an open exam schedule" });
//				}

//				int licenseTypeId = applicant.Data.LicenseTypeId;
//				if (applicantSchedule.Data.LicenseTypeId != 0)
//					licenseTypeId = applicantSchedule.Data.LicenseTypeId;

//				var examStartReponse = new ApplicantProfile
//				{

//					ApplicantId = applicant.Data.ApplicantId,
//					FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//					ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//					LicenseType = _licenseTypeService.GetById(licenseTypeId).Result.Data.Name
//				};

//				return Ok(examStartReponse);
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}

//		[HttpGet("applicant-profile-exam/{id}")]
//		[ProducesResponseType(typeof(ApiItemResponse<ApplicantProfile>), 200)]
//		public async Task<IActionResult> GetApplicantProfileByExamId(int id)
//		{
//			try
//			{
//				// Get the exam by its ID
//				var exam = await _examService.GetById(id);

//				// Get the applicant data from the exam
//				var applicant = await _applicantService.GetById(exam.Data.ApplicantId);

//				// Get the primary license type of the applicant
//				var licenseType = await _licenseTypeService.GetById(applicant.Data.LicenseTypeId);

//				//// Get any additional licenses for the applicant (returns a list)
//				//var additionalLicenses = await _AddtionalService.GetApplicantAdditionalLicenses(applicant.Data.ApplicantId);

//				//// Determine which LicenseTypeId to use
//				//int licenseTypeIdToUse = applicant.Data.LicenseTypeId;

//				//// If there's an additional license, use its LicenseTypeId
//				//if (additionalLicenses != null && additionalLicenses.Any())
//				//{
//				//    // Choose the first additional license's LicenseTypeId (or modify this logic as needed)
//				//    var additionalLicense = additionalLicenses.FirstOrDefault(); // Get the first additional license, if any
//				//    if (additionalLicense != null && additionalLicense.LicenseTypeId!=0)
//				//    {
//				//        licenseTypeIdToUse = additionalLicense.LicenseTypeId;
//				//    }
//				//}

//				// Fetch the LicenseType data for the determined LicenseTypeId
//				int licenseTypeId = applicant.Data.LicenseTypeId;
//				if (exam.Data.LicenseTypeId != 0)
//					licenseTypeId = exam.Data.LicenseTypeId;

//				var selectedLicenseType = await _licenseTypeService.GetById(licenseTypeId);

//				// Prepare the response with the selected LicenseType
//				var examStartResponse = new ApplicantProfile
//				{
//					TimeDurationInMinute = exam.Data.Step, // exam settings (step duration)
//					ApplicantId = applicant.Data.ApplicantId,
//					FullName = $"{applicant.Data.FirstName} {applicant.Data.MiddleName} {applicant.Data.LastName}",
//					ApplicantPhoto = $"{applicant.Data.ApplicantPhoto}",
//					LicenseType = selectedLicenseType?.Data?.Name ?? "0", // Use the selected LicenseType name
//					ThoeryExamType = exam.Data.ThoeryExamType
//				};

//				return Ok(examStartResponse);
//			}
//			catch (Exception ex)
//			{
//				// Handle any errors
//				return BadRequest($"An error occurred: {ex.Message}");
//			}



//		}
//	}



//	public class ExamAnswerDto
//	{
//		public int ExamDetailId { get; set; }
//		public int? UserAnswer { get; set; }
//		public int? Minutes { get; set; }
//	}
//	public class ExamResultDto
//	{
//		public int ExamId { get; set; }
//		public decimal Score { get; set; }
//		public bool IsPassed { get; set; }
//		public decimal PassMark { get; set; }
//	}
//	public class ApplicantProfile
//	{
//		public int ApplicantId { get; set; }
//		public string? FullName { get; set; }
//		public string? ApplicantPhoto { get; set; }
//		public string LicenseType { get; set; }
//		public int TimeDurationInMinute { get; set; }
//		public ThoeryExamType ThoeryExamType { get; set; }
//	}
//}