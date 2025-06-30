using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public interface IApplicantDocumentService
    {
        Task<ResultMessageDto> Create(ApplicantDocumentDto dto);
        Task<ApiItemResponse<ApplicantDocumentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ApplicantDocumentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ApplicantDocumentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ApplicantDocumentDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
