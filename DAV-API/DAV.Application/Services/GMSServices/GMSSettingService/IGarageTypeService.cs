using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;

namespace DAV.Application.Services.GMSServices
{
	public interface IGarageTypeService
	{
		Task<ResultMessageDto> Create(GarageTypeDto dto);
		Task<ApiItemResponse<GarageTypeDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<GarageTypeDto>> GetById(int id);
		Task<ResultMessageDto> Edit(GarageTypeDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<GarageTypeDto>> GetList();
		//ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistration(string language);
	}
}