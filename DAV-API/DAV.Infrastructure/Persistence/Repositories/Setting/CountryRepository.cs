using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.Settings;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Domain.Repositories.Settings;

namespace DAV.Infrastructure.Persistence.Repositories.Settings

{
    public class CountryRepository : GenericRepository<Country>, ICountryRepository
    {
        private readonly DaVDbContext _context;

        public CountryRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Country>> GetPageable(Pageable pageable)
        {
            var list = new List<Country>();

            list = await _context.Country.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

