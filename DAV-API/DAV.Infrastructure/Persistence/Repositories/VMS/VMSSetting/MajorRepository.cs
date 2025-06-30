using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class MajorRepository : GenericRepository<Major>, IMajorRepository
    {
        private readonly DaVDbContext _context;

        public MajorRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<int?> GetMajorIdByCodeAsync(string majorCode)
        {
            if (string.IsNullOrEmpty(majorCode))
            {
                return null; // Return null if MajorCode is not provided
            }

            var major = await _context.Major
                .FirstOrDefaultAsync(m => m.MajorCode == majorCode);

            return major?.MajorId; // Return MajorId if found, otherwise null
        }
        public async Task<Page<Major>> GetPageable(Pageable pageable)
        {
            var list = new List<Major>();

            list = await _context.Major.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
