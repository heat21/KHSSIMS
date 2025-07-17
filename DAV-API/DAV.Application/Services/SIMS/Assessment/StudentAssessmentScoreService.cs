using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Repositories.SIMS.Assessment;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class StudentAssessmentScoreService : IStudentAssessmentScoreService
	{
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentAssessmentScoreRepository _StudentAssessmentScoreRepository;



        public StudentAssessmentScoreService(IUnitOfWork unitOfWork, IMapper mapper, IStudentAssessmentScoreRepository StudentAssessmentScoreRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
			_StudentAssessmentScoreRepository = StudentAssessmentScoreRepository;
        }


        public async Task<ResultMessageDto> Create(StudentAssessmentScoreDto dto)
        {
            var f = _mapper.Map<StudentAssessmentScore>(dto);
            await _unitOfWork.StudentAssessmentScoreRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.StudentAssessmentScoreRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.StudentAssessmentScoreRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentAssessmentScoreDto dto)
        {
            var ac = await _unitOfWork.StudentAssessmentScoreRepository.GetByIdAsync(dto.StudentBioId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.StudentAssessmentScoreRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.StudentBioId };
        }

        public async Task<ApiItemResponse<StudentAssessmentScoreDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentAssessmentScoreRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentAssessmentScoreDto>
            {
                Data = _mapper.Map<List<StudentAssessmentScoreDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentAssessmentScoreDto>> GetList()
        {
            var list = _mapper.Map<List<StudentAssessmentScoreDto>>(await _unitOfWork.StudentAssessmentScoreRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentAssessmentScoreDto>> GetById(int id)
		{
            var item = await _unitOfWork.StudentAssessmentScoreRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentAssessmentScoreDto>
            {
                Data = _mapper.Map<StudentAssessmentScoreDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<List<StudentScoreDto>> GetStudentsForAssessmentAsync(int assessmentId)
        {
            // Get assessment
            var assessment = await _unitOfWork.AssessmentRepository.GetByIdAsync(assessmentId);

            if (assessment == null)
                return new List<StudentScoreDto>();

            // Get all registrations (fallback if GetAsync does not support includes)
            var registrations = await _unitOfWork.StudentCourseRegistrationRepository.GetAsync();

            // Filter by the course (assuming CourseId is actually CurriculumCourseId)
            var filteredRegistrations = registrations
                .Where(r => r.CurriculumCourseId == assessment.TeacherCourseAssignId && r.StudentBio != null)
                .ToList();

            // Map to StudentScoreDto
            var result = filteredRegistrations
                .Select(r => new StudentScoreDto
                {
                    StudentId = r.StudentBioId,
                    FullName = $"{r.StudentBio.FirstName} {r.StudentBio.LastName}"
                })
                .ToList();

            return result;
        }


        public async Task<ResultMessageDto> SaveStudentScoresAsync(List<StudentAssessmentScoreDto> scores)
        {
            foreach (var dto in scores)
            {
                var existing = await _unitOfWork.StudentAssessmentScoreRepository
                    .FindAsync(dto.StudentBioId, dto.AssessmentId);

                if (existing != null)
                {
                    existing.Score = dto.Score;
                    await _unitOfWork.StudentAssessmentScoreRepository.UpdateAsync(existing);
                }
                else
                {
                    var newScore = _mapper.Map<StudentAssessmentScore>(dto);
                    await _unitOfWork.StudentAssessmentScoreRepository.CreateAsync(newScore);
                }
            }

            return new ResultMessageDto { Message = "Scores saved successfully" };
        }

    }
}
