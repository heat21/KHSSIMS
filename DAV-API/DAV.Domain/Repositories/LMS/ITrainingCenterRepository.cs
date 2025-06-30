using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS;

namespace DAV.Domain.Repositories.LMS
{
    public interface ITrainingCenterRepository : IGenericRepository<TrainingCenter>
    {
        Task<Page<TrainingCenter>> GetPageable(Pageable pageable);
    }
}
