using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public interface IVehicleModelService
    {
        Task<ResultMessageDto> Create(VehicleModelDto dto);
        Task<ApiItemResponse<VehicleModelDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleModelDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleModelDto dto);
        Task<ResultMessageDto> BatchUpdateInspections(VehicleModelDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleModelDto>> GetList();
		Task<IReadOnlyList<VehicleModelDto>> GetListById(int id);
		Task<IReadOnlyList<VehicleModelDto>> GetListByName(string name);
        Task<ApiItemResponse<VehicleModelDto>> GetAll(Pageable pageable, int? vehiclemodelId, string? model);

        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
