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
	public class AnnualInspectionforSpecialCaseRepository : GenericRepository<AnnualInspectionforSpecialCase>, IAnnualInspectionforSpecialCaseRepository
    {
		private readonly DaVDbContext _context;

		public AnnualInspectionforSpecialCaseRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<AnnualInspectionforSpecialCase>> GetPageable(Pageable pageable)
		{
			var list = new List<AnnualInspectionforSpecialCase>();

			list = await _context.AnnualInspectionforSpecialCase.ToListAsync();

			return list.UsePageable(pageable);
		}



        public async Task<List<AnnualInspectionforSpecialCase>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<AnnualInspectionforSpecialCase>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.AnnualInspectionSpecialCaseVehicleId == searchDto.VehicleRegistrationId.Value);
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


        public async Task<IReadOnlyList<AnnualInspectionforSpecialCase>> GetMostRecent()
        {
            return await _context.AnnualInspectionforSpecialCase
                   .OrderByDescending(v => v.CreatedDate)
                   .Take(15) // Adjust this if you need more than one recent record
                   .ToListAsync();
        }






        public async Task<AnnualInspectionforSpecialCase?> FirstOrDefaultAsync(ISpecification<AnnualInspectionforSpecialCase> spec)
        {
            return await _context.AnnualInspectionforSpecialCase
                .Where(spec.Criteria)
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<AnnualInspectionforSpecialCase>> GetPlateByIdAsync(int vehicleRegistrationId)
        {
            return await _context.AnnualInspectionforSpecialCase
                                 .Where(o => o.AnnualInspectionSpecialCaseVehicleId == vehicleRegistrationId)
                                 .ToListAsync();
        }

    }
}

