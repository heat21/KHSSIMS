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
    public  interface IInspectionInstitutionService
    {
        Task<ResultMessageDto> Create(InspectionInstitutionDto dto);
        Task<ApiItemResponse<InspectionInstitutionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectionInstitutionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectionInstitutionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectionInstitutionDto>> GetList();
    }
}
