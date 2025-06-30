using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;

namespace DAV.Application.Services.GMSServices
{
	public interface IAreaofWorkService
	{
		Task<ResultMessageDto> Create(AreaofWorkDto dto);
		Task<ApiItemResponse<AreaofWorkDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<AreaofWorkDto>> GetById(int id);
		Task<ResultMessageDto> Edit(AreaofWorkDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<AreaofWorkDto>> GetList();
		//ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistration(string language);
	}
}