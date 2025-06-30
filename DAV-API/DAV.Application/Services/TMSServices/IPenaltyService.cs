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

public interface IPenaltyService
{
    Task<ResultMessageDto> Create(PenaltyDto dto);
    Task<ApiItemResponse<PenaltyDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<PenaltyDto>> GetById(int id);
    Task<ResultMessageDto> Edit(PenaltyDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<PenaltyDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
