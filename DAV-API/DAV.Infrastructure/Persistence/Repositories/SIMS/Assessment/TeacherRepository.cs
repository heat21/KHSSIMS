using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Settings;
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
    public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
    {
        private readonly DaVDbContext _context;

        public TeacherRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Teacher>> GetPageable(Pageable pageable)
        {
            var list = new List<Teacher>();

            list = await _context.Teachers.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
