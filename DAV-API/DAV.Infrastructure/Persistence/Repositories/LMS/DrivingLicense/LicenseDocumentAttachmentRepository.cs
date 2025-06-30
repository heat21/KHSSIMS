using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class LicenseDocumentAttachmentRepository : GenericRepository<LicenseDocumentAttachment>, ILicenseDocumentAttachmentRepository
{
    private readonly DaVDbContext _context;

    public LicenseDocumentAttachmentRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<LicenseDocumentAttachment>> GetPageable(Pageable pageable)
    {
        var list = new List<LicenseDocumentAttachment>();

        list = await _context.LicenseDocumentAttachments.ToListAsync();

        return list.UsePageable(pageable);
    }


}
