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
    public interface IDepreciationAdjustmentService
    {
        Task<ResultMessageDto> Create(DepreciationAdjustmentDto dto);
        Task<ApiItemResponse<DepreciationAdjustmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<DepreciationAdjustmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(DepreciationAdjustmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<DepreciationAdjustmentDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
