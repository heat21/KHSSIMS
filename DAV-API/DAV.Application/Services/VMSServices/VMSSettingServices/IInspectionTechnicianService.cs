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
    public interface IInspectionTechnicianService
    {
        Task<ResultMessageDto> Create(InspectionTechnicianDto dto);
        Task<ApiItemResponse<InspectionTechnicianDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectionTechnicianDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectionTechnicianDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectionTechnicianDto>> GetList();
    }
}
