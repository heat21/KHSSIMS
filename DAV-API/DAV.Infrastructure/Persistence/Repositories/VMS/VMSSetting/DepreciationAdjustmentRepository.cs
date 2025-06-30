using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;


namespace DAV.Infrastructure.Persistence.Repositories.VMS.Setting

{
    public class DepreciationAdjustmentRepository : GenericRepository<DepreciationAdjustment>, IDepreciationAdjustmentRepository
    {
        private readonly DaVDbContext _context;

        public DepreciationAdjustmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<DepreciationAdjustment>> GetPageable(Pageable pageable)
        {
            var list = new List<DepreciationAdjustment>();

            list = await _context.DepreciationAdjustment.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
