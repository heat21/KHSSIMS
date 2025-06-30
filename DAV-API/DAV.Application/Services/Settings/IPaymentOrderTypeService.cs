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
    public interface IPaymentOrderTypeService
    {
        Task<ResultMessageDto> Create(PaymentOrderTypeDto dto);
        Task<ApiItemResponse<PaymentOrderTypeDto>> GetAll(Pageable pageable, string? code, string? description, int paymentCategory);
        Task<ApiDetailResponse<PaymentOrderTypeDto>> GetById(int id);
        Task<PaymentOrderType> GetOrderTypeById(int id);
        Task<ResultMessageDto> Edit(PaymentOrderTypeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PaymentOrderTypeDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetPaymentOrderType(string language);
    }
}