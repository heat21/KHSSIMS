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
    public interface IVehicleOwnershipTransferService
    {
        Task<ResultMessageDto> Create(VehicleOwnershipTransferDto dto);
        Task<ApiItemResponse<VehicleOwnershipTransferDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleOwnershipTransferDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleOwnershipTransferDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleOwnershipTransferDto>> GetList();
        //Task<VehicleOwnershipTransferDto> GetCurrentvehicle(int vehicleId);
        Task<List<VehicleOwnershipTransferDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleOwnershipTransferDto>> GetDefualList();
        //Task<bool> IsServiceNumberUniqueAsync(int vehicleRegistrationId, int estimationid);

        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleOwnershipTransfer(string language);
    }
}