using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.Setting

{
    public class CountryMadeRepository : GenericRepository<CountryMade>, ICountryMadeRepository
    {
        private readonly DaVDbContext _context;

        public CountryMadeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<CountryMade>> GetPageable(Pageable pageable)
        {
            var list = new List<CountryMade>();

            list = await _context.CountryMade.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
