using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;

namespace DAV.Application.Services.GMSServices
{
	public interface IMaterialService
	{
		Task<ResultMessageDto> Create(MaterialDto dto);
		Task<ApiItemResponse<MaterialDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<MaterialDto>> GetById(int id);
		Task<ResultMessageDto> Edit(MaterialDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<MaterialDto>> GetList();
		//ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistration(string language);
	}
}