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
    public class PeriodRepository : GenericRepository<Period>, IPeriodRepository
    {
        private readonly DaVDbContext _context;

        public PeriodRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<Period>> GetPageable(Pageable pageable)
        {
            var list = new List<Period>();

            list = await _context.Periods.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

