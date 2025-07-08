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
    public interface IAssessmentTypeService
    {
        Task<ResultMessageDto> Create(AssessmentTypeDto dto);
        Task<ApiItemResponse<AssessmentTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<AssessmentTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AssessmentTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<AssessmentTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetCountry(string language);
    }
}