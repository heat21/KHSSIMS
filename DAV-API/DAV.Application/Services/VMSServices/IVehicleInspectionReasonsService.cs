using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
	public interface IVehicleInspectionReasonService
	{
		Task<ResultMessageDto> Create(VehicleInspectionReasonDto dto);
		Task<ApiItemResponse<VehicleInspectionReasonDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<VehicleInspectionReasonDto>> GetById(int id);
		Task<ResultMessageDto> Edit(VehicleInspectionReasonDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<VehicleInspectionReasonDto>> GetList();
		//ApiDetailResponse<List<LookUpReadModel>> GetVehicleInspectionReason(string language);
	}
}