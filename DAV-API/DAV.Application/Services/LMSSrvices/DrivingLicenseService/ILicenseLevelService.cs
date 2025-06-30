using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface ILicenseLevelService
    {
        Task<ResultMessageDto> Create(LicenseLevelDto dto);
        Task<ApiItemResponse<LicenseLevelDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseLevelDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LicenseLevelDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LicenseLevelDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
