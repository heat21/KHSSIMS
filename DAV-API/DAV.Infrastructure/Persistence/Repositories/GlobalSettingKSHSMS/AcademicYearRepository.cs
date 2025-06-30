    using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS

{
    public class AcademicYearRepository : GenericRepository<FiscalYear>, IAcademicYearRepository
    {
        private readonly DaVDbContext _context;

        public AcademicYearRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public IQueryable<FiscalYear> Queryable()
        {
            return _context.FiscalYears.AsQueryable(); // ✅ This enables LINQ queries
        }
        public async Task<Page<FiscalYear>> GetPageable(Pageable pageable)
        {
            var list = new List<FiscalYear>();

            list = await _context.FiscalYears.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

