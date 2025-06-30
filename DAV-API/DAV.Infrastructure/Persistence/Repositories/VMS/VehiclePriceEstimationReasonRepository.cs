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
    public class VehiclePriceEstimationReasonRepository : GenericRepository<VehiclePriceEstimationReason>, IVehiclePriceEstimationReasonRepository
    {
        private readonly DaVDbContext _context;

        public VehiclePriceEstimationReasonRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehiclePriceEstimationReason>> GetPageable(Pageable pageable)
        {
            var list = new List<VehiclePriceEstimationReason>();

            list = await _context.VehiclePriceEstimationReason.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
