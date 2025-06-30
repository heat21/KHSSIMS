using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface ILicenseTypeService
    {
        Task<ResultMessageDto> Create(LicenseTypeDto dto);
        Task<ApiItemResponse<LicenseTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LicenseTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LicenseTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
