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
using DAV.Application.Services.Settings;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Domain.Repositories.Settings;

namespace DAV.Application.Services.Settings
{
    public class RegionService : IRegionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRegionRepository _RegionRepository;

        public RegionService(IUnitOfWork unitOfWork, IMapper mapper, IRegionRepository RegionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _RegionRepository = RegionRepository;
        }


        public async Task<ResultMessageDto> Create(RegionDto dto)
        {
            var f = _mapper.Map<Region>(dto);
            await _unitOfWork.RegionRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var r = await _unitOfWork.RegionRepository.GetByIdAsync(id);

            if (r != null)
            {
                await _unitOfWork.RegionRepository.DeleteAsync(r);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(RegionDto dto)
        {
            var r = await _unitOfWork.RegionRepository.GetByIdAsync(dto.RegionId);

            if (r != null)
            {
                _mapper.Map(dto, r);
                await _unitOfWork.RegionRepository.UpdateAsync(r);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = r.RegionId };
        }

        public async Task<ApiItemResponse<RegionDto>> GetAll(Pageable pageable)
        {

            var items = await _RegionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<RegionDto>
            {
                Data = _mapper.Map<List<RegionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<RegionDto>> GetList()
        {
            var list = _mapper.Map<List<RegionDto>>(await _unitOfWork.RegionRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<RegionDto>> GetById(int id)
        {
            var item = await _unitOfWork.RegionRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<RegionDto>
            {
                Data = _mapper.Map<RegionDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetRegions(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetRegions(language);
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
