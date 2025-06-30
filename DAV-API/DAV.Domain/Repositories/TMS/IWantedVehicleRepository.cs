using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.TMS;

namespace DAV.Domain.Repositories.TMS
{
    public interface IWantedVehicleRepository : IGenericRepository<WantedVehicle>
    {
        Task<Page<WantedVehicle>> GetPageable(Pageable pageable);
    }
}