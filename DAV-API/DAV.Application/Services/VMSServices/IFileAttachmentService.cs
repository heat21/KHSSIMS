using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IFileAttachmentService
    {
        Task<ResultMessageDto> Create(FileAttachmentDto dto);
        Task<ApiItemResponse<FileAttachmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<FileAttachmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(FileAttachmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<FileAttachmentDto>> GetList();
        //Task Create(VehicleRegistration.FileAttachment fileAttachment);
        //Task GetListByVehicleRegistrationId(int vehicleRegistrationId);
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterService(string language);
    }
}