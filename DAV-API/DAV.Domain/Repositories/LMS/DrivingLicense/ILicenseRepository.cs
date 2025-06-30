using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface ILicenseRepository : IGenericRepository<License>
    {
        //Task<bool> AnyAsync(Func<object, bool> value);
        Task<License?> GetByIdAsync(int licenseId);
        Task UpdateAsync(License license);
        Task<Page<License>> GetPageable(Pageable pageable);

        Task<bool> AnyAsync(Expression<Func<License, bool>> predicate);
        /*    Task<Applicant?> GetByIdAsync(int? applicantId)*/
        Task<List<License>> GetFilteredAsync(LicenseSearchDto searchDto);
        Task<IReadOnlyList<License>> GetMostRecent();
		Task<License?> GetByPhoneNumberandOldLicenceandLicenaetypeAsync(string PhoneNumber, string OldLicense, int licencType);

		Task<License> FirstOrDefaultAsync(Expression<Func<License, bool>> predicate);
  //      Task<IEnumerable<License>> ListAsync(
  //    BaseSpecification<License> spec,
  //    int skip = 0,
  //    int take = 0
  //);
        Task<IEnumerable<License>> ListAsync(BaseSpecification<License> spec);
        IQueryable<License> GetQueryable(BaseSpecification<License> spec);

    }
}

