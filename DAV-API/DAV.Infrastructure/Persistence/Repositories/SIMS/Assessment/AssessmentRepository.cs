using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;

using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo
{
    public class AssessmentRepository : GenericRepository<Assessment>, IAssessmentRepository
	{
        private readonly DaVDbContext _context;

        public AssessmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Assessment>> GetPageable(Pageable pageable)
        {
            var list = new List<Assessment>();

            list = await _context.Assessments.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
