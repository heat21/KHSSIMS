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
    // ClassRepository.cs
    public class ClassRepository : GenericRepository<Class>, IClassRepository
    {
        private readonly DaVDbContext _context;

        public ClassRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Class>> GetAllAsync()
        {
            try
            {
                return await _context.Classs
                    //.Include(r => r.GradeLevel) // REMOVE for now
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in GetAllAsync: " + ex.Message);
                throw;
            }
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var registration = await _context.Classs.FindAsync(id);
            if (registration == null)
                return false;

            _context.Classs.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task AddAsync(Class registration)
        {
            await _context.Classs.AddAsync(registration);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Class>> GetByGradeLevelAsync(GradeLevel gradeLevel)
            => await _context.Classs
                .Where(c => c.GradeLevel == gradeLevel)
                .ToListAsync();

        public async Task<bool> ExistsAsync(string name, GradeLevel gradeLevel)
            => await _context.Classs
                .AnyAsync(c => c.Name == name && c.GradeLevel == gradeLevel);
    }

}
