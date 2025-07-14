using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IStudentSectionRepository : IGenericRepository<StudentSection>
    {
        Task<List<StudentSection>> GetByStudentAsync(int studentBioId);
        Task<List<StudentSection>> GetBySectionAsync(int sectionId);
        Task<StudentSection> GetCurrentEnrollmentAsync(int studentBioId, int semesterId);
        Task<List<StudentSection>> GetAllAsync();
        Task AddAsync(StudentSection registration);
        Task<StudentSection> GetByIdAsync(int id);
        Task<bool> UpdateAsync(StudentSection entity);
    }
}
