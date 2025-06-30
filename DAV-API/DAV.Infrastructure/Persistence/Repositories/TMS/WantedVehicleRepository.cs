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
    public class WantedVehicleRepository : GenericRepository<WantedVehicle>, IWantedVehicleRepository
    {
        private readonly DaVDbContext _context;

        public WantedVehicleRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<WantedVehicle>> GetPageable(Pageable pageable)
        {
            var list = new List<WantedVehicle>();

            list = await _context.WantedVehicles.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
