using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense
{
    public class LicenseInjunctionRepository : GenericRepository<LicenseInjunction>, ILicenseInjunctionRepository
	{
        private readonly DaVDbContext _context;

        public LicenseInjunctionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        //public async Task<IReadOnlyList<LicenseInjunction>> GetMostRecent()
        //{
        //    return await _context.licenses
        //        .OrderByDescending(v => v.CreatedDate)
        //        .Take(15) // Adjust this if you need more than one recent record
        //        .ToListAsync();
        //}
        public async Task<Page<LicenseInjunction>> GetPageable(Pageable pageable)
        {
            var list = new List<LicenseInjunction>();

            list = await _context.licenseInjunctions.ToListAsync();

            return list.UsePageable(pageable);
        }
        //public async Task<LicenseInjunction?> GetByLicenseIdAsync(int licenseId)
        //{
        //    return await _context.licenseInjunctions.FirstOrDefaultAsync(li => li.LicenseId == licenseId);
        //}
        public async Task<IEnumerable<LicenseInjunction>> GetByLicenseIdAsync(int licenseId)
        {
            return await _context.licenseInjunctions
                .Where(i => i.LicenseId == licenseId)
                .ToListAsync();
        }
        public async Task<List<LicenseInjunction>> GetByLicenseId(int licenseId)
        {
            return await _context.licenseInjunctions
                .Where(x => x.LicenseId == licenseId)
                .ToListAsync();
        }
    }
}