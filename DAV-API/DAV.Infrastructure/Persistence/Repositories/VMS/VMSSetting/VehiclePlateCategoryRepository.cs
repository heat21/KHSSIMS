using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class VehiclePlateCategoryRepository : GenericRepository<VehiclePlateCategory>, IVehiclePlateCategoryRepository
    {
        private readonly DaVDbContext _context;

        public VehiclePlateCategoryRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehiclePlateCategory>> GetPageable(Pageable pageable)
        {
            var list = new List<VehiclePlateCategory>();

            list = await _context.VehiclePlateCategory.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
