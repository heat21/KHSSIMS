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

public interface IIncidentDocumentService
{
    Task<ResultMessageDto> Create(IncidentDocumentDto dto);
    Task<ApiItemResponse<IncidentDocumentDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<IncidentDocumentDto>> GetById(int id);
    Task<ResultMessageDto> Edit(IncidentDocumentDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<IncidentDocumentDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
