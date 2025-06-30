using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IVehicleOwnershipTransferRepository : IGenericRepository<VehicleOwnershipTransfer>
    {

        Task<Page<VehicleOwnershipTransfer>> GetPageable(Pageable pageable);
        Task<List<VehicleOwnershipTransfer>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleOwnershipTransfer>> GetMostRecent();
       // Task<bool> IsServiceNumberUniqueAsync(int vehicleRegistrationId, int );
      //  Task<bool> AnyAsync(Expression<Func<VehicleOwnershipTransfer, bool>> predicate);
        Task<VehicleOwnershipTransfer?> CheckUniqness(int vehcileid, int estimationid);


    }
}
