using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.Setting

{
    public class InspectionCheckListRepository : GenericRepository<InspectionCheckList>, IInspectionCheckListRepository
    {
        private readonly DaVDbContext _context;

        public InspectionCheckListRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<InspectionCheckList>> GetPageable(Pageable pageable)
        {
            var list = new List<InspectionCheckList>();

            list = await _context.InspectionCheckLists.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
