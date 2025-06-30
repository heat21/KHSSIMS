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
    public interface IThirdPartyRegistrationService
    {
        Task<ResultMessageDto> Create(ThirdPartyRegistrationDto dto);
        Task<ApiItemResponse<ThirdPartyRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ThirdPartyRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ThirdPartyRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ThirdPartyRegistrationDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
