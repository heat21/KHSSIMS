using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.Setting

{
    public class ThirdPartyCategoryRepository : GenericRepository<ThirdPartyCategory>, IThirdPartyCategoryRepository
    {
        private readonly DaVDbContext _context;

        public ThirdPartyCategoryRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ThirdPartyCategory>> GetPageable(Pageable pageable)
        {
            var list = new List<ThirdPartyCategory>();

            list = await _context.ThridPartyCategory.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
