using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IPaymentOrderRepository : IGenericRepository<PaymentOrder>
    {
        Task<Page<PaymentOrder>> GetPageable(Pageable pageable);
        Task<Page<PaymentOrder>> GetPageable(Pageable pageable, PaymentCategory category, int? paymentOrderId, string? paymentReference, DateTime? date);
        Task<IReadOnlyList<PaymentOrderType>> GetPaymentOrderTypesById(List<int> typeIds);
    }
}
