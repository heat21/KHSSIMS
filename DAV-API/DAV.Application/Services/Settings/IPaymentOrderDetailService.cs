using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;

namespace DAV.Application.Services.Settings
{
    public interface IPaymentOrderDetailService
	{
        Task<ResultMessageDto> Create(PaymentOrderDetailDto dto);
        Task<ApiItemResponse<PaymentOrderDetailDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PaymentOrderDetailDto>> GetById(int id);
        Task<PaymentOrderDetail> GetOrderById(int id);
        Task<ResultMessageDto> Edit(PaymentOrderDetailDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PaymentOrderDetailDto>> GetList();
        Task<IReadOnlyList<PaymentOrderDetailDto>> GetListByPaymentOrderId(int orderId);
        //ApiDetailResponse<List<LookUpReadModel>> GetPaymentOrder(string language);
    }
}