using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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


        public async Task<bool> IsRegisteredAsync(int studentSectionId, int studentId, int courseId, int semesterId)
        {
            return await _context.StudentCourseRegistrations
                .AnyAsync(r => r.StudentBioId == studentId &&
                              r.CurriculumCourseId == courseId &&
                              r.SemesterId == semesterId &&
                              r.StudentSectionId == studentSectionId);
        }

        public async Task<List<StudentCourseRegistration>> GetAllAsync()
        {
            return await _context.StudentCourseRegistrations
                .Include(r => r.StudentBio)
                .Include(r => r.Semester)
                .Include(r => r.CurriculumCourse)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<StudentCourseRegistration> GetByIdAsync(int id)
        {
            return await _context.StudentCourseRegistrations
                .Include(r => r.StudentBio)
                .Include(r => r.Semester)
                .Include(r => r.CurriculumCourse)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<StudentCourseRegistrationDto> GetRegisteredCoursesWithDetailsAsync(int studentBioId, int semesterId)
        {
            var result = new StudentCourseRegistrationDto
            {
                StudentBioId = studentBioId,
                SemesterId = semesterId
            };

            // Get student details
            var student = await _context.StudentBio
                .Where(s => s.StudentBioId == studentBioId)
                .Select(s => new { s.FirstName, s.MiddleName, s.LastName })
                .FirstOrDefaultAsync();

            if (student != null)
            {
                result.StudentFullName = $"{student.FirstName} {student.MiddleName} {student.LastName}".Trim();
            }

            // Get semester details
            var semester = await _context.Semesters
                .Where(s => s.Id == semesterId)
                .Select(s => new { s.Name })
                .FirstOrDefaultAsync();

            if (semester != null)
            {
                result.SemesterName = semester.Name;
            }

            // Get registered courses with details
            var registeredCourses = await _context.StudentCourseRegistrations
                .Where(r => r.StudentBioId == studentBioId && r.SemesterId == semesterId)
                .Include(r => r.CurriculumCourse)
                .Select(r => new RegisteredCourseDto
                {
                    CurriculumCourseId = r.CurriculumCourseId,
                    CourseName = r.CurriculumCourse.SubjectName,
                    GradeLevel = r.CurriculumCourse.GradeLevel,
                    Status = r.Status
                })
                .ToListAsync();

            result.RegisteredCourses = registeredCourses;

            return result;
        }
        public async Task AddAsync(StudentCourseRegistration registration)
        {
            await _context.StudentCourseRegistrations.AddAsync(registration);
            await _context.SaveChangesAsync();
        }
        public async Task<List<StudentCourseRegistration>> GetByStudentAndSemesterAsync(int studentId, int semesterId)
        {
            return await _context.StudentCourseRegistrations
                .Include(r => r.CurriculumCourse)
                .Where(r => r.StudentBioId == studentId && r.SemesterId == semesterId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var registration = await _context.StudentCourseRegistrations.FindAsync(id);
            if (registration == null)
                return false;

            _context.StudentCourseRegistrations.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }

        //public async Task<PagedResult<StudentCourseRegistration>> GetPagedRegistrationsAsync(PagedResult pagedRequest)
        //{
        //    return await _context.StudentCourseRegistrations
        //        .Include(r => r.StudentBio)
        //        .Include(r => r.Semester)
        //        .Include(r => r.CurriculumCourse)
        //        .AsNoTracking()
        //        .ToPagedResultAsync(pagedRequest);
        //}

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

        public async Task<int> GetRegistrationCountAsync(int studentId, int semesterId)
        {
            return await _context.StudentCourseRegistrations
                .CountAsync(r => r.StudentBioId == studentId && r.SemesterId == semesterId);
        }
      
        public async Task<List<StudentCourseRegistration>> GetRegistrationsByStudentAsync(int studentId)
        {
            return await _context.StudentCourseRegistrations
                .Include(r => r.Semester)
                .Include(r => r.CurriculumCourse)
                .Where(r => r.StudentBioId == studentId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}