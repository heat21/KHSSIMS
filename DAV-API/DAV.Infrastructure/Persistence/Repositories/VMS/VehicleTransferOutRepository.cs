using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;

namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class VehicleTransferOutRepository : GenericRepository<VehicleTransferOut>, IVehicleTransferOutRepository
    {
        private readonly DaVDbContext _context;

        public VehicleTransferOutRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleTransferOut>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleTransferOut>();

            list = await _context.VehicleTransferOut.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
