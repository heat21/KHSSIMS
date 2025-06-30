using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;

namespace DAV.Application.Services.Settings
{
    public interface ILetterHeaderService
    {
        Task<ResultMessageDto> Create(LetterHeaderDto dto);
        Task<ApiItemResponse<LetterHeaderDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LetterHeaderDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LetterHeaderDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LetterHeaderDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterType(string language);
    }
}