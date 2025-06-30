using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;

namespace DAV.Application.Services.LookupServices
{
    public interface IAccidentCauseService
    {
        Task<ResultMessageDto> Create(AccidentCauseDto dto);
        Task<ApiItemResponse<AccidentCauseDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<AccidentCauseDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AccidentCauseDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<AccidentCauseDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}