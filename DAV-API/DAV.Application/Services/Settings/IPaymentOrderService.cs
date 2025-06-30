using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Common;

namespace DAV.Application.Services.Settings
{
    public interface IPaymentOrderService
    {
        Task<ResultMessageDto> Create(PaymentOrderDto dto);
        Task<ApiItemResponse<PaymentOrderDto>> GetAll(Pageable pageable);
        Task<ApiItemResponse<PaymentOrderDto>> GetAll(Pageable pageable, PaymentCategory category, int? paymentOrderId, string? paymentReference, DateTime? date);
        Task<ApiDetailResponse<PaymentOrderDto>> GetById(int id);
        Task<PaymentOrder> GetOrderById(int id);
        Task<ResultMessageDto> Edit(PaymentOrderDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PaymentOrderDto>> GetList();
        Task<IReadOnlyList<PaymentOrderDto>> GetListByCategoryAndSourceId(PaymentCategory category, int sourceId);
        Task<IReadOnlyList<PaymentOrderDto>> GetListByCategory(PaymentCategory category);
		//ApiDetailResponse<List<LookUpReadModel>> GetPaymentOrder(string language);
	}
}