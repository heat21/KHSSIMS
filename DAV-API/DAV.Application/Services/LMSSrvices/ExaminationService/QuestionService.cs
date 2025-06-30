using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Specifications;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IQuestionRepository _questionRepository;

        public QuestionService(IUnitOfWork unitOfWork, IMapper mapper, IQuestionRepository questionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _questionRepository = questionRepository;
        }

        public async Task<ResultMessageDto> Create(QuestionDto dto)
        {
            var f = _mapper.Map<Question>(dto);
            await _unitOfWork.QuestionRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.QuestionRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.QuestionRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully", Id = id };
        }

        public async Task<ResultMessageDto> Edit(QuestionDto dto)
        {
            var ac = await _unitOfWork.QuestionRepository.GetByIdAsync(dto.QuestionId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.QuestionRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.QuestionId };
        }

        public async Task<ApiItemResponse<QuestionDto>> GetAll(Pageable pageable)
        {
            var items = await _questionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<QuestionDto>
            {
                Data = _mapper.Map<List<QuestionDto>>(items.Content),
                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<QuestionDto>> GetList()
        {
            var list = _mapper.Map<List<QuestionDto>>(await _unitOfWork.QuestionRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<QuestionDto>> GetById(int id)
        {
            var item = await _unitOfWork.QuestionRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<QuestionDto>
            {
                Data = _mapper.Map<QuestionDto>(item)
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<QuestionDto>> GetMandatoryList()
        {
            var spec = new BaseSpecification<Question>(u => u.IsCommonToAll);

            var list = _mapper.Map<List<QuestionDto>>(await _unitOfWork.QuestionRepository.ListAsync(spec));
            return list;
        }

        public async Task<IReadOnlyList<QuestionDto>> GetByCategoryLicenseId(int id, Language lang, int licenseTypeId)
        {
            var spec = new BaseSpecification<Question>(u => u.QuestionCategoryId == id && u.Language == lang && u.LicenseTypeId==licenseTypeId);

            var list = _mapper.Map<List<QuestionDto>>(await _unitOfWork.QuestionRepository.ListAsync(spec));
            return list;
        }

        public async Task<IReadOnlyList<QuestionDto>> GetByLicenseId(Language lang, int licenseTypeId)
        {
            var spec = new BaseSpecification<Question>(u => u.Language == lang && u.LicenseTypeId == licenseTypeId);

            var list = _mapper.Map<List<QuestionDto>>(await _unitOfWork.QuestionRepository.ListAsync(spec));
            return list;
        }


        public List<Question> GetQuestionsByLanguage(string language)
        {
            throw new NotImplementedException();
        }
    }
}
