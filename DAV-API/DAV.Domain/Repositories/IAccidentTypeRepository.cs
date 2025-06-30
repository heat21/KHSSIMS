using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;

namespace DAV.Domain.Repositories
{
    public interface IAccidentTypeRepository : IGenericRepository<AccidentType>
    {
        Task<Page<AccidentType>> GetPageable(Pageable pageable);
    }
}
