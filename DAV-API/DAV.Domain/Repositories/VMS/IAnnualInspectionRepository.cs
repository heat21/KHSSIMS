using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IAnnualInspectionRepository : IGenericRepository<AnnualInspection>
    {
        Task<Page<AnnualInspection>> GetPageable(Pageable pageable);
        Task<AnnualInspection?> FirstOrDefaultAsync(ISpecification<AnnualInspection> spec);
        Task<IEnumerable<AnnualInspection>> GetPlateByIdAsync(int vehicleRegistrationId);
        Task<List<AnnualInspection>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<AnnualInspection>> GetMostRecent();
        Task<List<AnnualInspection>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds);

    }
}