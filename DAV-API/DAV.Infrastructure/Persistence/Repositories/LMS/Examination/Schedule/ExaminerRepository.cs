using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination.Schedule
{


    public class ExaminerRepository : GenericRepository<Examiner>, IExaminerRepository
    {
        private readonly DaVDbContext _context;

        public ExaminerRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Examiner>> GetPageable(Pageable pageable)
        {
            var list = new List<Examiner>();

            list = await _context.Examiners.ToListAsync();


            return list.UsePageable(pageable);
        }


    }
}


