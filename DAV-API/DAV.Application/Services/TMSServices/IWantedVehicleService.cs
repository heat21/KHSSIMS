using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.TMS;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.TMSServices;

public interface IWantedVehicleService
{
    Task<ResultMessageDto> Create(WantedVehicleDto dto);
    Task<ApiItemResponse<WantedVehicleDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<WantedVehicleDto>> GetById(int id);
    Task<ResultMessageDto> Edit(WantedVehicleDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<WantedVehicleDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
