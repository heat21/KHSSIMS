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
    public interface IInspectionCheckListService
    {
        Task<ResultMessageDto> Create(InspectionCheckListDto dto);
        Task<ApiItemResponse<InspectionCheckListDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectionCheckListDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectionCheckListDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectionCheckListDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
