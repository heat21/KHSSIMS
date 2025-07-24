using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IStudentSectionRepository : IGenericRepository<StudentSection>
    {
        Task<bool> IsStudentEnrolledAsync(int studentBioId, int sectionId);

        Task<List<StudentSection>> GetAllForExportAsync();
        Task<int> GetStudentCountForSectionAsync(int sectionId);
        Task AddRangeAsync(IEnumerable<StudentSection> studentSections);
        Task<List<StudentSection>> GetExistingAssignmentsAsync(List<int> studentBioIds, List<int> sectionIds);
        Task BulkAddAsync(List<StudentSection> entities);
        Task<List<StudentSection>> GetByStudentAsync(int studentBioId);
        Task<List<StudentSection>> GetBySectionAsync(int sectionId);
        Task<StudentSection> GetCurrentEnrollmentAsync(int studentBioId, int semesterId);
        Task<List<StudentSection>> GetAllAsync();
        Task AddAsync(StudentSection registration);
        Task<StudentSection> GetByIdAsync(int id);
        Task<bool> UpdateAsync(StudentSection entity);
        Task<List<StudentSection>> GetFilteredAsync(
     string status = null,
     int? studentBioId = null,
     DateTime? dateFrom = null,
     DateTime? dateTo = null,
     string sortColumn = "Id",
     string sortDirection = "asc",
     int page = 1,
     int pageSize = 10);

        Task<int> GetFilteredCountAsync(
            string status = null,
            int? studentBioId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null);
        Task<List<StudentSection>> GetByIdsAsync(List<int> ids);
        Task UpdateRangeAsync(List<StudentSection> entities);
        //Task<StudentSection> GetByIdAsync(int id);
       // Task UpdateAsync(StudentSection entity);
        Task DeleteAsync(int id);
    }
}
