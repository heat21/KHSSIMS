using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using System.Text;
using System.Linq.Expressions;

namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class VehicleOwnershipTransferRepository : GenericRepository<VehicleOwnershipTransfer>, IVehicleOwnershipTransferRepository
    {
        private readonly DaVDbContext _context;

        public VehicleOwnershipTransferRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<VehicleOwnershipTransfer>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<VehicleOwnershipTransfer>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
            }




            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                // Filter the input data here without using Normalize in SQL
                query = query.Where(v => v.CreatedBy != null);
            }

            if (searchDto.CreatedDate.HasValue)
            {
                query = query.Where(v => v.CreatedDate == searchDto.CreatedDate.Value.Date);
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
        public async Task<VehicleOwnershipTransfer?> CheckUniqness(int VehicleId, int EstimationId)
        {
            return await _context.VehicleOwnershipTransfer
                .FirstOrDefaultAsync(vr => vr.VehicleRegistrationId == VehicleId && vr.VehiclePriceEstimationId == EstimationId);
        }

        //public async Task<bool> AnyAsync(Expression<Func<VehicleOwnershipTransfer, bool>> predicate)
        //{
        //    return await _context.Set<VehicleOwnershipTransfer>().AnyAsync(predicate);
        //}

        public async Task<IReadOnlyList<VehicleOwnershipTransfer>> GetMostRecent()
        {
            return await _context.VehicleOwnershipTransfer
                   .OrderByDescending(v => v.CreatedDate)
                   .Take(15) // Adjust this if you need more than one recent record
                   .ToListAsync();
        }



        public async Task<Page<VehicleOwnershipTransfer>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleOwnershipTransfer>();

            list = await _context.VehicleOwnershipTransfer.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
