using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;
using DAV.Domain.Common;

namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class PaymentOrderTypeRepository : GenericRepository<PaymentOrderType>, IPaymentOrderTypeRepository
    {
        private readonly DaVDbContext _context;

        public PaymentOrderTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<PaymentOrderType>> GetPageable(Pageable pageable)
        {
            var list = _context.PaymentOrderType
                 .AsNoTracking()
                 .OrderByDescending(p => p.PaymentOrderTypeId);
            return list.UsePageable(pageable);
        }
        public async Task<Page<PaymentOrderType>> GetPageable(Pageable pageable, string? code, string? description, int paymentCategory)
        {
            var list = _context.PaymentOrderType
                 .AsNoTracking()
                 .Include(p => p.PaymentOrders)
                 .OrderByDescending(p => p.PaymentOrderTypeId)
                 .AsQueryable();
            if (!string.IsNullOrEmpty(code))
            {
                list = list
                    .Where(p => !string.IsNullOrEmpty(code) && p.Code.Contains(code));
            }
            if (!string.IsNullOrEmpty(description))
            {
                list = list
                    .Where(p => p.Description != null && p.Description.Contains(description));
            }
            if(paymentCategory != -1)
            {
                list = list
                    .Where(p => p.PaymentCategory == (PaymentCategory)paymentCategory);
            }
            return list.UsePageable(pageable);
        }
        public async Task<PaymentOrderType?> GetById(int id)
        {
            return await _context.PaymentOrderType
                .AsNoTracking()
                .Include(p => p.PaymentOrders)
                .FirstOrDefaultAsync(p => p.PaymentOrderTypeId == id);
        }
    }
}
