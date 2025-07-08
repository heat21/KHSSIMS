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
    public class AssessmentTypeRepository : GenericRepository<AssessmentType>, IAssessmentTypeRepository
    {
        private readonly DaVDbContext _context;

        public AssessmentTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<AssessmentType>> GetPageable(Pageable pageable)
        {
            var list = new List<AssessmentType>();

            list = await _context.AssessmentType.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

