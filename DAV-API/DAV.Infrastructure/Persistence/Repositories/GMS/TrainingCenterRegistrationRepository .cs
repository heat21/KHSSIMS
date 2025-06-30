using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Models.GMS;

namespace DAV.Infrastructure.Persistence.Repositories.GMS

{
    public class TrainingCenterRegistrationRepository : GenericRepository<TrainingCenterRegistration>, ITrainingCenterRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public TrainingCenterRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Page<TrainingCenterRegistration>> GetPageable(Pageable pageable, string? Licence, string? phonenumber, string? name)
        {
            var list = _context
                 .TrainingCenterRegistration
                 .AsNoTracking()
                 .OrderByDescending(p => p.TrainingCenterRegistrationId)
                 .AsEnumerable();

            if (!string.IsNullOrEmpty(Licence))
            {
                list = list
                    .Where(p => p.AllowedLicenseType == Licence);
            }
            if (!string.IsNullOrEmpty(phonenumber))
            {
                list = list
                    .Where(p => p.PhoneNumber1.Contains(phonenumber));
            }
            if (!string.IsNullOrEmpty(name))
            {
                list = list
                    .Where(p => p.TrainingCenterName == name);
            }
            return list.UsePageable(pageable);
        }

        public async Task<Page<TrainingCenterRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<TrainingCenterRegistration>();

            list = await _context.TrainingCenterRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
