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
    public class TeacherCourseAssignRepository : GenericRepository<TeacherCourseAssign>, ITeacherCourseAssignRepository
    {
        private readonly DaVDbContext _context;

        public TeacherCourseAssignRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<TeacherCourseAssign>> GetPageable(Pageable pageable)
        {
            var list = new List<TeacherCourseAssign>();

            list = await _context.TeacherCourseAssigns.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
