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
    
    
        public class ExamShiftRepository : GenericRepository<ExamShift>, IExamShiftRepository
        {
            private readonly DaVDbContext _context;

            public ExamShiftRepository(DaVDbContext context) : base(context)
            {
                _context = context;
            }

            public async Task<Page<ExamShift>> GetPageable(Pageable pageable)
            {
                var list = new List<ExamShift>();

			list = await _context.ExamShifts.ToListAsync();


			return list.UsePageable(pageable);
            }


        }
    }


