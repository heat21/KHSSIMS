using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.GMSServices
{
    public interface IInspectionInstitutionRegistrationService
    {
        Task<ResultMessageDto> Create(InspectionInstitutionRegistrationDto dto);
        Task<ApiItemResponse<InspectionInstitutionRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InspectionInstitutionRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InspectionInstitutionRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InspectionInstitutionRegistrationDto>> GetList();
        Task<ApiItemResponse<InspectionInstitutionRegistrationDto>> GetAll(Pageable pageable, string? garagetype, string? phonenumber, string? name);

        //ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistration(string language);
    }
}