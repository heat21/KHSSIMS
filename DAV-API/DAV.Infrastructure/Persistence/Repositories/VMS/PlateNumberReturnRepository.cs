using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;

namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class PlateNumberReturnRepository : GenericRepository<PlateNumberReturn>, IPlateNumberReturnRepository
    {
        private readonly DaVDbContext _context;

        public PlateNumberReturnRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<PlateNumberReturn>> GetPageable(Pageable pageable)
        {
            var list = new List<PlateNumberReturn>();

            list = await _context.PlateNumberReturn.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
