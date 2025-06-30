using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehiclePriceEstimationService
    {
        Task<ResultMessageDto> Create(VehiclePriceEstimationDto dto);
        Task<ApiItemResponse<VehiclePriceEstimationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehiclePriceEstimationDto>> GetById(int id);
       // Task<ApiDetailResponse<VehiclePriceEstimationDto>> GetByIds(int id);
        Task<ResultMessageDto> Edit(VehiclePriceEstimationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehiclePriceEstimationDto>> GetList();
        Task<IReadOnlyList<VehiclePriceEstimationDto>> GetListByVehicleId(int vehicleId);
        Task<List<VehiclePriceEstimationDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehiclePriceEstimationDto>> GetDefualList();

        //ApiDetailResponse<List<LookUpReadModel>> GetVehiclePriceEstimation(string language);
    }
}