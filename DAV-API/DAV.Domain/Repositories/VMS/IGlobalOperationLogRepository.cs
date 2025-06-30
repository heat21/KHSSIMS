using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Modules = DAV.Domain.Models.VMS.Modules;
namespace DAV.Domain.Repositories.VMS
{
    public interface IGlobalOperationLogRepository : IGenericRepository<GlobalOperationLog>
    {

        Task<Page<GlobalOperationLog>> GetPageable(Pageable pageable);
        Task<GlobalOperationLog> FirstOrDefaultAsync(Expression<Func<GlobalOperationLog, bool>> predicate);
		Task<Page<GlobalOperationLog>> GetPageable(Pageable pageable, Modules category, int? paymentOrderId, string? paymentReference, DateTime? date, string? level, string? ipAddress);

		// Existing methods
		//Task<GlobalOperationLog?> GetByEngineNumberOrChassisNumberAsync(string engineNumber, string chassisNumber);


	}
}
