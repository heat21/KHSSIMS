using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using System.Linq.Expressions;
using DAV.Domain.Specifications;
using DAV.Application.Dtos.VMS.VMSSetting;
using System.Text;

namespace DAV.Infrastructure.Persistence.Repositories.VMS
{
    public class VehicleOwnershipCertificateRepository : GenericRepository<VehicleOwnershipCertificate>, IVehicleOwnershipCertificateRepository
    {
        private readonly DaVDbContext _context;

        public VehicleOwnershipCertificateRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleOwnershipCertificate>> GetPageable(Pageable pageable)
        {
            var list = await _context.VehicleOwnershipCertificate.ToListAsync();
            return list.UsePageable(pageable);
        }
        //public async Task<bool> IsPrintApprovedForVehicleAsync(int vehicleRegistrationId)
        //{
        //    var spec = new BaseSpecification<VehicleOwnershipCertificate>(o => o.VehicleRegistrationId == vehicleRegistrationId && o.IsPrintApproved);
        //    return (await _context.VehicleOwnershipCertificate.CountAsync(spec)) > 0;
        //}

        public async Task<bool> AnyAsync(Expression<Func<VehicleOwnershipCertificate, bool>> predicate)
        {
            return await _context.Set<VehicleOwnershipCertificate>().AnyAsync(predicate);
        }

        public async Task<Page<VehicleOwnershipCertificate>> GetPageable(Pageable pageable, int? OwnershipNumber, int? VehiclId, string? CreatedBy, DateTime? date)
        {
            var list = _context
                 .VehicleOwnershipCertificate
                 .AsNoTracking()

                 .Where(p => p.IsPrintApproved == true)
                 .OrderByDescending(p => p.VehicleOwnershipCertificateId)
                 .AsEnumerable();
            if (VehiclId.HasValue)
            {
                list = list
                    .Where(p => p.VehicleRegistrationId == VehiclId);
            }
            if (!string.IsNullOrEmpty(CreatedBy))
            {
                list = list
                    .Where(p => p.CreatedBy.Contains(CreatedBy));
            }

            if (date.HasValue)
            {
                list = list
                    .Where(p => p.IssueDate.Date == date.Value.Date);
            }




            return list.UsePageable(pageable);
        }
        public async Task<VehicleOwnershipCertificate?> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId)
        {
            return await _context.VehicleOwnershipCertificate
                .FirstOrDefaultAsync(v => v.VehicleRegistrationId == vehicleRegistrationId);
        }



        public async Task<List<VehicleOwnershipCertificate>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
        {
            var query = _context.Set<VehicleOwnershipCertificate>().AsQueryable();

            if (searchDto.VehicleRegistrationId.HasValue)
            {
                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
            }




            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
            {
                // Filter the input data here without using Normalize in SQL
                query = query.Where(v => v.CreatedBy != null);
            }

            if (searchDto.IssueDate.HasValue)
            {
                query = query.Where(v => v.IssueDate == searchDto.IssueDate.Value.Date);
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


        public async Task<IReadOnlyList<VehicleOwnershipCertificate>> GetMostRecent()
        {
            return await _context.VehicleOwnershipCertificate
                   .OrderByDescending(v => v.CreatedDate)
                   .Take(15) // Adjust this if you need more than one recent record
                   .ToListAsync();
        }





        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _context.VehicleOwnershipCertificate
                    .AnyAsync(v =>  v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }

        // Create method moved to the service layer; use appropriate methods from the repository here.
    }
}
