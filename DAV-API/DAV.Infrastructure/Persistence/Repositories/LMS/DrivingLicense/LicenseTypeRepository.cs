using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense
{
    public class LicensePrintLogRepository : GenericRepository<LicensePrintLog>, ILicensePrintLogRepository
    {
        private readonly DaVDbContext _context;

        public LicensePrintLogRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LicensePrintLog>> GetPageable(Pageable pageable)
        {
            var list = new List<LicensePrintLog>();

            list = await _context.LicensePrintLog.ToListAsync();

            return list.UsePageable(pageable);
        }
    }
}
