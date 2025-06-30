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
    public interface IMajorService
    {
        Task<ResultMessageDto> Create(MajorDto dto);
        Task<ApiItemResponse<MajorDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<MajorDto>> GetById(int id);
        Task<ResultMessageDto> Edit(MajorDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<MajorDto>> GetList();
        Task<int?> GetMajorIdByCodeAsync(string majorCode);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
