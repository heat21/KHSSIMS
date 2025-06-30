using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface ILetterServiceService
    {
        Task<ResultMessageDto> Create(LetterServiceDto dto);
        Task<ApiItemResponse<LetterServiceDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LetterServiceDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LetterServiceDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LetterServiceDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterService(string language);
    }
}