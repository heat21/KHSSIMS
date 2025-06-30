

using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
namespace DAV.Infrastructure.Persistence.Repositories.GMSSetting

{
    public class AreaofWorkRepository : GenericRepository<AreaofWork>, IAreaofWorkRepository
    {
        private readonly DaVDbContext _context;

        public AreaofWorkRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<AreaofWork>> GetPageable(Pageable pageable)
        {
            var list = new List<AreaofWork>();

            list = await _context.AreaofWork.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
