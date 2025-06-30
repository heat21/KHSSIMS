using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.TMS;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.TMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.TMS;


public class IncidentDocumentRepository : GenericRepository<IncidentDocument>, IIncidentDocumentRepository
{
    private readonly DaVDbContext _context;

    public IncidentDocumentRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<IncidentDocument>> GetPageable(Pageable pageable)
    {
        var list = new List<IncidentDocument>();

        list = await _context.IncidentDocuments.ToListAsync();

        return list.UsePageable(pageable);
    }


}
