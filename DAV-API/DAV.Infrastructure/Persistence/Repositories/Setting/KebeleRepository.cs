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
    public class KebeleRepository : GenericRepository<Kebele>, IKebeleRepository
    {
        private readonly DaVDbContext _context;

        public KebeleRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Kebele>> GetPageable(Pageable pageable)
        {
            var list = new List<Kebele>();

            list = await _context.Kebele.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
