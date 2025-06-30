using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ExaminQuestionService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Specifications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExamQuestionService
{
    public class ExamQuestionService : IExamQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IQuestionRepository _questionRepository;

        public ExamQuestionService(IUnitOfWork unitOfWork, IMapper mapper, IQuestionRepository questionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _questionRepository = questionRepository;
        }

        public async Task<List<ExamQuestionDto>> GetExamQuestionsAsync()
        {
            var questions = await _questionRepository.GetAllAsync();
            return _mapper.Map<List<ExamQuestionDto>>(questions);
        }

        public async Task<IEnumerable<object>> GetList()
        {
            var questions = await _questionRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<object>>(questions);
        }

        public async Task<ApiItemResponse<ExamQuestionDto>> GetAll(Pageable pageable)
        {
            var items = await _questionRepository.GetPageable(pageable);
            var examQuestionDtos = _mapper.Map<List<ExamQuestionDto>>(items.Content);

            var apiItemResponse = new ApiItemResponse<ExamQuestionDto>
            {
                Data = examQuestionDtos,
                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<ApiDetailResponse<ExamQuestionDto>> GetById(int id)
        {
            var item = await _unitOfWork.QuestionRepository.GetByIdAsync(id);
            var examQuestionDto = _mapper.Map<ExamQuestionDto>(item);

            var apiDetailResponse = new ApiDetailResponse<ExamQuestionDto>
            {
                Data = examQuestionDto
            };

            return apiDetailResponse;
        }

        public async Task<IReadOnlyList<ExamQuestionDto>> GetMandatoryList()
        {
            var spec = new BaseSpecification<Question>(u => u.IsCommonToAll);
            var questions = await _unitOfWork.QuestionRepository.GetEntityWithSpec(spec);
            return _mapper.Map<IReadOnlyList<ExamQuestionDto>>(questions);
        }

        public async Task<IReadOnlyList<ExamQuestionDto>> GetByCategoryId(int id, Language lang)
        {
            var spec = new BaseSpecification<Question>(u => u.QuestionCategoryId == id && u.Language == lang);
            var questions = await _unitOfWork.QuestionRepository.GetEntityWithSpec(spec);
            return _mapper.Map<IReadOnlyList<ExamQuestionDto>>(questions);
        }
    }
}
