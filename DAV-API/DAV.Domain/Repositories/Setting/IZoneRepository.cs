using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IZoneRepository : IGenericRepository<Zone>
    {
        Task<Page<Zone>> GetPageable(Pageable pageable);
    }
}
