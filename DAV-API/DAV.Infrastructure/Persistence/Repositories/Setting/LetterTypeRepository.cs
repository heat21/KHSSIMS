using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;

namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class LetterTypeRepository : GenericRepository<LetterType>, ILetterTypeRepository
    {
        private readonly DaVDbContext _context;

        public LetterTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LetterType>> GetPageable(Pageable pageable)
        {
            var list = new List<LetterType>();

            list = await _context.LetterType.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
