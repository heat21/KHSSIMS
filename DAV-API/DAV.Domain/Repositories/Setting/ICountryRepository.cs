using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface ICountryRepository : IGenericRepository<Country>
    {
        Task<Page<Country>> GetPageable(Pageable pageable);
    }
}
