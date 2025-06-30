//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Common;
//using DAV.Domain.Common.Pagination;
//using DAV.Domain.Models;
//using DAV.Application.Dtos;
//using DAV.Domain.ReadModel;
//using DAV.Application.Dtos.VMS;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Dtos.VMS.VMSSetting;

//namespace DAV.Application.Services.Settings
//{
//    public interface IOwnerService
//    {
//        Task<ResultMessageDto> Create(OwnerDto dto);
//        Task<ApiItemResponse<OwnerDto>> GetAll(Pageable pageable);
//        Task<ApiDetailResponse<OwnerDto>> GetById(int id);
//        Task<ResultMessageDto> Edit(OwnerDto dto);
//        Task<ResultMessageDto> Delete(int id);
//        Task<IReadOnlyList<OwnerDto>> GetList();
//        Task<IReadOnlyList<OwnerDto>> GetListS();
//        Task<OwnerDto> GetMaxInjectedOwner(int vehicleInjunctionId);


//        Task<IReadOnlyList<OwnerDto>> GetListByVehicleId(int vehicleId);
//        Task<IReadOnlyList<OwnerDto>> GetListByVehicleIds(int vehicleId);
//        Task<OwnerDto> GetCurrentOwner(int vehicleId);
//        Task<OwnerDto> GetOwnerByEstimationId(int estimationId);
//        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);
//        Task<List<OwnerDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);

//        //ApiDetailResponse<List<LookUpReadModel>> GetOwner(string language);
//    }
//}