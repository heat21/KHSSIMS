using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS
{
    public class SubjectPassMarkRepository : GenericRepository<SubjectPassMark>, ISubjectPassMarkRepository
    {
        private readonly DaVDbContext _context;

        public SubjectPassMarkRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<SubjectPassMark> Queryable()
        {
            return _context.SubjectPassMarks.AsQueryable();
        }

        public async Task<Page<SubjectPassMark>> GetPageable(Pageable pageable)
        {
            var list = await _context.SubjectPassMarks.ToListAsync();
            return list.UsePageable(pageable);
        }
    }
}
