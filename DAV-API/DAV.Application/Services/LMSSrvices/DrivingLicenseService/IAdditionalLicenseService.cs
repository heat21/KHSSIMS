using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using System.Linq.Expressions;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public interface IAdditionalLicenseService
    {
        Task<ResultMessageDto> Create(AdditionalLicenseDto dto);
        Task<ApiItemResponse<AdditionalLicenseDto>> GetAll(Pageable pageable);
        Task<IReadOnlyList<AdditionalLicenseDto>> GetAllByLicenseId(int licenseId);
        Task<ApiDetailResponse<AdditionalLicenseDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AdditionalLicenseDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<bool> IsRegistrationNumberUniqueAsync(int licenseId, int licenseTypeId);
        Task<IReadOnlyList<AdditionalLicenseDto>> GetList();
        Task<ApiDetailResponse<AdditionalLicenseDto>> GetByLicenseAndLicenseTypeId(int licenseId, int licenseType);
        //Task<bool> AnyAsync(Expression<Func<AdditionalLicenseDto, bool>> predicate);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
