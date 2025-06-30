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
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class ChoiceService : IChoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IChoiceRepository _choiceRepository;

        public ChoiceService(IUnitOfWork unitOfWork, IMapper mapper, IChoiceRepository choiceRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _choiceRepository = choiceRepository;
        }


        public async Task<ResultMessageDto> Create(ChoiceDto dto)
        {
            var f = _mapper.Map<Choice>(dto);
            await _unitOfWork.ChoiceRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ChoiceRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ChoiceRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ChoiceDto dto)
        {
            var ac = await _unitOfWork.ChoiceRepository.GetByIdAsync(dto.ChoiceId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ChoiceRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ChoiceId };
        }

        public async Task<ApiItemResponse<ChoiceDto>> GetAll(Pageable pageable)
        {

            var items = await _choiceRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ChoiceDto>
            {
                Data = _mapper.Map<List<ChoiceDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ChoiceDto>> GetList()
        {
            var list = _mapper.Map<List<ChoiceDto>>(await _unitOfWork.ChoiceRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ChoiceDto>> GetById(int id)
        {
            var item = await _unitOfWork.ChoiceRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ChoiceDto>
            {
                Data = _mapper.Map<ChoiceDto>(item)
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
