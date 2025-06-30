using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS
{
    public class PromotionPolicyRepository : GenericRepository<PromotionPolicy>, IPromotionPolicyRepository
    {
        private readonly DaVDbContext _context;

        public PromotionPolicyRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<PromotionPolicy> Queryable()
        {
            return _context.PromotionPolicys.AsQueryable();
        }

        public async Task<Page<PromotionPolicy>> GetPageable(Pageable pageable)
        {
            var list = await _context.PromotionPolicys.ToListAsync();
            return list.UsePageable(pageable);
        }
    }
}
