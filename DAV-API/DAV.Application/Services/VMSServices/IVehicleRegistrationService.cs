using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.VMSServices
{
    public interface IVehicleRegistrationService
    {
        Task<ResultMessageDto> Create(VehicleRegistrationDto dto);
        Task<ApiItemResponse<VehicleRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<VehicleRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(VehicleRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<VehicleRegistrationDto>> GetList();
        Task<IReadOnlyList<VehicleRegistrationDto>> GetListS();
        Task<IReadOnlyList<VehicleRegistrationDto>> GetListById(int id);
        Task<IReadOnlyList<VehicleRegistrationDto>> GetByMajorId(int id); // Update here
        Task<List<VehicleRegistrationDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleRegistrationDto>> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId);
        Task<IReadOnlyList<VehicleRegistrationDto>> GetByVehicleRegistrationIdEntrydateLessThanOneYearAsync(int vehicleRegistrationId);
       // Task<List<VehicleRegistrationDto>> GetVehiclesFilteredAsync(DateTime fromDate, DateTime upDate,VehicleSourceType);

		Task<VehicleInformationDto> GetVehicleInfoAsync(VehicleRegistrationSearchDto searchingdto);
		Task<VehicleInformationDto> GetOwnerInfoAsync(VehicleRegistrationSearchDto searchingdto);
        //Task<VehicleInformationDto> GetVehicleInfoAsync(int VehicleRegistrationId);
        //Task<VehicleInformationDto> GetPreviousVehicleInfoAsync(int vehicleRegistrationId);
    }
}
