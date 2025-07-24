using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface ISectionRepository : IGenericRepository<Section>
    {
        Task<List<Section>> GetByClassIdAsync(int classId);
        Task<List<Section>> GetBySemesterAsync(int semesterId);
        Task<bool> IsStudentEnrolledAsync(int studentBioId, int sectionId);
        Task<int> GetStudentCountAsync(int sectionId);
        Task<List<Section>> GetAllAsync();
        Task AddAsync(Section registration);
        Task<bool> DeleteAsync(int id);
        Task<List<Section>> GetAllMinimalAsync();
        Task<List<Section>> GetAvailableByGradeLevelAsync(int gradeLevel);
        Task<List<Section>> GetSectionsByIds(List<int> sectionIds);



    }

}
