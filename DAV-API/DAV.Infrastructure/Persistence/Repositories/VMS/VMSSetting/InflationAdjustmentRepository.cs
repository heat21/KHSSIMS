using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class InflationAdjustmentRepository : GenericRepository<InflationAdjustment>, IInflationAdjustmentRepository
    {
        private readonly DaVDbContext _context;

        public InflationAdjustmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InflationAdjustment>> GetPageable(Pageable pageable)
        {
            var list = new List<InflationAdjustment>();

            list = await _context.InflationAdjustment.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
