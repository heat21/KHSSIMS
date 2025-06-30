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
using DAV.Domain.Repositories.Settings;



namespace DAV.Application.Services.Settings
{
    public class KebeleService : IKebeleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IKebeleRepository _KebeleRepository;

        public KebeleService(IUnitOfWork unitOfWork, IMapper mapper, IKebeleRepository KebeleRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _KebeleRepository = KebeleRepository;
        }


        public async Task<ResultMessageDto> Create(KebeleDto dto)
        {
            var f = _mapper.Map<Kebele>(dto);
            await _unitOfWork.KebeleRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var r = await _unitOfWork.KebeleRepository.GetByIdAsync(id);

            if (r != null)
            {
                await _unitOfWork.KebeleRepository.DeleteAsync(r);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(KebeleDto dto)
        {
            var r = await _unitOfWork.KebeleRepository.GetByIdAsync(dto.KebeleId);

            if (r != null)
            {
                _mapper.Map(dto, r);
                await _unitOfWork.KebeleRepository.UpdateAsync(r);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = r.KebeleId };
        }

        public async Task<ApiItemResponse<KebeleDto>> GetAll(Pageable pageable)
        {

            var items = await _KebeleRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<KebeleDto>
            {
                Data = _mapper.Map<List<KebeleDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<KebeleDto>> GetList()
        {
            var list = _mapper.Map<List<KebeleDto>>(await _unitOfWork.KebeleRepository.GetAsync());
            return list;
        } 
        public async Task<IReadOnlyList<KebeleDto>> GetListByWereda(int weredaId)
        {
            var allKebele = await _unitOfWork.KebeleRepository.GetAsync();

			var list = _mapper.Map<List<KebeleDto>>(allKebele.Where(k => k.WeredaId == weredaId));
            return list;
        }

        public async Task<ApiDetailResponse<KebeleDto>> GetById(int id)
        {
            var item = await _unitOfWork.KebeleRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<KebeleDto>
            {
                Data = _mapper.Map<KebeleDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetKebeles(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetKebeles(language);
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
