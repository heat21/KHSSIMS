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
    public interface IZoneService
    {
        Task<ResultMessageDto> Create(ZoneDto dto);
        Task<ApiItemResponse<ZoneDto>>GetAll(Pageable pageable);
        Task<ApiDetailResponse<ZoneDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ZoneDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ZoneDto>> GetList();
        Task<IReadOnlyList<ZoneDto>> GetListByRegion(int regionId);
        //ApiDetailResponse<List<LookUpReadModel>> GetZone(string language);
    }
}