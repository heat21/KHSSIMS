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
    public interface IAnnualInspectionforSpecialCaseService
    {
        Task<ResultMessageDto> Create(AnnualInspectionforSpecialCaseDto dto);
        Task<ApiItemResponse<AnnualInspectionforSpecialCaseDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<AnnualInspectionforSpecialCaseDto>> GetById(int id);
        Task<ResultMessageDto> Edit(AnnualInspectionforSpecialCaseDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<AnnualInspectionforSpecialCaseDto>> GetList();
        Task<AnnualInspectionforSpecialCaseDto> GetCurrentInspection(int vehicleId);
        Task<List<AnnualInspectionforSpecialCaseDto>> GetFiltered(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<AnnualInspectionforSpecialCaseDto>> GetDefualList();


        //ApiDetailResponse<List<LookUpReadModel>> GetVehicleInspection(string language);
    }
}