using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
	public class ExamService : IExamService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IExamRepository _examRepository;
		//private readonly IApplicantRepository _ApplicantRepository;
		//private readonly IQuestionRepository _questionRepository;
		//private readonly IExamDetailRepository _examDetailRepository;

		public ExamService(IUnitOfWork unitOfWork, IMapper mapper, IExamRepository examRepository

			//IApplicantRepository applicantRepository,
			//IQuestionRepository questionRepository,
			//IExamDetailRepository examDetailRepository


			)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_examRepository = examRepository;
			//_ApplicantRepository = applicantRepository;
			//_questionRepository = questionRepository;
			//_examDetailRepository = examDetailRepository;
			
		}


		public async Task<ResultMessageDto> Create(ExamDto dto)//  public Task<ApiItemResponse<ExamDto>> Create(ExamDto examDto)
		{
			var f = _mapper.Map<Exam>(dto);
			await _unitOfWork.ExamRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.ExamRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.ExamRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(ExamDto dto)
		{
			var ac = await _unitOfWork.ExamRepository.GetByIdAsync(dto.ExamId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.ExamRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamId };
		}

		public async Task<ApiItemResponse<ExamDto>> GetAll(Pageable pageable)
		{

			var items = await _examRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<ExamDto>
			{
				Data = _mapper.Map<List<ExamDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}
		public async Task<List<ExamDto>> GetFiltered(ExamResultSearchDto searchDto)
		{
			// Use the repository method to get the filtered results
			var entities = await _examRepository.GetFilteredAsync(searchDto);

			// Filter and sort the exams by RealExam type
			var sortedExams = entities.Where(x => x.ThoeryExamType == ThoeryExamType.RealExam)
									  .OrderByDescending(x => x.ExamId)
									  .ToList();

			// Map the filtered and sorted exams to ExamDto
			var examDtos = _mapper.Map<List<ExamDto>>(sortedExams);

			// Fetch the applicant's full name and update the DTO
			foreach (var exam in examDtos)
			{
				var applicant = await _unitOfWork.ApplicantRepository.GetByIdAsync(exam.ApplicantId);
				if (applicant != null)
				{
					exam.FullNames = $"{applicant.FirstName} {applicant.MiddleName} {applicant.LastName}";
				}
			}

			// Return the mapped list of ExamDto objects
			return examDtos;
		}

		public async Task<List<ExamDto>> GetExamByDateRange(DateTime from, DateTime to)
		{
			var exams = await _unitOfWork.ExamRepository.GetAsync();
			var sortedExams = exams.AsQueryable().Where(x => x.ExamDate >=from && x.ExamDate<=to);
			return _mapper.Map<List<ExamDto>>(sortedExams);
		}

        public async Task<IReadOnlyList<ExamDto>> GetList()
        {
            var list = _mapper.Map<List<ExamDto>>(await _unitOfWork.ExamRepository.GetAsync());

            var filteredList = list
                .Where(e => e.RequestDate >= DateTime.UtcNow.AddDays(-1) // Less than 1 day old
                         && e.IsRequestSent
                         && !e.IsApproved)
                .ToList();

            return filteredList;
        }
        public async Task<IReadOnlyList<ExamDto>> GetApprovedList()
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-8).Date;
            var exams = await _unitOfWork.ExamRepository.GetApprovedExamsAsync(cutoffDate);
            return _mapper.Map<List<ExamDto>>(exams);
        }
        public async Task<IReadOnlyList<ExamDto>> GetRealExamList()
		{          
			var exams = await _unitOfWork.ExamRepository.GetAsync();
			var sortedExams = exams.AsQueryable().Where(x => x.ThoeryExamType == ThoeryExamType.RealExam).OrderByDescending(x => x.ExamId);
			return _mapper.Map<List<ExamDto>>(sortedExams);
		}

		public async Task<ApiDetailResponse<ExamDto>> GetById(int id)
		{
			var item = await _unitOfWork.ExamRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ExamDto>> GetApplicantExamByScheduleId(int applicantId, int scheduleid)
		{
            var spec = new BaseSpecification<Exam>(
    u => u.ApplicantId == applicantId
    && u.ApplicantExamScheduleId == scheduleid
    && u.ThoeryExamType == ThoeryExamType.RealExam // Compare directly with the enum value
      

            );
            var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ExamDto>> GetApplicantCreatedExamByScheduleId(int applicantId, int scheduleid)
		{
			var spec = new BaseSpecification<Exam>(u => u.ApplicantId == applicantId && u.ApplicantExamScheduleId == scheduleid && u.ThoeryExamType == ThoeryExamType.RealExam && u.ExamStatus==ExamStatus.New);
			var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ExamDto>> GetApplicantCreatedTrialExamByScheduleId(int applicantId, int scheduleid)
		{
			var spec = new BaseSpecification<Exam>(u => u.ApplicantId == applicantId && u.ApplicantExamScheduleId == scheduleid && u.ThoeryExamType == ThoeryExamType.TrialExam && u.ExamStatus == ExamStatus.New);
			var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ExamDto>> GetApplicantTrialExamByScheduleId(int applicantId)
		{
			var spec = new BaseSpecification<Exam>(u => u.ApplicantId == applicantId && u.ThoeryExamType == ThoeryExamType.TrialExam);
			var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ExamDto>> GetByApplicantId(int id)
		{
			var spec = new BaseSpecification<Exam>(u => u.ApplicantId == id && u.ExamStatus == ExamStatus.New);
			var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ExamDto>
			{
				Data = _mapper.Map<ExamDto>(item)
			};

			return apiItemResponse;
		}
		

		public async Task<IReadOnlyList<ExamDto>> GetLastPassExamById(int id)
		{
			var exams = await _unitOfWork.ExamRepository.GetAsync();
			var sortedExams = exams.AsQueryable().Where(x => x.ApplicantId == id && x.ThoeryExamType == ThoeryExamType.RealExam && x.ExamStatus == ExamStatus.Pass).OrderByDescending(x => x.ExamId);
			return _mapper.Map<List<ExamDto>>(sortedExams);
		}
        public async Task<IReadOnlyList<ExamDto>> GetAllFailExamById(int id)
        {
            var exams = await _unitOfWork.ExamRepository.GetAsync();
            var sortedExams = exams.AsQueryable().Where(x => x.ApplicantId == id && x.ThoeryExamType == ThoeryExamType.RealExam && x.ExamStatus == ExamStatus.Fail).OrderByDescending(x => x.ExamId);
            return _mapper.Map<List<ExamDto>>(sortedExams);
        }

        public async Task<IReadOnlyList<ExamDto>> GetApplicantExamByLicenseTypeId(int applicantId, int licenseType)
        {
            var exams = await _unitOfWork.ExamRepository.GetAsync();
            var sortedExams = exams.AsQueryable().Where(x => x.ApplicantId == applicantId && x.LicenseTypeId== licenseType && x.ThoeryExamType == ThoeryExamType.RealExam).OrderByDescending(x => x.ExamId);
            return _mapper.Map<List<ExamDto>>(sortedExams);
        }

        public async Task<ApiDetailResponse<ExamDto>> GetPassExamByLicenseTypeId(int applicantId, int licenseType)
        {
            var spec = new BaseSpecification<Exam>(u => u.ApplicantId == applicantId && u.LicenseTypeId==licenseType && u.ThoeryExamType == ThoeryExamType.RealExam && u.ExamStatus == ExamStatus.Pass);
            var item = await _unitOfWork.ExamRepository.GetEntityWithSpec(spec);

            var apiItemResponse = new ApiDetailResponse<ExamDto>
            {
                Data = _mapper.Map<ExamDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<List<ExamDto>> GetApplicantExamHistoryAsync(int applicantId)
        {
            // Fetch exam history from the repository
            var exams = await _examRepository.GetExamHistoryByApplicantIdAsync(applicantId);

            // Map Exam entities to ExamDto
            var examDtos = exams.Select(e => new ExamDto
            {
                ExamId = e.ExamId,
                Score = e.Score,
                Step = e.Step,
                ExamStartingTime = e.ExamStartingTime,
                ExamStatus = e.ExamStatus,
                ExamDate = e.ExamDate
            }).ToList();

            return examDtos;
        }
		public async Task<ApiDetailResponse<List<ExamDto>>> GetPendingRequests()
		{
			try
			{
				var pendingExams = await _examRepository.GetPendingRequestsAsync();
				return new ApiDetailResponse<List<ExamDto>>
				{
					Success = true,
					Data = _mapper.Map<List<ExamDto>>(pendingExams)
				};
			}
			catch (Exception ex)
			{
				return new ApiDetailResponse<List<ExamDto>>
				{
					Success = false,
					Message = $"Error retrieving pending requests: {ex.Message}"
				};
			}
		}
        public async Task<List<Exam>> GetExamsByApplicantIdAsync(int applicantId)
        {
            return await _examRepository.GetExamsByApplicantIdAsync(applicantId);
        }
        public async Task<SuccessResponse<ExamDto>> ApproveExam(int examId)
		{
			try
			{
				var exam = await _examRepository.ApproveExamAsync(examId);
				if (exam == null)
				{
					throw new Exception("Exam not found"); // ✅ Throw exception instead of returning ErrorResponse
				}

				var examDto = _mapper.Map<ExamDto>(exam);
				return new SuccessResponse<ExamDto>(examDto); // ✅ Correct return type
			}
			catch (Exception ex)
			{
				throw new Exception($"Error approving exam: {ex.Message}"); // ✅ Throw exception
			}
		}
		public async Task<List<ExamDto>> GetAllExams()
		{
			try
			{
				// Get all exams from repository
				var exams = await _unitOfWork.ExamRepository.GetAsync();

				// Sort by exam date (newest first) and include necessary related data
				var sortedExams = exams
					.OrderByDescending(x => x.ExamDate)
					.ToList();

				// Map to DTOs
				return _mapper.Map<List<ExamDto>>(sortedExams);
			}
			catch (Exception ex)
			{
				//_logger.LogError(ex, "Error occurred while retrieving all practical exams");
				throw; // Re-throw to let the caller handle it
			}
		}
		//pu
		//
		//blic async Task<ExamStartDto> StartExamAsync(int applicantId, string language)
		//{
		//	var applicant = await _ApplicantRepository.GetByIdAsync(applicantId);
		//	if (applicant == null)
		//	{
		//		throw new Exception("Applicant not found");
		//	}

		//	var latestExam = await _examRepository.GetLatestExamByApplicantIdAsync(applicantId);
		//	if (latestExam == null)
		//	{
		//		latestExam = new Exam
		//		{
		//			ApplicantId = applicantId,
		//			ExamStartingTime = DateTime.UtcNow,
		//			ExamEndingTime = DateTime.UtcNow.AddHours(1),
		//			Difficulty = 0, // Example difficulty
		//			Step = 0,
		//			Score = 0,
		//			CreatedBy=string.Empty,
		//                  ExamPlace=string.Empty,
		//			//ExamSchedule=DateTime.Today,
		//			//ExamDetailId=examDetailId



		//		};
		//		latestExam = await _examRepository.CreateExamAsync(latestExam);

		//		var questions = await _questionRepository.GetQuestionsByLanguageAsync(language);
		//		foreach (var question in questions)
		//		{
		//			var examDetail = new ExamDetail
		//			{
		//				ExamId = latestExam.Id,
		//				QuestionId = question.Id,
		//				CorrectAnswer = question.CorrectAnswer
		//			};
		//			_context.ExamDetails.Add(examDetail); // Assuming _context is your DbContext
		//		}
		//		await _context.SaveChangesAsync();
		//	}

		//	var examDetails = await _examDetailRepository.GetExamDetailsByExamIdAsync(latestExam.Id);
		//	var currentDetail = examDetails.ElementAtOrDefault(latestExam.Step);

		//	return new ExamStartDto
		//	{
		//		ExamId = latestExam.Id,
		//		FullName = $"{applicant.FirstName} {applicant.MiddleName}",
		//		ProfilePicture = applicant.ProfilePicture,
		//		ExamStartingTime = latestExam.ExamStartingTime,
		//		//ExamEndingTime = latestExam.ExamEndingTime,

		//		//Difficulty = latestExam.Difficulty,
		//		Step = latestExam.Step,
		//		//Score = latestExam.Score,
		//		Language = language,
		//		QuestionText = currentDetail?.Question.Text,
		//		//Choices = currentDetail?.Question.Choices,
		//		CorrectAnswer = currentDetail?.CorrectAnswer,
		//		UserAnswer = currentDetail?.UserAnswer
		//	};
		//}
	}

    //Task<ApiItemResponse<ExamDto>> IExamService.GetAll(Pageable pageable)
    //{
    //    throw new NotImplementedException();
    //}

    //public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
    //{
    //    try
    //    {
    //        var ho = _lookUpRepository.GetAccidentCauses(language);
    //        var how = _mapper.Map<List<LookUpReadModel>>(ho);
    //        var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
    //        {
    //            Data = how
    //        };
    //        return apiItemResponse;
    //    }
    //    catch (Exception ex)
    //    {

    //        throw new Exception(ex.Message);
    //    }
    //}
}

