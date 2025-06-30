using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;

namespace DAV.Application.Services.Settings
{
    public interface IRegionService
    {
        Task<ResultMessageDto> Create(RegionDto dto);
        Task<ApiItemResponse<RegionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<RegionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(RegionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<RegionDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetRegion(string language);
    }
}