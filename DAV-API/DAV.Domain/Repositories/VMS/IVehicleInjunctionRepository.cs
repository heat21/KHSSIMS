using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IVehicleInjunctionRepository : IGenericRepository<VehicleInjunction>
    {
        Task<Page<VehicleInjunction>> GetPageable(Pageable pageable);

        IQueryable<VehicleInjunction> FindByCondition(Expression<Func<VehicleInjunction, bool>> expression);

       
            // Other existing methods

            Task<VehicleInjunction?> GetPreviousInjunctionByVehicleRegistrationIdAsync(int vehicleRegistrationId);
        Task<IReadOnlyList<VehicleInjunction>> GetMostRecent();
        Task<List<VehicleInjunction>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);


    }
}