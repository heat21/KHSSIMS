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
    public class LetterTemplatesRepository : GenericRepository<LetterTemplates>, ILetterTemplatesRepository
    {
        private readonly DaVDbContext _context;

        public LetterTemplatesRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LetterTemplates>> GetPageable(Pageable pageable)
        {
            var list = new List<LetterTemplates>();

            list = await _context.LetterTemplates.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
