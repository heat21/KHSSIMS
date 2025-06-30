using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface ILicenseLevelRepository : IGenericRepository<LicenseLevel>
    {
        Task<Page<LicenseLevel>> GetPageable(Pageable pageable);
    }


}


