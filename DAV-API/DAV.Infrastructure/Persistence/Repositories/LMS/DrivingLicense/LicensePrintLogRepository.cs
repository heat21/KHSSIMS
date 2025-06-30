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
    public class LicenseTypeRepository : GenericRepository<LicenseType>, ILicenseTypeRepository
    {
        private readonly DaVDbContext _context;

        public LicenseTypeRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LicenseType>> GetPageable(Pageable pageable)
        {
            var list = new List<LicenseType>();

            list = await _context.LicenseTypes.ToListAsync();

            return list.UsePageable(pageable);
        }

        public Task UpdateAsync(License ac)
        {
            throw new NotImplementedException();
        }
    }

}
