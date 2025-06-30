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
    public interface IVehicleInjunctionReasonRepository : IGenericRepository<VehicleInjunctionReason>
    {

        Task<Page<VehicleInjunctionReason>> GetPageable(Pageable pageable);

    }
}
