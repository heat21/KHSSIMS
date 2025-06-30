using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class ApplicantDocumentRepository : GenericRepository<ApplicantDocument>, IApplicantDocumentRepository
{
    private readonly DaVDbContext _context;

    public ApplicantDocumentRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<ApplicantDocument>> GetPageable(Pageable pageable)
    {
        var list = new List<ApplicantDocument>();

        list = await _context.ApplicantDocuments.ToListAsync();

        return list.UsePageable(pageable);
    }


}
