using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{
    public class ExamDetailRepository : GenericRepository<ExamDetail>, IExamDetailRepository
    {
        private readonly DaVDbContext _context;

        public ExamDetailRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public Task GetExamDetailsByExamIdAsync(object id)
        {
            throw new NotImplementedException();
        }

        public async Task<Page<ExamDetail>> GetPageable(Pageable pageable)
        {
            var list = new List<ExamDetail>();

            list = await _context.ExamDetails.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
