using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class LicenseRenewalRepository : GenericRepository<LicenseRenewal>, ILicenseRenewalRepository
{
	private readonly DaVDbContext _context;

	public LicenseRenewalRepository(DaVDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<Page<LicenseRenewal>> GetPageable(Pageable pageable)
	{
		var list = new List<LicenseRenewal>();

		list = await _context.LicenseRenewals.ToListAsync();

		return list.UsePageable(pageable);
	}


}
