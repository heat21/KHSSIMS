using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IKebeleRepository : IGenericRepository<Kebele>
    {
        Task<Page<Kebele>> GetPageable(Pageable pageable);
    }
}
