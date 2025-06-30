using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehiclePriceEstimationReasonService
    {
        Task<ResultMessageDto> Create(VehiclePriceEstimationReasonDto dto);
        Task<ApiItemResponse<VehiclePriceEstimationReasonDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehiclePriceEstimationReasonDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehiclePriceEstimationReasonDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehiclePriceEstimationReasonDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetVehiclePriceEstimationReason(string language);
    }
}