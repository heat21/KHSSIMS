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
    // SectionRepository.cs
    public class SectionRepository : GenericRepository<Section>, ISectionRepository
    {
        private readonly DaVDbContext _context;

        public SectionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Section>> GetAllAsync()
        {
            return await _context.Sections
                .Include(r => r.Id)
                .Include(r => r.Code)
                .Include(r => r.Class)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var registration = await _context.Sections.FindAsync(id);
            if (registration == null)
                return false;

            _context.Sections.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task AddAsync(Section registration)
        {
            await _context.Sections.AddAsync(registration);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Section>> GetByClassIdAsync(int classId)
            => await _context.Sections
                .Where(s => s.ClassId == classId)
                .Include(s => s.Class)
                .ToListAsync();

        public async Task<List<Section>> GetBySemesterAsync(int semesterId)
            => await _context.Sections
                .Where(s => s.SemesterId == semesterId)
                .Include(s => s.Class)
        .ToListAsync();

        public async Task<bool> IsStudentEnrolledAsync(int studentBioId, int sectionId)
            => await _context.StudentSections
                .AnyAsync(ss => ss.StudentBioId == studentBioId && ss.SectionId == sectionId);

        public async Task<int> GetStudentCountAsync(int sectionId)
            => await _context.StudentSections
                .CountAsync(ss => ss.SectionId == sectionId);
    }

}
