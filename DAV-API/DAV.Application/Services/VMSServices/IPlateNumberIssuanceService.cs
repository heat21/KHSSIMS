using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.VMSServices
{
    public interface IPlateNumberIssuanceService
    {
        Task<ResultMessageDto> Create(PlateNumberIssuanceDto dto);
        Task<ApiItemResponse<PlateNumberIssuanceDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PlateNumberIssuanceDto>> GetById(int id);
        Task<ResultMessageDto> Edit(PlateNumberIssuanceDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PlateNumberIssuanceDto>> GetList();
        Task<IReadOnlyList<PlateNumberIssuanceDto>> GetListByVehicleId(int vehicleId);
        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);
		Task<PlateNumberIssuanceDto> GetCurrentPlate(int vehicleId);
        Task<PlateNumberIssuanceDto> GetOldPlate(int vehicleId);

        Task<List<PlateNumberIssuanceDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<PlateNumberIssuanceDto>> GetListS();


    }
}
