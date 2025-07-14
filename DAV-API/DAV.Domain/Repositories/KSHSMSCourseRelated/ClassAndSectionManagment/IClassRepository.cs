using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IClassRepository : IGenericRepository<Class>
    {
        Task<List<Class>> GetAllAsync();
        Task AddAsync(Class registration);
        Task<bool> DeleteAsync(int id);
        Task<List<Class>> GetByGradeLevelAsync(GradeLevel gradeLevel);
        Task<bool> ExistsAsync(string name, GradeLevel gradeLevel);
    }
}
