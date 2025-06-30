using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    public interface IAnnualInspectionService
    {
        Task<ResultMessageDto> Create(AnnualInspectionDto dto);
        Task<ApiItemResponse<AnnualInspectionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<AnnualInspectionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AnnualInspectionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<AnnualInspectionDto>> GetList();
        Task<AnnualInspectionDto> GetCurrentInspection(int vehicleId);
        Task<List<AnnualInspectionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<AnnualInspectionDto>> GetDefualList();


        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleInspection(string language);
    }
}