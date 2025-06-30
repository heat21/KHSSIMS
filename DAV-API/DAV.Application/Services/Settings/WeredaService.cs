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
    public class WeredaService : IWeredaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IWeredaRepository _WeredaRepository;

        public WeredaService(IUnitOfWork unitOfWork, IMapper mapper, IWeredaRepository WeredaRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _WeredaRepository = WeredaRepository;
        }


        public async Task<ResultMessageDto> Create(WeredaDto dto)
        {
            var f = _mapper.Map<Wereda>(dto);
            await _unitOfWork.WeredaRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var z = await _unitOfWork.WeredaRepository.GetByIdAsync(id);

            if (z != null)
            {
                await _unitOfWork.WeredaRepository.DeleteAsync(z);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(WeredaDto dto)
        {
            var z = await _unitOfWork.WeredaRepository.GetByIdAsync(dto.WeredaId);

            if (z != null)
            {
                _mapper.Map(dto, z);
                await _unitOfWork.WeredaRepository.UpdateAsync(z);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = z.WeredaId };
        }

        public async Task<ApiItemResponse<WeredaDto>> GetAll(Pageable pageable)
        {

            var items = await _WeredaRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<WeredaDto>
            {
                Data = _mapper.Map<List<WeredaDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<WeredaDto>> GetList()
        {
            var list = _mapper.Map<List<WeredaDto>>(await _unitOfWork.WeredaRepository.GetAsync());
            return list;
        }
        public async Task<IReadOnlyList<WeredaDto>> GetListByZone(int zoneId)
        {
            var allWereda = await _unitOfWork.WeredaRepository.GetAsync();

			var list = _mapper.Map<List<WeredaDto>>(allWereda.Where(w => w.ZoneId == zoneId));
            return list;
        }

        public async Task<ApiDetailResponse<WeredaDto>> GetById(int id)
        {
            var item = await _unitOfWork.WeredaRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<WeredaDto>
            {
                Data = _mapper.Map<WeredaDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetWeredas(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetWeredas(language);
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
