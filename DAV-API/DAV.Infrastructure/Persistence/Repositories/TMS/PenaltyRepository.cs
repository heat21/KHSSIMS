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

    public class PenaltyRepository : GenericRepository<Penalty>, IPenaltyRepository
    {
        private readonly DaVDbContext _context;

        public PenaltyRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Penalty>> GetPageable(Pageable pageable)
        {
            var list = new List<Penalty>();

            list = await _context.Penalties.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

