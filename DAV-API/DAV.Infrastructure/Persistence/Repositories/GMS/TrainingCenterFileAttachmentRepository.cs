using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.GMS
{
    public class TrainingCenterFileAttachmentRepository : GenericRepository<TrainingCenterFileAttachment>, ITrainingCenterFileAttachmentRepository
    {
        private readonly DaVDbContext _context;

        public TrainingCenterFileAttachmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<TrainingCenterFileAttachment>> GetPageable(Pageable pageable)
        {
            var list = new List<TrainingCenterFileAttachment>();

            list = await _context.TrainingCenterFileAttachment.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

