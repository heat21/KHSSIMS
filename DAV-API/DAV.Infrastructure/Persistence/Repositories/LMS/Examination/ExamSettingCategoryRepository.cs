using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{
    //ExamSettingCategoryRepository
    public class ExamSettingCategoryRepository : GenericRepository<ExamSettingCategory>, IExamSettingCategoryRepository
    {
        private readonly DaVDbContext _context;

        public ExamSettingCategoryRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ExamSettingCategory>> GetPageable(Pageable pageable)
        {
            var list = new List<ExamSettingCategory>();

            list = await _context.ExamSettingCategories.ToListAsync();

            return list.UsePageable(pageable);
        }

    }
}
