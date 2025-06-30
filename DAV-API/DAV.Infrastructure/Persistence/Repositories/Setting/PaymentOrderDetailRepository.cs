using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;
using System.Collections.Generic;

namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class PaymentOrderDetailRepository : GenericRepository<PaymentOrderDetail>, IPaymentOrderDetailRepository
    {
        private readonly DaVDbContext _context;

        public PaymentOrderDetailRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<PaymentOrderDetail>> GetPageable(Pageable pageable)
        {
            var list = new List<PaymentOrderDetail>();

            list = await _context.PaymentOrderDetail.ToListAsync();

            return list.UsePageable(pageable);
        }

        public async Task<IReadOnlyList<PaymentOrderDetail>> GetByPaymentOrderId(int paymentOrderId)
		{
			var list = await _context
                .PaymentOrderDetail
                .AsNoTracking()
                .Where(d => d.PaymentOrderId == paymentOrderId)
                .ToListAsync();
			return list;
		}
        public async Task<IReadOnlyList<PaymentOrderDetail>> GetByPaymentOrderTypeId(int paymentOrderTypeId)
		{
			var list = await _context
                .PaymentOrderDetail
                .AsNoTracking()
                .Where(d => d.PaymentOrderTypeId == paymentOrderTypeId)
                .ToListAsync();
			return list;
		}
    }
}
