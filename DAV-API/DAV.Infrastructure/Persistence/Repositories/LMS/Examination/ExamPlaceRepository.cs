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
    public class ExamPlaceRepository : GenericRepository<ExamPlace>, IExamPlaceRepository
    {
        private readonly DaVDbContext _context;

        public ExamPlaceRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ExamPlace>> GetPageable(Pageable pageable)
        {
            var list = new List<ExamPlace>();

            list = await _context.ExamPlaces.ToListAsync();

            return list.UsePageable(pageable);
        }

    }
}
