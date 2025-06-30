using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface ILicenseInjunctionService
    {
        Task<ResultMessageDto> Create(LicenseInjunctionDto dto);
        Task<ApiItemResponse<LicenseInjunctionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseInjunctionDto>> GetById(int id);
       // Task<ApiDetailResponse<LicenseDto>> GetByPaymentId(int id);
        Task<ResultMessageDto> Edit(LicenseInjunctionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<ApiDetailResponse<List<LicenseInjunctionDto>>> GetByLicenseId(int licenseId);
        Task<IReadOnlyList<LicenseInjunctionDto>> GetList();
       // Task Edit(ApiDetailResponse<LicenseInjunctionDto> existingInjunction);
        //Task<ApiDetailResponse<LicenseInjunctionDto>> GetByLicenseId(int licenseId);
        // Task<bool> IsRegistrationNumberUniqueAsync( int? applicantId);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
        //Task<List<LicenseDto>> GetFiltered(LicenseSearchDto searchDto);
        //Task<IReadOnlyList<LicenseDto>> GetListS();
    }
   
}
