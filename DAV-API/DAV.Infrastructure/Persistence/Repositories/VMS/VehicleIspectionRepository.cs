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
using System.Linq.Expressions;
using DAV.Domain.Models.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Specifications;
using System.Linq.Dynamic.Core;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class VehicleInspectionRepository : GenericRepository<VehicleInspection>, IVehicleInspectionRepository
    {
        private readonly DaVDbContext _context;

        public VehicleInspectionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleInspection>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleInspection>();

            list = await _context.VehicleInspection.ToListAsync();

            return list.UsePageable(pageable);
        }

        public async Task<bool> AnyAsync(Expression<Func<VehicleInspection, bool>> predicate)
        {
            return await _context.Set<VehicleInspection>().AnyAsync(predicate);
        }
        public async Task<IEnumerable<VehicleInspection>> GetInspectionByIdAsync(int vehicleRegistrationId)
        {
            return await _context.VehicleInspection
                                 .Where(o => o.VehicleRegistrationId == vehicleRegistrationId)
                                 .ToListAsync();
        }
        public async Task<VehicleInspection?> FirstOrDefaultAsync(ISpecification<VehicleInspection> spec)
        {
            return await _context.VehicleInspection
                .Where(spec.Criteria)
                .FirstOrDefaultAsync();
        }
        public async Task<List<VehicleInspection>> ListAsync(ISpecification<VehicleInspection> spec)
        {
            return await _context.VehicleInspection
                .Where(spec.Criteria)
                .ToListAsync();
        }
		public async Task<VehicleInspection> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId)
		{
			return await _context.VehicleInspection
				.Where(x => x.VehicleRegistrationId == vehicleRegistrationId)
				.OrderByDescending(x => x.VehicleInspectionId)
				.FirstOrDefaultAsync();
		}


        public async Task<List<VehicleInspection>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<VehicleInspection>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
            }

            if (!string.IsNullOrEmpty(searchDto.ChassisNumber))
            {
                query = query.Where(v => v.ChassisNumber.Contains(searchDto.ChassisNumber));
            }

            if (!string.IsNullOrEmpty(searchDto.EngineNumber))
            {
                query = query.Where(v => v.EngineNumber.Contains(searchDto.EngineNumber));
            }

            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                // Filter the input data here without using Normalize in SQL
                query = query.Where(v => v.CreatedBy != null);
            }

            if (searchDto.InspectionDate.HasValue)
            {
                query = query.Where(v => v.InspectionDate.Date == searchDto.InspectionDate.Value.Date);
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

        public async Task<List<VehicleInspection>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds)
        {
            // Fetch all vehicle registrations from the database
            var list = _context
                 .VehicleInspection
                 .AsNoTracking()
                 .AsEnumerable()
                 .Where(p => vehicleRegistrationIds.Contains(p.VehicleRegistrationId))
                 .ToList();

            return list;
        }
        public async Task<IReadOnlyList<VehicleInspection>> GetMostRecent()
        {
         return await _context.VehicleInspection
                .OrderByDescending(v => v.CreatedDate)
                .Take(15) // Adjust this if you need more than one recent record
                .ToListAsync();
        }

        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _context.VehicleInspection
                    .AnyAsync(v => v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }

        private class VehicleInspectionDto
        {
            public string EngineNumber { get; set; }
            public string CreatedBy { get; set; }
            public DateTime InspectionDate { get; set; }
            public string ChassisNumber { get; set; }
            public VehicleType VehicleType { get; set; }
        }
    }
}
