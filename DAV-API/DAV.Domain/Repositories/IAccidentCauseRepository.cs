using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;

namespace DAV.Domain.Repositories
{
    public interface IAccidentCauseRepository : IGenericRepository<AccidentCause>
    {
        Task<Page<AccidentCause>> GetPageable(Pageable pageable);
    }
}
