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
    public interface ICountryMadeService
    {
        Task<ResultMessageDto> Create(CountryMadeDto dto);
        Task<ApiItemResponse<CountryMadeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<CountryMadeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(CountryMadeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<CountryMadeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetCountryMade(string language);
    }
}
