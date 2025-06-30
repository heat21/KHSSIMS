using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IDutyFreeVehicleServiceService
    {
        Task<ResultMessageDto> Create(DutyFreeVehicleServiceDto dto);
        Task<ApiItemResponse<DutyFreeVehicleServiceDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<DutyFreeVehicleServiceDto>> GetById(int id);
        Task<ResultMessageDto> Edit(DutyFreeVehicleServiceDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<DutyFreeVehicleServiceDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetDutyFreeVehicleService(string language);
    }
}