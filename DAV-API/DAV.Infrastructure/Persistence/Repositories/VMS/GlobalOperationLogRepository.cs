using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using System.Linq.Expressions;
using DAV.Domain.Models.Settings;
using DAV.Domain.Common;
using Modules = DAV.Domain.Models.VMS.Modules;
namespace DAV.Infrastructure.Persistence.Repositories.VMS;
    using DAV.Domain.Models.VMS;

    public class GlobalOperationLogRepository : GenericRepository<GlobalOperationLog>, IGlobalOperationLogRepository
{
    private readonly DaVDbContext _context;

    public GlobalOperationLogRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<Page<GlobalOperationLog>> GetPageable(Pageable pageable, Modules category, int? id, string? userName, DateTime? date, string? level, string? ipAddress)
    {
        var list = _context
             .GlobalOperationLog
             .AsNoTracking()
             .Where(p => p.Module == category)
             .OrderByDescending(p => p.GlobalOperationLogId)
             .AsEnumerable();
        if (id.HasValue)
        {
            list = list
                .Where(p => p.GlobalOperationLogId == id);
        }
        if (!string.IsNullOrEmpty(userName))
        {
            list = list
                .Where(p => p.UserName.Contains(userName));
        }
        if (!string.IsNullOrEmpty(level))
        {
            list = list
                .Where(p => p.Level == level);
        }
        if (!string.IsNullOrEmpty(ipAddress))
        {
            list = list
                .Where(p => p.IpAddress.Contains(ipAddress));
        }

        if (date.HasValue)
        {
            list = list
                .Where(p => p.TimeAccessed.Date == date.Value.Date);
        }

        return list.UsePageable(pageable);
    }

        public async Task<Page<GlobalOperationLog>> GetPageable(Pageable pageable)
        {
            var list = new List<GlobalOperationLog>();

            list = await _context.GlobalOperationLog.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<GlobalOperationLog> FirstOrDefaultAsync(Expression<Func<GlobalOperationLog, bool>> predicate)
        {
            return await _context.GlobalOperationLog
                .AsNoTracking()
                .FirstOrDefaultAsync(predicate);

        }

        //public async Task<GlobalOperationLog?> GetByEngineNumberOrChassisNumberAsync(string engineNumber, string chassisNumber)
        //{
        //    return await _context.GlobalOperationLog
        //        .FirstOrDefaultAsync(vr => vr.EngineNumber == engineNumber || vr.ChassisNumber == chassisNumber);
        //}

    }

