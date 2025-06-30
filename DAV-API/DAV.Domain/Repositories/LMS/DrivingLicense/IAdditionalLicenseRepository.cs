using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface IAdditionalLicenseRepository: IGenericRepository<AdditionalLicense>
    {
        Task<Page<AdditionalLicense>> GetPageable(Pageable pageable);
        Task<IReadOnlyList<AdditionalLicense>> GetAllByLicenseId(int licenseId);
        Task<bool> IsRegistrationNumberUniqueAsync(int licenseId, int licenseTypeId);
        Task<bool> AnyAsync(Expression<Func<AdditionalLicense, bool>> predicate);
    }
}
