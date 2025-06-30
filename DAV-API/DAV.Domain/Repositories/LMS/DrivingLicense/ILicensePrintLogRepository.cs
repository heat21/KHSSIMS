using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface ILicensePrintLogRepository : IGenericRepository<LicensePrintLog>
    {
		Task<Page<LicensePrintLog>> GetPageable(Pageable pageable);
	}
}

