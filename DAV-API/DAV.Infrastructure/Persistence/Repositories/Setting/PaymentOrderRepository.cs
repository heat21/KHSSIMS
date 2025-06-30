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
	public class PaymentOrderRepository : GenericRepository<PaymentOrder>, IPaymentOrderRepository
	{
		private readonly DaVDbContext _context;

		public PaymentOrderRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<PaymentOrder>> GetPageable(Pageable pageable)
		{
			var list = new List<PaymentOrder>();

			list = await _context.PaymentOrder.ToListAsync();

			return list.UsePageable(pageable);
		}
		public async Task<Page<PaymentOrder>> GetPageable(Pageable pageable, PaymentCategory category, int? paymentOrderId, string? paymentReference, DateTime? date)
		{
			var list =  _context
				 .PaymentOrder
				 .AsNoTracking()
				 .Include(p => p.PaymentOrderType)
				 .Where(p => p.PaymentCategory == category)
				 .OrderByDescending(p => p.PaymentOrderId)
				 .AsEnumerable();
			if (paymentOrderId.HasValue)
			{
				list = list
					.Where(p => p.PaymentOrderId == paymentOrderId);
			}
			if (!string.IsNullOrEmpty(paymentReference))
			{
				list = list
					.Where(p => p.PaymentReference.Contains(paymentReference));
			}
			if (date.HasValue)
			{
				list = list
					.Where(p => p.Date.GetValueOrDefault().Date == date.Value.Date);
			}

			return list.UsePageable(pageable);
		}
		public async Task<IReadOnlyList<PaymentOrderType>> GetPaymentOrderTypesById(List<int> typeIds)
		{
			var list =  _context
				 .PaymentOrderType
				 .AsNoTracking()
				 .AsEnumerable()
				 .Where(p => typeIds.Contains(p.PaymentOrderTypeId))
				 .ToList();

			return list;
		}
	}
}
