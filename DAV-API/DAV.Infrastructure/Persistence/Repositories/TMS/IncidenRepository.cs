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


public class IncidentRepository : GenericRepository<Incident>, IIncidentRepository
{
    private readonly DaVDbContext _context;

    public IncidentRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<Incident>> GetPageable(Pageable pageable)
    {
        var list = new List<Incident>();

        list = await _context.Incidents.ToListAsync();

        return list.UsePageable(pageable);
    }


}
