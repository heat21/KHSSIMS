using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public interface INotificationService
    {
        Task<ResultMessageDto> Create(NotificationDto dto);
        Task<ApiItemResponse<NotificationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<NotificationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(NotificationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<NotificationDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
