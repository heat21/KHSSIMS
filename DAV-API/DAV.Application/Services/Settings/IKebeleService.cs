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
    public interface IKebeleService
    {
        Task<ResultMessageDto> Create(KebeleDto dto);
        Task<ApiItemResponse<KebeleDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<KebeleDto>> GetById(int id);
        Task<ResultMessageDto> Edit(KebeleDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<KebeleDto>> GetList();
        Task<IReadOnlyList<KebeleDto>> GetListByWereda(int weredaId);
        //ApiDetailResponse<List<LookUpReadModel>> GetKebele(string language);
    }
}