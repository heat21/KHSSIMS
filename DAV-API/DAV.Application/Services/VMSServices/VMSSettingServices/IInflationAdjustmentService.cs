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
    public interface IInflationAdjustmentService
    {
        Task<ResultMessageDto> Create(InflationAdjustmentDto dto);
        Task<ApiItemResponse<InflationAdjustmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InflationAdjustmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InflationAdjustmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InflationAdjustmentDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
