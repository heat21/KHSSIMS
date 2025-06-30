using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class ThirdPartyRegistrationRepository : GenericRepository<ThirdPartyRegistration>, IThirdPartyRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public ThirdPartyRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ThirdPartyRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<ThirdPartyRegistration>();

            list = await _context.ThridPartyRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
