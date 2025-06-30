using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;

namespace DAV.Domain.Repositories.VMS
{
    public interface IVehicleInspectionRepository : IGenericRepository<VehicleInspection>
    {
        Task<bool> AnyAsync(Expression<Func<VehicleInspection, bool>> predicate);
        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);
        Task<Page<VehicleInspection>> GetPageable(Pageable pageable);
        //Task CreateAsync(VehicleInspection entity);
        Task<VehicleInspection> GetByIdAsync(int id);
        Task<VehicleInspection> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId);


		Task<IEnumerable<VehicleInspection>> GetInspectionByIdAsync(int vehicleRegistrationId);
        Task<List<VehicleInspection>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleInspection>> GetMostRecent();
        Task<VehicleInspection?> FirstOrDefaultAsync(ISpecification<VehicleInspection> spec);
        Task<List<VehicleInspection>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds);



    }
}
