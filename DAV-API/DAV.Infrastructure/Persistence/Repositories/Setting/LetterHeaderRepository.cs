using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories.Setting;
using DAV.Domain.Models.Settings;


namespace DAV.Infrastructure.Persistence.Repositories.Settings
{
    public class LetterHeaderRepository : GenericRepository<LetterHeader>, ILetterHeaderRepository
    {
            private readonly DaVDbContext _context;

            public LetterHeaderRepository(DaVDbContext context) : base(context)
            {
                _context = context;
            }

            public async Task<Page<LetterHeader>> GetPageable(Pageable pageable)
            {
                var list = new List<LetterHeader>();

                list = await _context.LetterHeader.ToListAsync();

                return list.UsePageable(pageable);
            }


        }
    }



