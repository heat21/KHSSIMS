using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IInspectorRegistrationService
    {
        Task<ResultMessageDto> Create(InspectorRegistrationDto dto);
        Task<ApiItemResponse<InspectorRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectorRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectorRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectorRegistrationDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetInspectorTechnicianRegistration(string language);
    }
}