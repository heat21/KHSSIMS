using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;

using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo
{
    public class StudentBioRepository : GenericRepository<StudentBio>, IStudentBioRepository
    {
        private readonly DaVDbContext _context;

        public StudentBioRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<StudentBio>> GetPageable(Pageable pageable)
        {
            var list = new List<StudentBio>();

            list = await _context.StudentBio.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<List<StudentBio>> GetUnassignedByGradeLevelAsync(int gradeLevel)
        {
            int gradeValue = (int)gradeLevel;
            return await _context.StudentBio
                .Where(s => (int)s.GradeLevel == gradeValue)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<StudentBio>> GetStudentsByCourseIdAsync(int curriculumCourseId)
        {
            return await _context.StudentCourseRegistrations
                .Where(reg => reg.CurriculumCourseId == curriculumCourseId)
                .Include(reg => reg.StudentBio)
                .Select(reg => reg.StudentBio)
                .ToListAsync();
        }
        public async Task<StudentBio?> GetByIdAsync(int studentbioId)
        {
            return await _context.StudentBio.FindAsync(studentbioId);
        }
    }
}
