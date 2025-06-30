using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS;
using DAV.Domain.Repositories.LMS;

namespace DAV.Infrastructure.Persistence.Repositories.LMS
{
    public class TrainingCenterRepository : GenericRepository<TrainingCenter>, ITrainingCenterRepository
    {
        private readonly DaVDbContext _context;

        public TrainingCenterRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<TrainingCenter>> GetPageable(Pageable pageable)
        {
            var list = new List<TrainingCenter>();

            list = await _context.TrainingCenters.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}