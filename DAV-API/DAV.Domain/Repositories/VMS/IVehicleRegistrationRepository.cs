using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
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
    public interface IVehicleRegistrationRepository : IGenericRepository<VehicleRegistration>
    {

        Task<Page<VehicleRegistration>> GetPageable(Pageable pageable);
        Task<VehicleRegistration> FirstOrDefaultAsync(Expression<Func<VehicleRegistration, bool>> predicate);
		Task<List<VehicleRegistration>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
		// Existing methods
		Task<VehicleRegistration?> GetByEngineNumberOrChassisNumberAsync(string engineNumber, string chassisNumber);
		//Task<VehicleRegistration?> GetVehicleInformationAsync(VehicleInformationDto searchingDto);
        Task<IReadOnlyList<VehicleRegistration>> GetMostRecent();
        Task<VehicleRegistration?> FirstOrDefaultAsync(ISpecification<VehicleRegistration> spec);
       
            // Existing methods...

            Task<List<VehicleRegistration>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds);
            Task<List<VehicleRegistration>> GetByVehicleRegistrationIdAsync(int registraionid);
        

        Task<List<VehicleRegistration>> GetVehiclesFilteredAsync(DateTime fromDate, DateTime upDate, string? createdBy);
	}
}
