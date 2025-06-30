using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehicleOwnershipCertificateService
    {
        Task<ResultMessageDto> Create(VehicleOwnershipCertificateDto dto);
        Task<ApiItemResponse<VehicleOwnershipCertificateDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleOwnershipCertificateDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleOwnershipCertificateDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetList();
        Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetListByVehicleId(int vehicleId);
        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);
        Task<VehicleOwnershipCertificateDto> GetCurrentCertificate(int vehicleId);
        Task<ApiItemResponse<VehicleOwnershipCertificateDto>> GetAll(Pageable pageable, int? OwnershipNumber, int? VehiclId, string? CreatedBy, DateTime? date);
        Task<List<VehicleOwnershipCertificateDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetDefualList();


        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleOwnershipCertificate(string language);
    }
}