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
    public class ZoneRepository : GenericRepository<Zone>, IZoneRepository
    {
        private readonly DaVDbContext _context;

        public ZoneRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Zone>> GetPageable(Pageable pageable)
        {
            var list = new List<Zone>();

            list = await _context.Zone.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
