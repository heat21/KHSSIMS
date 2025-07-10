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
    public class AssessmentService : IAssessmentService
	{
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAssessmentRepository _AssessmentRepository;



        public AssessmentService(IUnitOfWork unitOfWork, IMapper mapper, IAssessmentRepository AssessmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
			_AssessmentRepository = AssessmentRepository;
        }


        public async Task<ResultMessageDto> Create(AssessmentDto dto)
        {
            var f = _mapper.Map<Assessment>(dto);
            await _unitOfWork.AssessmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.AssessmentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.AssessmentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(AssessmentDto dto)
        {
            var ac = await _unitOfWork.AssessmentRepository.GetByIdAsync(dto.AssessmentId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.AssessmentRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.AssessmentId };
        }

        public async Task<ApiItemResponse<AssessmentDto>> GetAll(Pageable pageable)
        {

            var items = await _AssessmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<AssessmentDto>
            {
                Data = _mapper.Map<List<AssessmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<AssessmentDto>> GetList()
        {
            var list = _mapper.Map<List<AssessmentDto>>(await _unitOfWork.AssessmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<AssessmentDto>> GetById(int id)
		{
            var item = await _unitOfWork.AssessmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<AssessmentDto>
            {
                Data = _mapper.Map<AssessmentDto>(item)
            };

            return apiItemResponse;
        }

		//public async Task<List<StudentAssessmentScoreDto>> GetAssessmentScoreSheet(int assessmentId)
  //      {
  //          var assessment = await _unitOfWork.AssessmentRepository
  //              .GetByIdWithIncludesAsync(assessmentId); // You need to include Course and Scores

  //          if (assessment == null)
  //              return new List<StudentAssessmentScoreDto>();

  //          var students = await _unitOfWork.StudentRegistrationRepository
  //              .GetStudentsByCourseIdAsync(assessment.CourseId); // Implement this in your repo

  //          var scores = await _unitOfWork.StudentAssessmentScoreRepository
		//		.GetByAssessmentIdAsync(assessmentId);

		//	var result = students.Select(student =>
		//	{
		//		var existingScore = scores.FirstOrDefault(s => s.StudentRegistrationId == student.StudentId);

		//		return new StudentAssessmentScoreDto
		//		{
		//			StudentRegistrationId = student.StudentReistrationId,
		//			FullName = $"{student.FirstName} {student.MiddleName} {student.LastName}",
		//			Score = existingScore?.Score ?? 0,
		//			AssessmentId = assessmentId
		//		};
		//	}).ToList();

		//	return result;
		//}

	}
}
