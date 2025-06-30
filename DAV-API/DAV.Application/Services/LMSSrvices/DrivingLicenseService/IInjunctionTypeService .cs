using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface IInjunctionTypeService
    {
        Task<ResultMessageDto> Create(InjunctionTypeDto dto);
        Task<ApiItemResponse<InjunctionTypeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<InjunctionTypeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(InjunctionTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<InjunctionTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
