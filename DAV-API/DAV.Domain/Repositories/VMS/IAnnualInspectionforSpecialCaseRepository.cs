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
    public interface IAnnualInspectionforSpecialCaseRepository : IGenericRepository<AnnualInspectionforSpecialCase>
    {
        Task<Page<AnnualInspectionforSpecialCase>> GetPageable(Pageable pageable);
        Task<AnnualInspectionforSpecialCase?> FirstOrDefaultAsync(ISpecification<AnnualInspectionforSpecialCase> spec);
        Task<IEnumerable<AnnualInspectionforSpecialCase>> GetPlateByIdAsync(int vehicleRegistrationId);
        Task<List<AnnualInspectionforSpecialCase>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<AnnualInspectionforSpecialCase>> GetMostRecent();
    }
}