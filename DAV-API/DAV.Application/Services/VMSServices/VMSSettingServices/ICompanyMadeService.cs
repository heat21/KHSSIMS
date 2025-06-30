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
    public interface ICompanyMadeService
    {
        Task<ResultMessageDto> Create(CompanyMadeDto dto);
        Task<ApiItemResponse<CompanyMadeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<CompanyMadeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(CompanyMadeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<CompanyMadeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
