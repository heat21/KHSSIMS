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
    public class WeredaRepository : GenericRepository<Wereda>, IWeredaRepository
    {
        private readonly DaVDbContext _context;

        public WeredaRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Wereda>> GetPageable(Pageable pageable)
        {
            var list = new List<Wereda>();

            list = await _context.Wereda.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
