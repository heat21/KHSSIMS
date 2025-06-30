using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;

namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class LetterServiceRepository : GenericRepository<LetterService>, ILetterServiceRepository
    {
        private readonly DaVDbContext _context;

        public LetterServiceRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LetterService>> GetPageable(Pageable pageable)
        {
            var list = new List<LetterService>();

            list = await _context.LetterService.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
