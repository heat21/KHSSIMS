using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IRegionRepository : IGenericRepository<Region>
    {
        Task<Page<Region>> GetPageable(Pageable pageable);
    }
}
