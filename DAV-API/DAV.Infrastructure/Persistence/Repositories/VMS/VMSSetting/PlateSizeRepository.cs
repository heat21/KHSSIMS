using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;


namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class PlateSizeRepository : GenericRepository<PlateSize>, IPlateSizeRepository
    {
        private readonly DaVDbContext _context;

        public PlateSizeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<PlateSize>> GetPageable(Pageable pageable)
        {
            var list = new List<PlateSize>();

            list = await _context.PlateSize.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
