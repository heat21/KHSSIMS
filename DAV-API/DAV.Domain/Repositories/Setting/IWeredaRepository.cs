using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface IWeredaRepository : IGenericRepository<Wereda>
    {
        Task<Page<Wereda>> GetPageable(Pageable pageable);
    }
}
