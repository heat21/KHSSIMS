using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.GMS;

namespace DAV.Application.Services.GMServices
{
    public interface IInspectorTechnicianRegistrationService
    {
        Task<ResultMessageDto> Create(InspectorTechnicianRegistrationDto dto);
        Task<ApiItemResponse<InspectorTechnicianRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectorTechnicianRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectorTechnicianRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectorTechnicianRegistrationDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetInspectorTechnicianRegistration(string language);
    }
}