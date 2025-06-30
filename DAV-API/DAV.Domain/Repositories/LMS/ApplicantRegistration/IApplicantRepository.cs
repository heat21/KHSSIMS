using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.LMS.ApplicantRegistration
{
    public interface IApplicantRepository : IGenericRepository<Applicant>
    {
        object GetApplicantById(int applicantId);
        Task<bool> IsRegistrationNumberUniqueAsync(string firstName, string middleName, string lastName, string phoneNumber, int licenseTypeId);
        Task<bool> AnyAsync(Expression<Func<Applicant, bool>> predicate);
        Task<Page<Applicant>> GetPageable(Pageable pageable);
        Task<List<Applicant>> GetFilteredAsync(ApplicantSearchDto searchDto);
        Task<IReadOnlyList<Applicant>> GetMostRecent();
		Task<Applicant?> FindAsync(Expression<Func<Applicant, bool>> predicate);
        Task<Applicant?> FirstOrDefaultAsync(ISpecification<Applicant> spec);
        Task<Applicant> GetAsync(Expression<Func<Applicant, bool>> predicate);

    }
}
