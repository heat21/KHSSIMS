using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.TMS;

namespace DAV.Domain.Repositories.TMS
{
    public interface IIncidentDocumentRepository : IGenericRepository<IncidentDocument>
    {
        Task<Page<IncidentDocument>> GetPageable(Pageable pageable);
    }
}