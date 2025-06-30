using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;

namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class RegionRepository : GenericRepository<Region>, IRegionRepository
    {
        private readonly DaVDbContext _context;

        public RegionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Region>> GetPageable(Pageable pageable)
        {
            var list = new List<Region>();

            list = await _context.Region.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
