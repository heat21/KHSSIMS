using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehicleInjunctionReasonService
    {
        Task<ResultMessageDto> Create(VehicleInjunctionReasonDto dto);
        Task<ApiItemResponse<VehicleInjunctionReasonDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleInjunctionReasonDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleInjunctionReasonDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleInjunctionReasonDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleInjunctionReason(string language);
    }
}