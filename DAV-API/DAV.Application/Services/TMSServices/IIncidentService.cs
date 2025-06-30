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

public interface IIncidentIncidentDocumentService
{
    Task<ResultMessageDto> Create(IncidentDto dto);
    Task<ApiItemResponse<IncidentDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<IncidentDto>> GetById(int id);
    Task<ResultMessageDto> Edit(IncidentDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<IncidentDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
