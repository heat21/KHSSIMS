using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.Settings
{
    public interface IOwnerRepository : IGenericRepository<Owner>
    {
        Task<bool> IsServiceNumberUniqueAsync(int vehicleRegistrationId);
        Task<bool> AnyAsync(Expression<Func<Owner, bool>> predicate);
        Task<List<Owner>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);

        Task<Page<Owner>> GetPageable(Pageable pageable);

		Task<IReadOnlyList<Owner>> GetMostRecent();
		Task<IEnumerable<Owner>> GetOwnersByVehicleRegistrationIdAsync(int vehicleRegistrationId);
        Task<Owner?> FirstOrDefaultAsync(ISpecification<Owner> spec);
        Task<List<Owner>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds);

    }
}
