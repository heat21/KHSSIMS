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
    public interface IThirdPartyCategoryService
    {
        Task<ResultMessageDto> Create(ThirdPartyCategoryDto dto);
        Task<ApiItemResponse<ThirdPartyCategoryDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ThirdPartyCategoryDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ThirdPartyCategoryDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ThirdPartyCategoryDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
