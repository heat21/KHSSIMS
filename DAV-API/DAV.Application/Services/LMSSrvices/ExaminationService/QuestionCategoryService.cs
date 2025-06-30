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

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class QuestionCategoryService : IQuestionCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IQuestionCategoryRepository _questionCategoryRepository;

        public QuestionCategoryService(IUnitOfWork unitOfWork, IMapper mapper, IQuestionCategoryRepository questionCategoryRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _questionCategoryRepository = questionCategoryRepository;
        }


        public async Task<ResultMessageDto> Create(QuestionCategoryDto dto)
        {
            var f = _mapper.Map<QuestionCategory>(dto);
            await _unitOfWork.QuestionCategoryRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.QuestionCategoryRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.QuestionCategoryRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(QuestionCategoryDto dto)
        {
            var ac = await _unitOfWork.QuestionCategoryRepository.GetByIdAsync(dto.QuestionCategoryId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.QuestionCategoryRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.QuestionCategoryId };
        }

        public async Task<ApiItemResponse<QuestionCategoryDto>> GetAll(Pageable pageable)
        {

            var items = await _questionCategoryRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<QuestionCategoryDto>
            {
                Data = _mapper.Map<List<QuestionCategoryDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<QuestionCategoryDto>> GetList()
        {
            var list = _mapper.Map<List<QuestionCategoryDto>>(await _unitOfWork.QuestionCategoryRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<QuestionCategoryDto>> GetById(int id)
        {
            var item = await _unitOfWork.QuestionCategoryRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<QuestionCategoryDto>
            {
                Data = _mapper.Map<QuestionCategoryDto>(item)
            };

            return apiItemResponse;
        }
        /*

        Task<ApiItemResponse<QuestionCategoryDto>> IQuestionCategoryService.GetAll(Pageable pageable)
         {
             throw new NotImplementedException();
         }*/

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
}
