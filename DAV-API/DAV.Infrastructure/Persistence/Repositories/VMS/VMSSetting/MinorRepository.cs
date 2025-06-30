using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class MinorRepository : GenericRepository<Minor>, IMinorRepository
    {
        private readonly DaVDbContext _context;

        public MinorRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Minor>> GetPageable(Pageable pageable)
        {
            var list = new List<Minor>();

            list = await _context.Minor.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
