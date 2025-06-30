using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public interface ILicenseDocumentAttachmentService
	{
        Task<ResultMessageDto> Create(LicenseDocumentAttachmentDto dto);
        Task<ApiItemResponse<LicenseDocumentAttachmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseDocumentAttachmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LicenseDocumentAttachmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LicenseDocumentAttachmentDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
