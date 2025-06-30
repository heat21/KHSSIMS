using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;

namespace DAV.Application.Services.GMSServices
{
	public interface IManPowerService
	{
		Task<ResultMessageDto> Create(ManPowerDto dto);
		Task<ApiItemResponse<ManPowerDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<ManPowerDto>> GetById(int id);
		Task<ResultMessageDto> Edit(ManPowerDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<ManPowerDto>> GetList();
		//ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistration(string language);
	}
}