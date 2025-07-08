using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IAssessmentTypeRepository : IGenericRepository<AssessmentType>
    {
        Task<Page<AssessmentType>> GetPageable(Pageable pageable);
    }
}
