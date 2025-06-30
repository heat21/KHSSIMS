using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using System.Linq.Expressions;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.Settings;
using DAV.Domain.Specifications;
using System.Text;

namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class PlateNumberIssuanceRepository : GenericRepository<PlateNumberIssuance>, IPlateNumberIssuanceRepository
    {
        private readonly DaVDbContext _context;

        public PlateNumberIssuanceRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<PlateNumberIssuance>> GetPageable(Pageable pageable)
        {
            var list = new List<PlateNumberIssuance>();

            list = await _context.PlateNumberIssuance.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<bool> AnyAsync(Expression<Func<PlateNumberIssuance, bool>> predicate)
        {
            return await _context.Set<PlateNumberIssuance>().AnyAsync(predicate);
        }
        public async Task<IReadOnlyList<PlateNumberIssuance>> GetMostRecent()
        {
            return await _context.PlateNumberIssuance
                .OrderByDescending(v => v.PlateNumberIssuanceDate)
                .Take(10) // Adjust this if you need more than one recent record
                .ToListAsync();
        }
        public async Task<IEnumerable<PlateNumberIssuance>> GetPlateByIdAsync(int vehicleRegistrationId)
        {
            return await _context.PlateNumberIssuance
                                 .Where(o => o.VehicleRegistrationId == vehicleRegistrationId)
                                 .ToListAsync();
        }


        public async Task<List<PlateNumberIssuance>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds)
        {
			// Fetch all vehicle registrations from the database
			var list = _context
				 .PlateNumberIssuance
				 .AsNoTracking()
				 .AsEnumerable()
				 .Where(p => vehicleRegistrationIds.Contains(p.VehicleRegistrationId??0))
				 .ToList();

			return list;
		}


        public async Task<PlateNumberIssuance?> FirstOrDefaultAsync(ISpecification<PlateNumberIssuance> spec)
        {
            return await _context.PlateNumberIssuance
                .Where(spec.Criteria)
                .FirstOrDefaultAsync();
        }

		public async Task<List<PlateNumberIssuance>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
		{
			var query = _context.Set<PlateNumberIssuance>().AsQueryable();

			if (searchDto.VehicleRegistrationId.HasValue)
			{
				query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
			}

            if (!string.IsNullOrEmpty(searchDto.FullPlateNumber))
            {
                var normalizedSearch = NormalizeText(searchDto.FullPlateNumber);
                query = query.Where(v => NormalizeText(v.FullPlateNumber).Contains(normalizedSearch));
            }
            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                var normalizedSearch = NormalizeText(searchDto.CreatedBY);
                query = query.Where(v => NormalizeText(v.CreatedBy).Contains(normalizedSearch));
            }
            if (!string.IsNullOrEmpty(searchDto.PlateNumber))
			{
				query = query.Where(v => v.PlateNumber.Contains(searchDto.PlateNumber));
			}

			if (searchDto.EntryDate.HasValue)
			{
				var startDate = searchDto.EntryDate.Value.Date;
				var endDate = startDate.AddDays(1);

				query = query.Where(v => v.CreatedDate >= startDate && v.CreatedDate < endDate);
			}

			return await query.ToListAsync();
		}
        private static string NormalizeText(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var normalized = input.Normalize(NormalizationForm.FormC).ToLowerInvariant();

            // Ethiopic numerals mapping to Arabic numerals
            var replacements = new Dictionary<char, char>
            {
                ['፩'] = '1',
                ['፪'] = '2',
                ['፫'] = '3',
                ['፬'] = '4',
                ['፭'] = '5',
                ['፮'] = '6',
                ['፯'] = '7',
                ['፰'] = '8',
                ['፱'] = '9',
                ['፲'] = '0', // maps to 0 here just to retain digit logic — customize as needed
            };

            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                builder.Append(replacements.ContainsKey(c) ? replacements[c] : c);
            }

            return builder.ToString();
        }


        public async Task<PlateNumberIssuance?> FindAsync(Expression<Func<PlateNumberIssuance, bool>> predicate)
        {
            return await _context.PlateNumberIssuance.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _context.PlateNumberIssuance
                    .AnyAsync(v =>  v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }
    }
}
