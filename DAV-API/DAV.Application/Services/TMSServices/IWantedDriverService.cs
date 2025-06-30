using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.TMS;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.TMS.EnumType;
using DAV.Application.Dtos.TMS;
namespace DAV.Application.Services.TMSServices;

public interface IWantedDriverService
{
    Task<ResultMessageDto> Create(WantedDriverDto dto);
    Task<ApiItemResponse<WantedDriverDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<WantedDriverDto>> GetById(int id);
    Task<ResultMessageDto> Edit(WantedDriverDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<WantedDriverDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
