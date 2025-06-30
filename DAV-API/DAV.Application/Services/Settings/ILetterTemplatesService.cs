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
    public interface ILetterTemplatesService
    {
        Task<ResultMessageDto> Create(LetterTemplatesDto dto);
        Task<ApiItemResponse<LetterTemplatesDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LetterTemplatesDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LetterTemplatesDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LetterTemplatesDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterTemplates(string language);
    }
}