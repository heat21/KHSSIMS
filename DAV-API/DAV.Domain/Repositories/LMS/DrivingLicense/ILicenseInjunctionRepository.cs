using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
public interface ILicenseInjunctionRepository: IGenericRepository<LicenseInjunction>
	{
		Task<Page<LicenseInjunction>> GetPageable(Pageable pageable);
        //Task<LicenseInjunction?> GetByLicenseIdAsync(int licenseId);
        Task<List<LicenseInjunction>> GetByLicenseId(int licenseId);
        Task<IEnumerable<LicenseInjunction>> GetByLicenseIdAsync(int licenseId);
     //   Task<IReadOnlyList<LicenseInjunction>> GetMostRecent();
    }
}
