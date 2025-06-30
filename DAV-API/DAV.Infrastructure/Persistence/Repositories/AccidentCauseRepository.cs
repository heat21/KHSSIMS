using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;

namespace DAV.Infrastructure.Persistence.Repositories
{
    public class AccidentCauseRepository : GenericRepository<AccidentCause>, IAccidentCauseRepository
    {
        private readonly DaVDbContext _context;

        public AccidentCauseRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<AccidentCause>> GetPageable(Pageable pageable)
        {
            var list = new List<AccidentCause>();

            list = await _context.AccidentCauses.ToListAsync();

            return list.UsePageable(pageable);
        }
    }
}
