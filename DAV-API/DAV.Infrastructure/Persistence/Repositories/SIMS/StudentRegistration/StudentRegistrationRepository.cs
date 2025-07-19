using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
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
    public class StudentRegistrationRepository : GenericRepository<Domain.Models.SIMS.StudentRegistration.StudentRegistration>, IStudentRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public StudentRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Domain.Models.SIMS.StudentRegistration.StudentRegistration> GetStudentForRegistration(int id)
        {
            return await _context.StudentBio
                .AsNoTracking()
                .Where(s => s.StudentBioId == id)
                .Select(s => new StudentRegistration
                {
                    PhoneNumber = s.PhoneNumber,
                    MiddleName = s.MiddleName,
                    BirthDate = s.BirthDate,
                    CreatedBy = s.CreatedBy,
                    StudentRegistrationId = s.StudentRegistrationId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    AcadamicYear = s.AcadamicYearCompleted,

                    GradeLevel = (GradeLevel)(
                (int)s.GradeLevel == 0 ? 9 :
                (int)s.GradeLevel == 1 ? 10 :
                (int)s.GradeLevel == 2 ? 11 :
                (int)s.GradeLevel == 3 ? 12 :
                (int)s.GradeLevel)

                })
                .FirstOrDefaultAsync();
        }

       
        public async Task<Page<Domain.Models.SIMS.StudentRegistration.StudentRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<Domain.Models.SIMS.StudentRegistration.StudentRegistration>();

            list = await _context.StudentRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }

		//public async Task<List<StudentRegistration>> GetStudentsByCourseIdAsync(int courseId)
		//{
		//	return await _context.StudentCourses
		//		.Where(sc => sc.CourseId == courseId)
		//		.Include(sc => sc.Student)
		//		.Select(sc => sc.Student)
		//		.Distinct()
		//		.ToListAsync();
		//}

	}
}
