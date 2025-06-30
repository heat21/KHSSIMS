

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
    public class MaterialRepository : GenericRepository<Material>, IMaterialRepository
    {
        private readonly DaVDbContext _context;

        public MaterialRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Material>> GetPageable(Pageable pageable)
        {
            var list = new List<Material>();

            list = await _context.Material.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
