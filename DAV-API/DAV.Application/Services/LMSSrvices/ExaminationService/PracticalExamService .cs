using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class PracticalExamService : IPracticalExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPracticalExamRepository _practicalexamRepository;
        private readonly IUserService _userService;
        private readonly ILicenseService _LicenseService;
        private readonly ILicenseInjunctionService _LicenseInjunctionService;
        private readonly ILogger<PracticalExamService> _logger; // Add logger
        //private readonly IApplicantRepository _ApplicantRepository;
        //private readonly IQuestionRepository _questionRepository;
        //private readonly IExamDetailRepository _examDetailRepository;

        public PracticalExamService(IUnitOfWork unitOfWork, IMapper mapper, IPracticalExamRepository practicalexamRepository, IUserService userService, ILicenseService licenseService, ILicenseInjunctionService licenseInjunctionService, ILogger<PracticalExamService> logger

            //IApplicantRepository applicantRepository,
            //IQuestionRepository questionRepository,
            //IExamDetailRepository examDetailRepository


            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _practicalexamRepository = practicalexamRepository;
            _userService = userService;
            _LicenseInjunctionService = licenseInjunctionService;
            _LicenseService = licenseService;
            _logger = logger;
            //_ApplicantRepository = applicantRepository;
            //_questionRepository = questionRepository;
            //_examDetailRepository = examDetailRepository;

        }
        public async Task<IReadOnlyList<PracticalExamDto>> GetListS()
        {
            // Get the most recent records from the repository
            var recentApplicants = await _unitOfWork.PracticalExamRepository.GetMostRecent();

            // Map the entities to DTOs
            var list = _mapper.Map<IReadOnlyList<PracticalExamDto>>(recentApplicants);

            return list;
        }

        public async Task<ResultMessageDto> Create(PracticalExamDto dto)
        {
            try
            {
                // Step 1: Create the PracticalExam
                var practicalExam = _mapper.Map<PracticalExam>(dto);
                await _unitOfWork.PracticalExamRepository.CreateAsync(practicalExam);

                // Check if the practical exam creation was successful
                var response = new ResultMessageDto() { Message = "Practical exam created successfully!" };

                // Step 2: Check if the applicant passed
                if (dto.Score < 74 || dto.ExamStatus != ExamStatus.Pass)
                {
                    _logger.LogInformation("Applicant {ApplicantId} failed the practical exam. No injunction changes needed.", dto.ApplicantId);
                    return response;
                }

                _logger.LogInformation("Applicant {ApplicantId} passed with score {Score}", dto.ApplicantId, dto.Score);

                // Step 3: Get LicenseId using ApplicantId
                var licenseResponse = await _LicenseService.GetByApplicantId(dto.ApplicantId);
                if (licenseResponse?.Data == null)
                {
                    _logger.LogWarning("Applicant {ApplicantId} does not have a registered license.", dto.ApplicantId);
                    return new ResultMessageDto() { Message = "Applicant does not have a registered license." };
                }

                var license = licenseResponse.Data;
                int licenseId = license.LicenseId;
                _logger.LogInformation("Applicant {ApplicantId} has LicenseId {LicenseId}", dto.ApplicantId, licenseId);

                // Step 4: Get the most recent injunction for this license
                var injunctionsResponse = await _LicenseInjunctionService.GetByLicenseId(licenseId);
                if (injunctionsResponse?.Data == null || injunctionsResponse.Data == null)
                {
                    _logger.LogInformation("No injunctions found for LicenseId {LicenseId}. Practical exam recorded successfully.", licenseId);
                    return response;
                }

                // Find the most recent injunction
                var latestInjunction = injunctionsResponse.Data
                    .OrderByDescending(x => x.LicenseInjunctionId) // Order by the highest ID
                    .FirstOrDefault(); // Get the most recent (highest LicenseInjunctionId)

                if (latestInjunction == null || latestInjunction.InjunctionStatus != StatusOfInjunction.Injunction)
                {
                    _logger.LogInformation("No active injunction found for LicenseId {LicenseId}. Practical exam recorded successfully.", licenseId);
                    return response;
                }

                // Step 5: Update injunction status to lifted
                latestInjunction.InjunctionStatus = StatusOfInjunction.InjunctionLifted;
                latestInjunction.InjunctionLiftedDate = DateTime.UtcNow;
                latestInjunction.VehicleInjunctionReasonId = 2;

                var editResult = await _LicenseInjunctionService.Edit(latestInjunction);
                if (editResult == null || !editResult.IsSuccess)
                {
                    _logger.LogError("Failed to lift injunction for LicenseId {LicenseId}", licenseId);
                    return new ResultMessageDto() { Message = "Failed to lift injunction." };
                }

                _logger.LogInformation("Injunction lifted successfully for LicenseId {LicenseId}", licenseId);

                // Step 6: Create an injunction lift record
                DateTime issueDate = DateTime.Now;
                DateTime expireDate = DateTime.Now;
                var injunctionLift = new LicenseInjunctionDto
                {
                    LicenseId = licenseId,
                    LicenseLevelId = license.LicenseLevelId,
                    //LicenseType = license.LicenseTypeId,
                    InjunctionStatus = StatusOfInjunction.InjunctionLifted,
                    IsInjunctionApproved = true, // Set based on business logic
                    //IsInjunctionLiftedApprovedBy = true, // Set based on business logic
                    CreatedBy = dto.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    InjunctionDate = DateTime.UtcNow,
                    VehicleInjunctionReasonId = 2,
                    InjunctionLiftedDay = DateTime.UtcNow.Day,
                    InjunctionLiftedMonth = DateTime.UtcNow.Month,
                    InjunctionLiftedYear = DateTime.UtcNow.Year,

                    // VehicleOwnershipCertificateId = 1,
                    ThirdPartyRegistrationId = 1526,
                    LetterHeaderId = 1
                };

                var injunctionLiftResult = await _LicenseInjunctionService.Create(injunctionLift);
                if (injunctionLiftResult == null || !injunctionLiftResult.IsSuccess)
                {
                    _logger.LogError("Failed to create injunction lift record for LicenseId {LicenseId}", licenseId);
                    return new ResultMessageDto() { Message = "Failed to create injunction lift record." };
                }

                _logger.LogInformation("Injunction lift record created successfully for LicenseId {LicenseId}", licenseId);

                return new ResultMessageDto() { Message = "Injunction lifted successfully!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing Practical Exam for ApplicantId {ApplicantId}", dto.ApplicantId);
                return new ResultMessageDto() { Message = "An error occurred while processing the request." };
            }
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.PracticalExamRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.PracticalExamRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(PracticalExamDto dto)
        {
            var ac = await _unitOfWork.PracticalExamRepository.GetByIdAsync(dto.PracticalExamId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.PracticalExamRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.PracticalExamId };
        }

        public async Task<ApiItemResponse<PracticalExamDto>> GetAll(Pageable pageable)
        {

            var items = await _practicalexamRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<PracticalExamDto>
            {
                Data = _mapper.Map<List<PracticalExamDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        public async Task<IReadOnlyList<PracticalExamDto>> GetList()
        {
            var applicants = await _unitOfWork.PracticalExamRepository.GetAsync();
            var sortedApplicants = applicants.AsQueryable().OrderByDescending(x => x.ApplicantId);
            return _mapper.Map<List<PracticalExamDto>>(sortedApplicants);
        }
        public async Task<List<PracticalExamDto>> GetFiltered(PracticaSearchDto searchDto)
        {
            // Directly fetch applicants based on the ApplicantId from the searchDto
            var entities = await _practicalexamRepository.GetFilteredAsync(searchDto);

            // Filter by ApplicantId only and sort
            var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
                                          .OrderByDescending(x => x.ApplicantId)
                                          .ToList();

            // Map the filtered list to the DTO
            var applicantDtos = _mapper.Map<List<PracticalExamDto>>(sortedApplicant);

            return applicantDtos;
        }

        public async Task<IReadOnlyList<PracticalExamDto>> GetLists()
        {
            var list = _mapper.Map<List<PracticalExamDto>>(await _unitOfWork.PracticalExamRepository.GetAsync());
            return list;
        }
        public async Task<IReadOnlyList<PracticalExamDto>> GetLastPassExamById(int id)
        {
            var exams = await _unitOfWork.PracticalExamRepository.GetAsync();
            var sortedExams = exams.AsQueryable().Where(x => x.ApplicantId == id && x.ExamStatus == ExamStatus.Pass).OrderByDescending(x => x.PracticalExamId);
            return _mapper.Map<List<PracticalExamDto>>(sortedExams);
        }
        public async Task<PracticalExamDto?> GetLastByApplicantiId(int applicantId)
        {
            // Fetch all records from the repository
            var exams = await _unitOfWork.PracticalExamRepository.GetAsync();

            // Filter and sort the records by PracticalExamId in descending order
            var lastExam = exams
                .Where(x => x.ApplicantId == applicantId && x.ExamStatus == ExamStatus.Pass)
                .OrderByDescending(x => x.PracticalExamId)
                .FirstOrDefault(); // Fetch only the top record

            // Map the result to a DTO and return
            return _mapper.Map<PracticalExamDto>(lastExam);
        }

        public async Task<ApiDetailResponse<PracticalExamDto>> GetById(int id)
        {
            var item = await _unitOfWork.PracticalExamRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<PracticalExamDto>
            {
                Data = _mapper.Map<PracticalExamDto>(item)
            };

            return apiItemResponse;
        }

        public async Task<ApiDetailResponse<PracticalExamDto>> GetByApplicantId(int id)
        {
            var spec = new BaseSpecification<PracticalExam>(u => u.ApplicantId == id && u.ExamStatus == ExamStatus.New);
            var item = await _unitOfWork.PracticalExamRepository.GetEntityWithSpec(spec);

            var apiItemResponse = new ApiDetailResponse<PracticalExamDto>
            {
                Data = _mapper.Map<PracticalExamDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<ApiDetailResponse<PracticalExamDto>> GetPassByApplicantId(int id)
        {
            var spec = new BaseSpecification<PracticalExam>(u => u.ApplicantId == id && u.ExamStatus == ExamStatus.Pass);
            var item = await _unitOfWork.PracticalExamRepository.GetEntityWithSpec(spec);

            var apiItemResponse = new ApiDetailResponse<PracticalExamDto>
            {
                Data = _mapper.Map<PracticalExamDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<List<PracticalExamDto>> GetPracticalExamsByApplicantIdAsync(int applicantId)
        {
            var exams = await _practicalexamRepository.GetExamsByApplicantIdAsync(applicantId);

            return exams.Select(pe => new PracticalExamDto
            {
                PracticalExamId = pe.PracticalExamId,
                ApplicantId = pe.ApplicantId,
                ExamDate = pe.ExamDate,
                Score = pe.Score,
                ExamStatus = pe.ExamStatus,
                ExamDay = pe.ExamDay,
                ExamMonth = pe.ExamMonth,
                ExamYear = pe.ExamYear,
                // Map other properties from PracticalExam to PracticalExamDto
                LicenseTypeId = pe.LicenseTypeId,

            }).ToList();
        }
        public async Task<List<PracticalExamDto>> GetExamByDateRange(DateTime from, DateTime to)
        {
            var exams = await _unitOfWork.PracticalExamRepository.GetAsync();
            var sortedExams = exams.AsQueryable().Where(x => x.ExamDate >= from && x.ExamDate <= to);
            return _mapper.Map<List<PracticalExamDto>>(sortedExams);
        }
        public async Task<ApiDetailResponse<PracticalExamDto>> GetPassExamByLicenseTypeId(int applicantId, int licenseType)
        {
            var spec = new BaseSpecification<PracticalExam>(u => u.ApplicantId == applicantId && u.LicenseTypeId == licenseType && u.ExamStatus == ExamStatus.Pass);
            var item = await _unitOfWork.PracticalExamRepository.GetEntityWithSpec(spec);

            var apiItemResponse = new ApiDetailResponse<PracticalExamDto>
            {
                Data = _mapper.Map<PracticalExamDto>(item)
            };

            return apiItemResponse;
        }
		public async Task<List<PracticalExamDto>> GetAllExams()
		{
			try
			{
				// Get all exams from repository
				var exams = await _unitOfWork.PracticalExamRepository.GetAsync();

				// Sort by exam date (newest first) and include necessary related data
				var sortedExams = exams
					.OrderByDescending(x => x.ExamDate)
					.ToList();

				// Map to DTOs
				return _mapper.Map<List<PracticalExamDto>>(sortedExams);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while retrieving all practical exams");
				throw; // Re-throw to let the caller handle it
			}
		}
	}
    // In your PracticalExamService.cs
 
}