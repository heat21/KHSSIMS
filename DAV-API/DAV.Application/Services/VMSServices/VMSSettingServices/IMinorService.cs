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
    public interface IMinorService
    {
        Task<ResultMessageDto> Create(MinorDto dto);
        Task<ApiItemResponse<MinorDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<MinorDto>> GetById(int id);
        Task<ResultMessageDto> Edit(MinorDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<MinorDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
