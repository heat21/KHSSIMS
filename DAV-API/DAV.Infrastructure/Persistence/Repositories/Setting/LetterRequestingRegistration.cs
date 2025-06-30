using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;

namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class LetterRequestingRegistrationRepository : GenericRepository<LetterRequestingRegistration>, ILetterRequestingRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public LetterRequestingRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<LetterRequestingRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<LetterRequestingRegistration>();

            list = await _context.LetterRequestingRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
