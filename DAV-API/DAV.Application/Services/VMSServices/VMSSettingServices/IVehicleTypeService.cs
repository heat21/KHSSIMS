using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public interface IVehicleTypeService
    {
        Task<ResultMessageDto> Create(VehicleTypeDto dto);
        Task<ApiItemResponse<VehicleTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadType>> GetAccidentCauses(string language);
    }
}
