using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;

namespace DAV.Application.Services.LookupServices
{
    public interface IAccidentTypeService
    {
        Task<ResultMessageDto> Create(AccidentTypeDto dto);
        Task<ApiItemResponse<AccidentTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<AccidentTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AccidentTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<AccidentTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentTypes(string language);
    }
}