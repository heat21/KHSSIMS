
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
    public class GarageTypeRepository : GenericRepository<GarageType>, IGarageTypeRepository
    {
        private readonly DaVDbContext _context;

        public GarageTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<GarageType>> GetPageable(Pageable pageable)
        {
            var list = new List<GarageType>();

            list = await _context.GarageType.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
