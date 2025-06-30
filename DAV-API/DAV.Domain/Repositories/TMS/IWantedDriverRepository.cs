using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.TMS;


namespace DAV.Domain.Repositories.TMS
{
    public interface IWantedDriverRepository : IGenericRepository<WantedDriver>
    {
        Task<Page<WantedDriver>> GetPageable(Pageable pageable);
    }
}

