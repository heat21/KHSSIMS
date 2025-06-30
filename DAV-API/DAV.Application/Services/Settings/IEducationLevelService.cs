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
    public interface IEducationLevelService
    {
        Task<ResultMessageDto> Create(EducationLevelDto dto);
        Task<ApiItemResponse<EducationLevelDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<EducationLevelDto>> GetById(int id);
        Task<ResultMessageDto> Edit(EducationLevelDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<EducationLevelDto>> GetList();
       // Task<IReadOnlyList<EducationLevelDto>> GetListByRegion(int regionId);
        //ApiDetailResponse<List<LookUpReadModel>> GetZone(string language);
    }
}