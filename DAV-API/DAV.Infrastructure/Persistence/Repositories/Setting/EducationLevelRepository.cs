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
using System.Linq.Expressions;

namespace DAV.Infrastructure.Persistence.Repositories.Settings

{
    public class EducationLevelRepository : GenericRepository<EducationLevel>, IEducationLevelRepository
    {
        private readonly DaVDbContext _context;

        public EducationLevelRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<EducationLevel>> GetPageable(Pageable pageable)
        {
            var list = new List<EducationLevel>();

            list = await _context.EducationLevel.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<bool> AnyAsync(Expression<Func<EducationLevel, bool>> predicate)
        {
            return await _context.EducationLevel.AnyAsync(predicate);
        }
        public async Task<EducationLevel?> FindAsync(Expression<Func<EducationLevel, bool>> predicate)
        {
            return await _context.EducationLevel.FirstOrDefaultAsync(predicate);
        }
    }
}

