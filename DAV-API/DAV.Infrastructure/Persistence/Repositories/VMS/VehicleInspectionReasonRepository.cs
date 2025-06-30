using DAV.Domain.Models.VMS;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using System;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Repositories.VMS;



namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
	public class VehicleInspectionReasonRepository : GenericRepository<VehicleInspectionReason>, IVehicleInspectionReasonRepository
	{
		private readonly DaVDbContext _context;

		public VehicleInspectionReasonRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<VehicleInspectionReason>> GetPageable(Pageable pageable)
		{
			var list = new List<VehicleInspectionReason>();

			list = await _context.VehicleInspectionReason.ToListAsync();

			return list.UsePageable(pageable);
		}


	}
}

