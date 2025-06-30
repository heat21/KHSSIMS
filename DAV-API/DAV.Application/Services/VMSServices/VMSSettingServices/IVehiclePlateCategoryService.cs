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
    public interface IVehiclePlateCategoryService
    {
        Task<ResultMessageDto> Create(VehiclePlateCategoryDto dto);
        Task<ApiItemResponse<VehiclePlateCategoryDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehiclePlateCategoryDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehiclePlateCategoryDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehiclePlateCategoryDto>> GetList();
        //ApiDetailResponse<List<LookUpReadPlateCategory>> GetVehiclePlateCategory(string language);
    }
}
