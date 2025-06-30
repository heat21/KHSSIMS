using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.GMS

{
    public class InspectionInstitutionRegistrationRepository : GenericRepository<InspectionInstitutionRegistration>, IInspectionInstitutionRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public InspectionInstitutionRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Page<InspectionInstitutionRegistration>> GetPageable(Pageable pageable, string? garagetype, string? phonenumber, string?name)
        {
            var list = _context
                 .InspectionInstitutionRegistration
                 .AsNoTracking()
                 .OrderByDescending(p => p.InspectionInstitutionRegistrationId)
                 .AsEnumerable();

            if (!string.IsNullOrEmpty(garagetype))
            {
                list = list
                    .Where(p => p.GarageType == garagetype);
            }
            if (!string.IsNullOrEmpty(phonenumber))
            {
                list = list
                    .Where(p => p.PhoneNumber1.Contains(phonenumber));
            }
            if (!string.IsNullOrEmpty(name))
            {
                list = list
                    .Where(p => p.InspectionInstitutionName == name);
            }
            return list.UsePageable(pageable);
        }

        public async Task<Page<InspectionInstitutionRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectionInstitutionRegistration>();

            list = await _context.InspectionInstitutionRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
