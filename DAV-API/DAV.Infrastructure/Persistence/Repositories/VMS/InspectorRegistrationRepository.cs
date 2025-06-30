using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;
namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class InspectorRegistrationRepository : GenericRepository<InspectorRegistration>, IInspectorRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public InspectorRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InspectorRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectorRegistration>();

            list = await _context.InspectorRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
