using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;

namespace DAV.Infrastructure.Persistence.Repositories
{
    public class AccidentTypeRepository : GenericRepository<AccidentType>, IAccidentTypeRepository
    {
        private readonly DaVDbContext _context;

        public AccidentTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<AccidentType>> GetPageable(Pageable pageable)
        {
            var list = new List<AccidentType>();

            list = await _context.AccidentTypes.ToListAsync();

            return list.UsePageable(pageable);
        }
    }
}
