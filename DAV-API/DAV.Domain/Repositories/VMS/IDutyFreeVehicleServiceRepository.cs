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
    public interface IDutyFreeVehicleServiceRepository : IGenericRepository<DutyFreeVehicleService>
    {

        Task<Page<DutyFreeVehicleService>> GetPageable(Pageable pageable);

    }
}
