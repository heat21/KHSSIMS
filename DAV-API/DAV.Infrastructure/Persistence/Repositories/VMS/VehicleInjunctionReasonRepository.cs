using DAV.Domain.Models.VMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using System;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Repositories.VMS;



namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class VehicleInjunctionReasonRepository : GenericRepository<VehicleInjunctionReason>, IVehicleInjunctionReasonRepository
    {
        private readonly DaVDbContext _context;

        public VehicleInjunctionReasonRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleInjunctionReason>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleInjunctionReason>();

            list = await _context.VehicleInjunctionReasons.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

