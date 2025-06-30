using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;

namespace DAV.Domain.Repositories.LMS.ApplicantRegistration
{
    public interface IApplicantDocumentRepository : IGenericRepository<ApplicantDocument>
    {

        Task<Page<ApplicantDocument>> GetPageable(Pageable pageable);
    }
}
