using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Models.SIMS.StudentBioInfo;


namespace DAV.Domain.Repositories
{
public class StudentCourseRegistrationRepository : GenericRepository<StudentCourseRegistration>, IStudentCourseRegistrationRepository

    {
        private readonly DaVDbContext _context;

        public StudentCourseRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task RegisterStudentAsync(StudentCourseRegistration registration)
        {
            await _context.StudentCourseRegistrations.AddAsync(registration);
            await _context.SaveChangesAsync();
        }

        public async Task RegisterBulkAsync(IEnumerable<StudentCourseRegistration> registrations)
        {
            await _context.StudentCourseRegistrations.AddRangeAsync(registrations);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsRegisteredAsync(int studentId, int courseId, int semesterId)
        {
            return await _context.StudentCourseRegistrations
                .AnyAsync(r => r.StudentBioId == studentId &&
                              r.CurriculumCourseId == courseId &&
                              r.SemesterId == semesterId);
        }

        public async Task<IEnumerable<CurriculumCourse>> GetCoursesByGradeLevelAsync(int gradeLevel)
        {
            return await _context.CurriculumCourses
                .Where(c => c.GradeLevel == gradeLevel && c.Status == "Active")
                .ToListAsync();
        }

        public async Task<IEnumerable<Semester>> GetActiveSemestersAsync()
        {
            var today = DateTime.Today;
            return await _context.Semesters
                .Where(s => s.RegistrationOpen <= today && today <= s.RegistrationClose)
                .ToListAsync();
        }
        public async Task<List<StudentBio>> GetStudentsByAssessmentIdAsync(int assessmentId)
        {
            var assessment = await _context.Assessments
                .Include(a => a.Course) // or CurriculumCourse, based on your design
                .FirstOrDefaultAsync(a => a.AssessmentId == assessmentId);

            if (assessment == null || assessment.Course == null)
                return new List<StudentBio>();

            return await _context.StudentCourseRegistrations
                .Where(r => r.CurriculumCourseId == assessment.Course.Id)
                .Include(r => r.StudentBio)
                .Select(r => r.StudentBio)
                .ToListAsync();
        }
    }
}
