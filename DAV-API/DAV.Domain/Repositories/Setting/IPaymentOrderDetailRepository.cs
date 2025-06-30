using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Settings;
namespace DAV.Domain.Repositories.Settings
{
    public interface IPaymentOrderDetailRepository : IGenericRepository<PaymentOrderDetail>
    {
        Task<Page<PaymentOrderDetail>> GetPageable(Pageable pageable);
        Task<IReadOnlyList<PaymentOrderDetail>> GetByPaymentOrderId(int paymentOrderId);
        Task<IReadOnlyList<PaymentOrderDetail>> GetByPaymentOrderTypeId(int paymentOrderTypeId);
    }
}
