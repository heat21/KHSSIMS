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
using DAV.Domain.Specifications;
using DAV.Application.Dtos.VMS.VMSSetting;



namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
	public class AnnualInspectionRepository : GenericRepository<AnnualInspection>, IAnnualInspectionRepository
	{
		private readonly DaVDbContext _context;

		public AnnualInspectionRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<AnnualInspection>> GetPageable(Pageable pageable)
		{
			var list = new List<AnnualInspection>();

			list = await _context.AnnualInspection.ToListAsync();

			return list.UsePageable(pageable);
		}

        public async Task<List<AnnualInspection>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds)
        {
            // Fetch all vehicle registrations from the database
            var list = _context
                 .AnnualInspection
                 .AsNoTracking()
                 .AsEnumerable()
                 .Where(p => vehicleRegistrationIds.Contains(p.VehicleRegistrationId))
                 .ToList();

            return list;
        }

        public async Task<List<AnnualInspection>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<AnnualInspection>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
            }


         

            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                // Filter the input data here without using Normalize in SQL
                query = query.Where(v => v.CreatedBy != null);
            }

            if (searchDto.InspectionDate.HasValue)
            {
                query = query.Where(v => v.InspectionDate == searchDto.InspectionDate.Value.Date);
            }

            var pagedQuery = query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize);

            // Fetch the data from the database
            var result = await pagedQuery.ToListAsync();

            // Apply normalization in memory for CreatedBy filtering
            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                var normalizedInput = searchDto.CreatedBY.Normalize(NormalizationForm.FormC);
                result = result
                    .Where(v => v.CreatedBy != null && v.CreatedBy.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
                    .ToList();
            }

            return result;
        }


        public async Task<IReadOnlyList<AnnualInspection>> GetMostRecent()
        {
            return await _context.AnnualInspection
                   .OrderByDescending(v => v.CreatedDate)
                   .Take(15) // Adjust this if you need more than one recent record
                   .ToListAsync();
        }






        public async Task<AnnualInspection?> FirstOrDefaultAsync(ISpecification<AnnualInspection> spec)
        {
            return await _context.AnnualInspection
                .Where(spec.Criteria)
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<AnnualInspection>> GetPlateByIdAsync(int vehicleRegistrationId)
        {
            return await _context.AnnualInspection
                                 .Where(o => o.VehicleRegistrationId == vehicleRegistrationId)
                                 .ToListAsync();
        }

    }
}

