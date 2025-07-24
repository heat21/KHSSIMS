using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Reflection;
using System;
using System.Collections.Generic;

namespace DAV.Domain.Repositories
{
    public class StudentSectionRepository : GenericRepository<StudentSection>, IStudentSectionRepository
    {
        private readonly DaVDbContext _context;

        public StudentSectionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<StudentSection>> GetExistingAssignmentsAsync(List<int> studentBioIds, List<int> sectionIds)
        {
            return await _context.StudentSections
                .Where(ss => studentBioIds.Contains(ss.StudentBioId) &&
                             sectionIds.Contains(ss.SectionId))
                .ToListAsync();
        }
        public async Task<int> GetStudentCountForSectionAsync(int sectionId)
        {
            return await _context.StudentSections
                .CountAsync(ss => ss.SectionId == sectionId);
        }
        public async Task<bool> IsStudentEnrolledAsync(int studentBioId, int sectionId)
           => await _context.StudentSections
               .AnyAsync(ss => ss.StudentBioId == studentBioId && ss.SectionId == sectionId);
        // In your repository implementation
        public async Task<List<StudentSection>> GetAllForExportAsync()
        {
            return await _context.StudentSections
                .Include(ss => ss.StudentBio)
                .Include(ss => ss.Section)
                .ToListAsync();
        }
        public async Task AddRangeAsync(IEnumerable<StudentSection> studentSections)
        {
            await _context.StudentSections.AddRangeAsync(studentSections);
            await _context.SaveChangesAsync();
        }
        public async Task<List<StudentSection>> GetByStudentAsync(int studentBioId)
            => await _context.StudentSections
                .Where(ss => ss.StudentBioId == studentBioId)
                .Include(ss => ss.Section)
                .ThenInclude(s => s.Class)
                .ToListAsync();

        public async Task AddAsync(StudentSection registration)
        {
            await _context.StudentSections.AddAsync(registration);
            await _context.SaveChangesAsync();
        }
        public async Task<List<StudentSection>> GetByIdsAsync(List<int> ids)
        {
            return await _context.StudentSections
                .Where(ss => ids.Contains(ss.Id))
                .ToListAsync();
        }
        public async Task<List<StudentSection>> GetAllAsync()
        {
            return await _context.StudentSections
                .Include(r => r.Section)
                .Include(r => r.StudentBio)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> GetFilteredCountAsync(
            string status = null,
            int? studentBioId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            var query = _context.StudentSections.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(ss => ss.Status == status);

            if (studentBioId.HasValue)
                query = query.Where(ss => ss.StudentBioId == studentBioId.Value);

            if (dateFrom.HasValue)
                query = query.Where(ss => ss.EnrollmentDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(ss => ss.EnrollmentDate <= dateTo.Value);

            return await query.CountAsync();
        }
        public async Task BulkAddAsync(List<StudentSection> entities)
        {
            if (entities == null || !entities.Any())
                return;

            await _context.StudentSections.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
        public async Task<List<StudentSection>> GetBySectionAsync(int sectionId)
            => await _context.StudentSections
                .Where(ss => ss.SectionId == sectionId)
                .Include(ss => ss.StudentBio)
                .ToListAsync();

        public async Task<StudentSection> GetCurrentEnrollmentAsync(int studentBioId, int semesterId)
            => await _context.StudentSections
                .Include(ss => ss.Section)
                .Where(ss => ss.StudentBioId == studentBioId &&
                             ss.Section.SemesterId == semesterId &&
                             ss.Status == "Active")
                .FirstOrDefaultAsync();

        public async Task<StudentSection> GetByIdAsync(int id)
        {
            return await _context.StudentSections
                .Include(ss => ss.Section)
                .ThenInclude(s => s.Class)
                .Include(ss => ss.StudentBio)
                .FirstOrDefaultAsync(ss => ss.Id == id);
        }
        public async Task UpdateRangeAsync(List<StudentSection> entities)
        {
            _context.StudentSections.UpdateRange(entities);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.StudentSections.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> UpdateAsync(StudentSection entity)
        {
            _context.StudentSections.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        // ✅ NEW: GetFilteredAsync with filtering, sorting, and pagination
        // In StudentSectionRepository.cs
        public async Task<List<StudentSection>> GetFilteredAsync(
            string status = null,
            int? studentBioId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string sortColumn = "Id",
            string sortDirection = "asc",
            int page = 1,
            int pageSize = 10)
        {
            var query = _context.StudentSections
                .Include(ss => ss.StudentBio)  // Include student
                .Include(ss => ss.Section)     // Include section
                    .ThenInclude(s => s.Class)  // Include class for grade level
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
                query = query.Where(ss => ss.Status == status);

            if (studentBioId.HasValue)
                query = query.Where(ss => ss.StudentBioId == studentBioId.Value);

            if (dateFrom.HasValue)
                query = query.Where(ss => ss.EnrollmentDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(ss => ss.EnrollmentDate <= dateTo.Value);

            // Apply sorting
            if (!string.IsNullOrEmpty(sortColumn))
            {
                query = sortDirection == "asc"
                    ? query.OrderByProperty(sortColumn)
                    : query.OrderByPropertyDescending(sortColumn);
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ Move this OUTSIDE of the repository class!
    }
}
// Put this in a new file or at the namespace level (not nested)
public static class IQueryableExtensions
{
    public static IQueryable<T> OrderByProperty<T>(this IQueryable<T> source, string propertyName)
    {
        return ApplyOrder(source, propertyName, "OrderBy");
    }

    public static IQueryable<T> OrderByPropertyDescending<T>(this IQueryable<T> source, string propertyName)
    {
        return ApplyOrder(source, propertyName, "OrderByDescending");
    }

    private static IQueryable<T> ApplyOrder<T>(IQueryable<T> source, string propertyName, string methodName)
    {
        var entityType = typeof(T);
        var property = entityType.GetProperty(propertyName,
            BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        if (property == null)
            throw new ArgumentException($"Property '{propertyName}' does not exist on type '{entityType.Name}'");

        var parameter = Expression.Parameter(entityType, "x");
        var selector = Expression.Property(parameter, property);
        var lambda = Expression.Lambda(selector, parameter);

        var result = typeof(Queryable).GetMethods()
            .First(method => method.Name == methodName
                             && method.IsGenericMethodDefinition
                             && method.GetParameters().Length == 2)
            .MakeGenericMethod(entityType, property.PropertyType)
            .Invoke(null, new object[] { source, lambda });

        return (IQueryable<T>)result!;
    }
}
