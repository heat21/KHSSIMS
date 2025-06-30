using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting
{
    public class InspectionTechnicianRepository:GenericRepository<InspectionTechnician>, IInspectionTechnicianRepository
    {
        private readonly DaVDbContext _context;

        public InspectionTechnicianRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InspectionTechnician>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectionTechnician>();

            list = await _context.InspectionTechnicians.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

