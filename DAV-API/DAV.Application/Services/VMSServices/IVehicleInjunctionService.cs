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
    public interface IVehicleInjunctionService
    {
        Task<ResultMessageDto> Create(VehicleInjunctionDto dto);
        Task<ApiItemResponse<VehicleInjunctionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleInjunctionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleInjunctionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleInjunctionDto>> GetList();
        Task<IReadOnlyList<VehicleInjunctionDto>> GetAllCurrentInjucted(int vehicleId);
        Task<ApiDetailResponse<VehicleInjunctionDto>> GetOneCurrentInjucted(int vehicleId);
        Task<IReadOnlyList<VehicleInjunctionDto>> GetListS();
        Task<List<VehicleInjunctionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);

        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleInjunction(string language);
    }
}