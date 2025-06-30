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
    public class GarageFileAttachmentRepository : GenericRepository<GarageFileAttachment>, IGarageFileAttachmentRepository
    {
        private readonly DaVDbContext _context;

        public GarageFileAttachmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<GarageFileAttachment>> GetPageable(Pageable pageable)
        {
            var list = new List<GarageFileAttachment>();

            list = await _context.GarageFileAttachments.ToListAsync();

            return list.UsePageable(pageable);

        }


    }
}

