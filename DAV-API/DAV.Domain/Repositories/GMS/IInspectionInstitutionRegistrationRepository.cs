    using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GMS
{
    public interface IInspectionInstitutionRegistrationRepository : IGenericRepository<InspectionInstitutionRegistration>
    {
        Task<Page<InspectionInstitutionRegistration>> GetPageable(Pageable pageable);
        Task<Page<InspectionInstitutionRegistration>> GetPageable(Pageable pageable, string? garagetype, string? phonenumber, string? name);

    }
}
