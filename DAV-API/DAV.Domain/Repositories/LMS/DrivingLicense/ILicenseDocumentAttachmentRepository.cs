using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;

namespace DAV.Domain.Repositories.LMS.ApplicantRegistration
{
    public interface ILicenseDocumentAttachmentRepository : IGenericRepository<LicenseDocumentAttachment>
    {

        Task<Page<LicenseDocumentAttachment>> GetPageable(Pageable pageable);
    }
}
