using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Application.Dtos.VMS.VMSSetting;
using static QuestPDF.Helpers.Colors;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface ILicenseService
    {
        Task<ResultMessageDto> Create(LicenseDto dto);
        Task<ApiItemResponse<LicenseDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseDto>> GetById(int id);
        Task<ApiDetailResponse<LicenseDto>> GetByPaymentId(int id);
        Task<ResultMessageDto> Edit(LicenseDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LicenseDto>> GetList();
        Task<IReadOnlyList<LicenseDto>> GetListById(int id);
        Task<bool> IsRegistrationNumberUniqueAsync( int? applicantId, int licenseId);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
        Task<bool> IsTransferLicenseUniqueAsync(string? PhoneNumber, string? FullName, int licenseTypeId, string? oldLicence);

        Task<List<LicenseDto>> GetFiltered(LicenseSearchDto searchDto);
        Task<IReadOnlyList<LicenseDto>> GetListS();
        Task<ApiDetailResponse<LicenseDto>> GetByApplicantId(int applicantId);
       // Task<ApiDetailResponse<LicenseDto>> GetByApplicantUniqId(int applicantId);
        Task<DriversInformationDto> GetDriversInfoAsync(LicenseInfoDto searchingdto);
    }
   
}
