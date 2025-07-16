using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{

    // StudentSectionRepository.cs
    public class StudentSectionRepository : GenericRepository<StudentSection>, IStudentSectionRepository
    {
        private readonly DaVDbContext _context;

        public StudentSectionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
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
        public async Task<List<StudentSection>> GetAllAsync()
        {
            return await _context.StudentSections
                .Include(r => r.Id)
                .Include(r => r.EnrollmentDate)
                .AsNoTracking()
                .ToListAsync();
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
                .Include(ss => ss.StudentBioId)
                .FirstOrDefaultAsync(ss => ss.Id == id);
        }

        public async Task<bool> UpdateAsync(StudentSection entity)
        {
            _context.StudentSections.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}