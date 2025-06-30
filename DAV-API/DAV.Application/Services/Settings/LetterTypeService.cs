using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Domain.Repositories.Settings;

namespace DAV.Application.Services.Settings
{
    public class LetterTypeService : ILetterTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILetterTypeRepository _LetterTypeRepository;

        public LetterTypeService(IUnitOfWork unitOfWork, IMapper mapper, ILetterTypeRepository LetterTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _LetterTypeRepository = LetterTypeRepository;
        }


        public async Task<ResultMessageDto> Create(LetterTypeDto dto)
        {
            var f = _mapper.Map<LetterType>(dto);
            await _unitOfWork.LetterTypeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var lt = await _unitOfWork.LetterTypeRepository.GetByIdAsync(id);

            if (lt != null)
            {
                await _unitOfWork.LetterTypeRepository.DeleteAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LetterTypeDto dto)
        {
            var lt = await _unitOfWork.LetterTypeRepository.GetByIdAsync(dto.LetterTypeId);

            if (lt != null)
            {
                _mapper.Map(dto, lt);
                await _unitOfWork.LetterTypeRepository.UpdateAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = lt.LetterTypeId };
        }

        public async Task<ApiItemResponse<LetterTypeDto>> GetAll(Pageable pageable)
        {

            var items = await _LetterTypeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LetterTypeDto>
            {
                Data = _mapper.Map<List<LetterTypeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LetterTypeDto>> GetList()
        {
            var list = _mapper.Map<List<LetterTypeDto>>(await _unitOfWork.LetterTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LetterTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.LetterTypeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LetterTypeDto>
            {
                Data = _mapper.Map<LetterTypeDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterTypes(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterTypes(language);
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
