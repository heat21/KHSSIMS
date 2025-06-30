using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.Setting

{
    public class CompanyMadeRepository : GenericRepository<CompanyMade>, ICompanyMadeRepository
    {
        private readonly DaVDbContext _context;

        public CompanyMadeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<CompanyMade>> GetPageable(Pageable pageable)
        {
            var list = new List<CompanyMade>();

            list = await _context.CompanyMade.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
