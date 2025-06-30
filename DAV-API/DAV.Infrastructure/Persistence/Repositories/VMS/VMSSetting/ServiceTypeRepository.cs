using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class ServiceTypeRepository : GenericRepository<ServiceType>, IServiceTypeRepository
    {
        private readonly DaVDbContext _context;

        public ServiceTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ServiceType>> GetPageable(Pageable pageable)
        {
            var list = new List<ServiceType>();

            list = await _context.ServiceType.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
