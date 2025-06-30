using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Setting;

namespace DAV.Application.Services.Settings
{
    public class LetterHeaderService : ILetterHeaderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILetterHeaderRepository _LetterHeaderRepository;

        public LetterHeaderService(IUnitOfWork unitOfWork, IMapper mapper, ILetterHeaderRepository LetterHeaderRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _LetterHeaderRepository = LetterHeaderRepository;
        }


        public async Task<ResultMessageDto> Create(LetterHeaderDto dto)
        {
            var f = _mapper.Map<LetterHeader>(dto);
            await _unitOfWork.LetterHeaderRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var lt = await _unitOfWork.LetterHeaderRepository.GetByIdAsync(id);

            if (lt != null)
            {
                await _unitOfWork.LetterHeaderRepository.DeleteAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LetterHeaderDto dto)
        {
            var lt = await _unitOfWork.LetterHeaderRepository.GetByIdAsync(dto.LetterHeaderId);

            if (lt != null)
            {
                _mapper.Map(dto, lt);
                await _unitOfWork.LetterHeaderRepository.UpdateAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = lt.LetterHeaderId };
        }

        public async Task<ApiItemResponse<LetterHeaderDto>> GetAll(Pageable pageable)
        {

            var items = await _LetterHeaderRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LetterHeaderDto>
            {
                Data = _mapper.Map<List<LetterHeaderDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LetterHeaderDto>> GetList()
        {
            var list = _mapper.Map<List<LetterHeaderDto>>(await _unitOfWork.LetterHeaderRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LetterHeaderDto>> GetById(int id)
        {
            var item = await _unitOfWork.LetterHeaderRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LetterHeaderDto>
            {
                Data = _mapper.Map<LetterHeaderDto>(item)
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
