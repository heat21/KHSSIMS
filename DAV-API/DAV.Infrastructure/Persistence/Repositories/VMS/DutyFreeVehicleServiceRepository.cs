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
    public class DutyFreeVehicleServiceRepository : GenericRepository<DutyFreeVehicleService>, IDutyFreeVehicleServiceRepository
    {
        private readonly DaVDbContext _context;

        public DutyFreeVehicleServiceRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<DutyFreeVehicleService>> GetPageable(Pageable pageable)
        {
            var list = new List<DutyFreeVehicleService>();

            list = await _context.DutyFreeVehicleService.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
