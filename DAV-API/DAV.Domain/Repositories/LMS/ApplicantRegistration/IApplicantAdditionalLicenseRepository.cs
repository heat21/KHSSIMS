using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.ApplicantRegistration
{
    public interface IApplicantAdditionalLicenseRepository:IGenericRepository<ApplicantAdditionalLicense>
   
    {
        Task<Page<ApplicantAdditionalLicense>> GetPageable(Pageable pageable);
        Task<bool> IsRegistrationNumberUniqueAsync(int applicantId, int licenseTypeId);
        Task<List<ApplicantAdditionalLicense>> GetFilteredAsync(ApplicantAddLicenseSearchDto searchDto);
        Task<IReadOnlyList<ApplicantAdditionalLicense>> GetMostRecent();
		Task<IReadOnlyList<ApplicantAdditionalLicense>> GetAllByLicenseTypeId(int ApplicantId);
		Task<ApplicantAdditionalLicense?> FindAsync(Expression<Func<ApplicantAdditionalLicense, bool>> predicate);
		Task<bool> AnyAsync(Expression<Func<ApplicantAdditionalLicense, bool>> predicate);
	}
}
