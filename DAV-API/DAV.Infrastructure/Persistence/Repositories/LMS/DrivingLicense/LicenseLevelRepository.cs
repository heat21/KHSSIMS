using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense
{
    public class LicenseLevelRepository : GenericRepository<LicenseLevel>, ILicenseLevelRepository
    {
        private readonly DaVDbContext _context;

        public LicenseLevelRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LicenseLevel>> GetPageable(Pageable pageable)
        {
            var list = new List<LicenseLevel>();

            list = await _context.LicenseLevels.ToListAsync();

            return list.UsePageable(pageable);
        }
    }
}