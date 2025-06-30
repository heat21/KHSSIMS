using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
	public interface ILicenseRenewalRepository:IGenericRepository<LicenseRenewal>
	{
		Task<Page<LicenseRenewal>> GetPageable(Pageable pageable);
	}
}
