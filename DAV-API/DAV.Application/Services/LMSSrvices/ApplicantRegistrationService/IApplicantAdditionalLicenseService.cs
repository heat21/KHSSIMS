using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public interface IApplicantAdditionalLicenseService
    {
        Task<ResultMessageDto> Create(ApplicantAdditionalLicenseDto dto);
        Task<ApiItemResponse<ApplicantAdditionalLicenseDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ApplicantAdditionalLicenseDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ApplicantAdditionalLicenseDto dto);
		Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetAllByLicenseTypeId(int ApplicantId);
		Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetList();
        Task<bool> IsRegistrationNumberUniqueAsync(int applicantId, int licenseTypeId);
        Task<List<ApplicantAdditionalLicenseDto>> GetFiltered(ApplicantAddLicenseSearchDto searchDto);
        Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetListS();
        Task<List<ApplicantAdditionalLicenseDto>> GetApplicantAdditionalLicenses(int applicantId);
      
    }
}
