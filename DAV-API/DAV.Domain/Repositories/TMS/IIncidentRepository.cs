using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.TMS;


namespace DAV.Domain.Repositories.TMS;

public interface IIncidentRepository : IGenericRepository<Incident>
{
    Task<Page<Incident>> GetPageable(Pageable pageable);
}
