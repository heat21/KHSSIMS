using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IPaymentOrderTypeRepository : IGenericRepository<PaymentOrderType>
    {
        Task<Page<PaymentOrderType>> GetPageable(Pageable pageable);
        Task<Page<PaymentOrderType>> GetPageable(Pageable pageable, string? code, string? description, int paymentCategory);
        Task<PaymentOrderType> GetById(int id);
    }
}
