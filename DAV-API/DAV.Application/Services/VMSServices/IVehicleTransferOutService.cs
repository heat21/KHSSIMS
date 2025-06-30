using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehicleTransferOutService
    {
        Task<ResultMessageDto> Create(VehicleTransferOutDto dto);
        Task<ApiItemResponse<VehicleTransferOutDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleTransferOutDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleTransferOutDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleTransferOutDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleInjunctionReason(string language);
    }
}