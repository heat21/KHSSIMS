using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.TMS;


namespace DAV.Domain.Repositories.TMS
{
    public interface IPenaltyRepository : IGenericRepository<Penalty>
    {
        Task<Page<Penalty>> GetPageable(Pageable pageable);
    }
}

