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
    public interface ILetterTypeService
    {
        Task<ResultMessageDto> Create(LetterTypeDto dto);
        Task<ApiItemResponse<LetterTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LetterTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LetterTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LetterTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterType(string language);
    }
}