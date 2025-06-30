using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.VMS;
namespace DAV.Application.Services.GMSServices
{
    public interface IGarageFileAttachmentService
    {
        Task<ResultMessageDto> Create(GarageFileAttachmentDto dto);
        Task<ApiItemResponse<GarageFileAttachmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<GarageFileAttachmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(GarageFileAttachmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<GarageFileAttachmentDto>> GetList();
        //Task Create(VehicleRegistration.FileAttachment fileAttachment);
        //Task GetListByVehicleRegistrationId(int vehicleRegistrationId);
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterService(string language);
    }
}