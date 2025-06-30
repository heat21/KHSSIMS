using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Models.GMS;

namespace DAV.Infrastructure.Persistence.Repositories
{
    public class InspectorTechnicianRegistrationRepository : GenericRepository<InspectorTechnicianRegistration>, IInspectorTechnicianRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public InspectorTechnicianRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InspectorTechnicianRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectorTechnicianRegistration>();

            list = await _context.InspectorTechnicianRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
