using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IVehiclePriceEstimationRepository : IGenericRepository<VehiclePriceEstimation>
    {

        Task<Page<VehiclePriceEstimation>> GetPageable(Pageable pageable);
        Task<List<VehiclePriceEstimation>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehiclePriceEstimation>> GetMostRecent();

    }
}
