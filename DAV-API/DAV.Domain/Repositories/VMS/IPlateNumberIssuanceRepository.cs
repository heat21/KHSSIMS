using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IPlateNumberIssuanceRepository : IGenericRepository<PlateNumberIssuance>
    {
        Task<bool> AnyAsync(Expression<Func<PlateNumberIssuance, bool>> predicate);

        Task<bool> IsServiceNumberUniqueAsync(int vehicleRegistrationId);

        Task<Page<PlateNumberIssuance>> GetPageable(Pageable pageable);
        Task<List<PlateNumberIssuance>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<PlateNumberIssuance>> GetMostRecent();
        Task<PlateNumberIssuance?> FindAsync(Expression<Func<PlateNumberIssuance, bool>> predicate);
        Task<IEnumerable<PlateNumberIssuance>> GetPlateByIdAsync(int vehicleRegistrationId);
        Task<PlateNumberIssuance?> FirstOrDefaultAsync(ISpecification<PlateNumberIssuance> spec);
        Task<List<PlateNumberIssuance>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds);



    }
}
