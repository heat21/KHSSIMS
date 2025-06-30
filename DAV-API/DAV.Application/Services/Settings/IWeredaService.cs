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
    public interface IWeredaService
    {
        Task<ResultMessageDto> Create(WeredaDto dto);
        Task<ApiItemResponse<WeredaDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<WeredaDto>> GetById(int id);
        Task<ResultMessageDto> Edit(WeredaDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<WeredaDto>> GetList();
        Task<IReadOnlyList<WeredaDto>> GetListByZone(int zoneId);
        //ApiDetailResponse<List<LookUpReadModel>> GetWereda(string language);
    }
}