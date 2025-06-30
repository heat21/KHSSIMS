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
using DAV.Domain.Specifications;
using System.Text;

namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class VehicleRegistrationRepository : GenericRepository<VehicleRegistration>, IVehicleRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public VehicleRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleRegistration>();

            list = await _context.VehicleRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }
         public async Task<VehicleRegistration> FirstOrDefaultAsync(Expression<Func<VehicleRegistration, bool>> predicate)
    {
        return await _context.VehicleRegistration
            .AsNoTracking()
            .FirstOrDefaultAsync(predicate);

    }
		public async Task<List<VehicleRegistration>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
		{
			var query = _context.Set<VehicleRegistration>().AsQueryable();

			if (searchDto.VehicleRegistrationId.HasValue)
			{
				query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
			}
            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                var normalizedSearch = NormalizeText(searchDto.CreatedBY);
                query = query.Where(v => NormalizeText(v.CreatedBy).Contains(normalizedSearch));
            }
            if (!string.IsNullOrEmpty(searchDto.ChassisNumber))
			{
				query = query.Where(v => v.ChassisNumber.Contains(searchDto.ChassisNumber));
			}

			if (!string.IsNullOrEmpty(searchDto.EngineNumber))
			{
				query = query.Where(v => v.EngineNumber.Contains(searchDto.EngineNumber));
			}

			if (searchDto.EntryDate.HasValue)
			{
				query = query.Where(v => v.EntryDate == searchDto.EntryDate.Value.Date);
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
        public async Task<VehicleRegistration?> FirstOrDefaultAsync(ISpecification<VehicleRegistration> spec)
        {
            return await _context.VehicleRegistration
                .Where(spec.Criteria)
                .FirstOrDefaultAsync();
        }
        public async Task<IReadOnlyList<VehicleRegistration>> GetMostRecent()
        {
            return await _context.VehicleRegistration
                .OrderByDescending(v => v.EntryDate)
                .Take(15) // Adjust this if you need more than one recent record
                .ToListAsync();
        }
        public async Task<List<VehicleRegistration>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds)
        {
            // Fetch all vehicle registrations from the database
        
			var list = _context
				 .VehicleRegistration
				 .AsNoTracking()
				 .AsEnumerable()
				 .Where(p => vehicleRegistrationIds.Contains(p.VehicleRegistrationId))
				 .ToList();

			return list;
		}
        public async Task<List<VehicleRegistration>> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId)
        {
            // Fetch the vehicle registration where EntryDate is less than one year
            var list = await _context.VehicleRegistration
                .AsNoTracking()
                .Where(p => p.VehicleRegistrationId == vehicleRegistrationId && p.EntryDate >= DateTime.Now.AddYears(-1))
                .ToListAsync();

            if (list.Any())
            {
                foreach (var vehicle in list)
                {
                    var inspections = await GetInspectionByIdAsync(vehicle.VehicleRegistrationId);

                    if (inspections.Any())
                    {
                        vehicle.EntryDate = inspections.MaxBy(o => o.VehicleInspectionId)?.InspectionDate ?? vehicle.EntryDate;
                    }
                }
            }

            return list;
        }


        public async Task<IEnumerable<VehicleInspection>> GetInspectionByIdAsync(int vehicleRegistrationId)
        {
            return await _context.VehicleInspection
                                  .Where(o => o.VehicleRegistrationId == vehicleRegistrationId)
                                  .ToListAsync();
        }



        public async Task<List<VehicleRegistration>> GetVehiclesFilteredAsync(DateTime fromDate, DateTime upDate, string? createdBy)
		{
			// Start the query with the DbSet
			var query = _context.VehicleRegistration.AsQueryable();

			// Filter by date range
			query = query.Where(v => v.CreatedDate >= fromDate && v.CreatedDate <= upDate);

			// Filter by CreatedBy if specified
			if (!string.IsNullOrEmpty(createdBy))
			{
				query = query.Where(v => v.CreatedBy == createdBy);
			}

			// Execute the query and return the results
			return await query.ToListAsync();
		}


		public async Task<VehicleRegistration?> GetByEngineNumberOrChassisNumberAsync(string engineNumber, string chassisNumber)
        {
            return await _context.VehicleRegistration
                .FirstOrDefaultAsync(vr => vr.EngineNumber == engineNumber || vr.ChassisNumber == chassisNumber);
        }
        //public async Task<VehicleRegistration?> GetVehicleInformationAsync(VehicleInformationDto searchingDto)
        //{
        //    return await (from vr in _context.VehicleRegistration
        //                  join pni in _context.PlateNumberIssuance on vr.VehicleRegistrationId equals pni.VehicleRegistrationId into pniGroup
        //                  from pni in pniGroup.DefaultIfEmpty()
        //                  join owner in _context.Owner on vr.VehicleRegistrationId equals owner.VehicleRegistrationId into ownerGroup
        //                  from owner in ownerGroup.DefaultIfEmpty()
        //                  where (string.IsNullOrEmpty(searchingDto.FullPlateNumber) || pni.FullPlateNumber == searchingDto.FullPlateNumber) &&
        //                        (searchingDto.VehicleRegistrationNumber == 0 || vr.VehicleRegistrationId == searchingDto.VehicleRegistrationNumber) &&
        //                        (string.IsNullOrEmpty(searchingDto.OwnerName) || owner.BrandName == searchingDto.OwnerName)
        //                  select vr)
        //                  .FirstOrDefaultAsync();
        //}


    }
}
