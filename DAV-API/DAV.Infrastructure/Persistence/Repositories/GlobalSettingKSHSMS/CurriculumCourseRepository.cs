// CurriculumCourseRepository.cs
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS
{
    public class CurriculumCourseRepository : ICurriculumCourseRepository
    {
        private readonly DaVDbContext _context;

        public CurriculumCourseRepository(DaVDbContext context)
        {
            _context = context;
        }

        public async Task<CurriculumCourse> AddAsync(CurriculumCourse course)
        {
            _context.CurriculumCourses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task AddRangeAsync(IEnumerable<CurriculumCourse> courses)
        {
            await _context.CurriculumCourses.AddRangeAsync(courses);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CurriculumCourse course)
        {
            _context.CurriculumCourses.Remove(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CurriculumCourse course)
        {
            _context.Entry(course).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CurriculumCourse>> GetAllAsync()
        {
            return await _context.CurriculumCourses.ToListAsync();
        }

        public async Task<CurriculumCourse> GetByIdAsync(int id)
        {
            return await _context.CurriculumCourses.FindAsync(id);
        }
        public async Task UpdateRangeAsync(IEnumerable<CurriculumCourse> courses)
        {
            foreach (var course in courses)
            {
                _context.Entry(course).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<CurriculumCourse>> GetByGradeLevelAsync(int gradeLevel)
        {
            return await _context.CurriculumCourses
                .Where(c => c.GradeLevel == gradeLevel)
                .ToListAsync();
        }
        public async Task<Page<CurriculumCourse>> GetPageable(Pageable pageable)
        {
            var list = await _context.CurriculumCourses.ToListAsync();
            return list.UsePageable(pageable);
        }
       
    }
}