using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using Modules = DAV.Domain.Models.VMS.Modules;

using DAV.Application.Dtos.Settings;
using DAV.Domain.Common;
using DAV.Domain.Models.Settings;

namespace DAV.Application.Services.VMSServices
{
	public interface IGlobalOperationLogService
	{
		Task<ResultMessageDto> Create(GlobalOperationLogDto dto);
		Task<ApiItemResponse<GlobalOperationLogDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<GlobalOperationLogDto>> GetById(int id);
		Task<ResultMessageDto> Edit(GlobalOperationLogDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<GlobalOperationLogDto>> GetList();
		Task<ApiItemResponse<GlobalOperationLogDto>> GetAll(Pageable pageable, Modules category, int? paymentOrderId, string? paymentReference, DateTime? date, string? level, string? ipAddress);
		
		
		Task<IReadOnlyList<GlobalOperationLogDto>> GetListByCategoryAndSourceId(string sourceId);
		//Task<IReadOnlyList<GlobalOperationLogDto>> GetListByCategory(PaymentCategory category);

		//ApiDetailResponse<List<LookUpReadModel>> GetLetterService(string language);
	}
}