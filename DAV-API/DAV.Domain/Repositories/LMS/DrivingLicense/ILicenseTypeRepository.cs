using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using System.ComponentModel;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface ILicenseTypeRepository : IGenericRepository<LicenseType>
    {
        Task<Page<LicenseType>> GetPageable(Pageable pageable);
    }
}

