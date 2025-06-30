using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.VMS;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Application.Common;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehicleInspectionService
    {
        Task<ResultMessageDto> Create(VehicleInspectionDto dto);
        Task<ApiItemResponse<VehicleInspectionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleInspectionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleInspectionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleInspectionDto>> GetList();
        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);
        Task<VehicleInspectionDto> GetCurrentvehicle(int vehicleId);
        Task<List<VehicleInspectionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleInspectionDto>> GetDefualList();


        // New method to retrieve all inspections by VehicleRegistrationId

    }
}
