using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.TMS;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.TMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.TMS
{

    public class WantedDriverRepository : GenericRepository<WantedDriver>, IWantedDriverRepository
    {
        private readonly DaVDbContext _context;

        public WantedDriverRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<WantedDriver>> GetPageable(Pageable pageable)
        {
            var list = new List<WantedDriver>();

            list = await _context.WantedDrivers.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
