using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;


namespace DAV.Application.Services.VMSServices
{
    public class LetterServiceService : ILetterServiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILetterServiceRepository _LetterServiceRepository;

        public LetterServiceService(IUnitOfWork unitOfWork, IMapper mapper, ILetterServiceRepository LetterServiceRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _LetterServiceRepository = LetterServiceRepository;
        }


        public async Task<ResultMessageDto> Create(LetterServiceDto dto)
        {
            var f = _mapper.Map<LetterService>(dto);
            await _unitOfWork.LetterServiceRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ls = await _unitOfWork.LetterServiceRepository.GetByIdAsync(id);

            if (ls != null)
            {
                await _unitOfWork.LetterServiceRepository.DeleteAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LetterServiceDto dto)
        {
            var ls = await _unitOfWork.LetterServiceRepository.GetByIdAsync(dto.LetterServiceId);

            if (ls != null)
            {
                _mapper.Map(dto, ls);
                await _unitOfWork.LetterServiceRepository.UpdateAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ls.LetterServiceId };
        }

        public async Task<ApiItemResponse<LetterServiceDto>> GetAll(Pageable pageable)
        {

            var items = await _LetterServiceRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LetterServiceDto>
            {
                Data = _mapper.Map<List<LetterServiceDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LetterServiceDto>> GetList()
        {
            var list = _mapper.Map<List<LetterServiceDto>>(await _unitOfWork.LetterServiceRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LetterServiceDto>> GetById(int id)
        {
            var item = await _unitOfWork.LetterServiceRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LetterServiceDto>
            {
                Data = _mapper.Map<LetterServiceDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterServices(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterServices(language);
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
