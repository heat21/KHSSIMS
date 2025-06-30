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
    public class InspectionInstitutionRepository:GenericRepository<InspectionInstitution>,IInspectionInstitutionRepository
    {
        private readonly DaVDbContext _context;

        public InspectionInstitutionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InspectionInstitution>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectionInstitution>();

            list = await _context.InspectionInstitutions.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

