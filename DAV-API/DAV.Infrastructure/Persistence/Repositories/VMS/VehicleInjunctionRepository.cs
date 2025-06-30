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
using DAV.Application.Dtos.VMS.VMSSetting;



namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class VehicleInjunctionRepository : GenericRepository<VehicleInjunction>, IVehicleInjunctionRepository
    {
        private readonly DaVDbContext _context;

        public VehicleInjunctionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }


        public async Task<IReadOnlyList<VehicleInjunction>> GetMostRecent()
        {
            return await _context.VehicleInjunction
                .OrderByDescending(v => v.CreatedDate)
                .Take(15) // Adjust this if you need more than one recent record
                .ToListAsync();
        }

        public async Task<Page<VehicleInjunction>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleInjunction>();

            list = await _context.VehicleInjunction.ToListAsync();

            return list.UsePageable(pageable);
        }

        public async Task<VehicleInjunction?> GetPreviousInjunctionByVehicleRegistrationIdAsync(int vehicleRegistrationId)
        {
            return await _context.VehicleInjunction
                .Where(v => v.VehicleRegistrationId == vehicleRegistrationId && v.InjunctionStatus == InjunctionStatus.Injunction)
                .OrderByDescending(v => v.InjunctionDate)
                .FirstOrDefaultAsync();
        }
            public IQueryable<VehicleInjunction> FindByCondition(Expression<Func<VehicleInjunction, bool>> expression)
        {
            return _context.Set<VehicleInjunction>().Where(expression);
        }

        public async Task CreateAsync(VehicleInjunction entity)
        {
            await _context.VehicleInjunction.AddAsync(entity);
            await _context.SaveChangesAsync();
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

        public async Task<List<VehicleInjunction>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<VehicleInjunction>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
            }

            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                var normalizedSearch = NormalizeText(searchDto.CreatedBY);
                query = query.Where(v => NormalizeText(v.InjunctionApprovedBy).Contains(normalizedSearch));
            }


            if (searchDto.EntryDate.HasValue)
            {
                query = query.Where(v => v.InjunctionDate == searchDto.EntryDate.Value.Date);
            }



            return await query.ToListAsync();
        }

    }

}