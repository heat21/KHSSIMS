using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{   //
    public class ExamSettingRepository : GenericRepository<ExamSetting>, IExamSettingRepository
    {
        private readonly DaVDbContext _context;

        public ExamSettingRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ExamSetting>> GetPageable(Pageable pageable)
        {
            var list = new List<ExamSetting>();

            list = await _context.ExamSettings.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
