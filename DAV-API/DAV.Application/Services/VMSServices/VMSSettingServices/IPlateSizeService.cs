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
    public interface IPlateSizeService
    {
        Task<ResultMessageDto> Create(PlateSizeDto dto);
        Task<ApiItemResponse<PlateSizeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PlateSizeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(PlateSizeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PlateSizeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
