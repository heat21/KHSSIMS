using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;

namespace DAV.Application.Services.Settings
{
    public class ZoneService : IZoneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IZoneRepository _ZoneRepository;

        public ZoneService(IUnitOfWork unitOfWork, IMapper mapper, IZoneRepository ZoneRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _ZoneRepository = ZoneRepository;
        }


        public async Task<ResultMessageDto> Create(ZoneDto dto)
        {
            var z = _mapper.Map<Zone>(dto);
            await _unitOfWork.ZoneRepository.CreateAsync(z);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var z = await _unitOfWork.ZoneRepository.GetByIdAsync(id);

            if (z != null)
            {
                await _unitOfWork.ZoneRepository.DeleteAsync(z);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ZoneDto dto)
        {
            var z = await _unitOfWork.ZoneRepository.GetByIdAsync(dto.ZoneId);

            if (z != null)
            {
                _mapper.Map(dto, z);
                await _unitOfWork.ZoneRepository.UpdateAsync(z);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = z.ZoneId };
        }

        public async Task<ApiItemResponse<ZoneDto>> GetAll(Pageable pageable)
        {

            var items = await _ZoneRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ZoneDto>
            {
                Data = _mapper.Map<List<ZoneDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ZoneDto>> GetList()
        {
            var list = _mapper.Map<List<ZoneDto>>(await _unitOfWork.ZoneRepository.GetAsync());
            return list;
        }
        public async Task<IReadOnlyList<ZoneDto>> GetListByRegion(int regionId)
        {
            var allZones = await _unitOfWork.ZoneRepository.GetAsync();

			var list = _mapper.Map<List<ZoneDto>>(allZones.Where(z => z.RegionId == regionId));
            return list;
        }

        public async Task<ApiDetailResponse<ZoneDto>> GetById(int id)
        {
            var item = await _unitOfWork.ZoneRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ZoneDto>
            {
                Data = _mapper.Map<ZoneDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetZones(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetZones(language);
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
