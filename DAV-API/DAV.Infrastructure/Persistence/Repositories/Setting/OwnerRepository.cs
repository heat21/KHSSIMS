//using DAV.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;
//using DAV.Domain.Common.Pagination;
//using DAV.Domain.Models;
//using DAV.Domain.Repositories;
//using DAV.Infrastructure.Utility.Pagination.Extensions;
//using DAV.Domain.Models.Settings;
//using DAV.Domain.Repositories.Settings;
//using DAV.Domain.Models.VMS;
//using System.Linq.Expressions;
//using DAV.Domain.Specifications;
//using System.Text;
//using System.Linq.Dynamic.Core;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//using System.Threading.Tasks;
//namespace DAV.Infrastructure.Persistence.Repositories.Settings
//{
//    public class OwnerRepository : GenericRepository<Owner>, IOwnerRepository
//    {
//        private readonly DaVDbContext _context;

//        public OwnerRepository(DaVDbContext context) : base(context)
//        {
//            _context = context;
//        }
//        public async Task<Owner?> FirstOrDefaultAsync(ISpecification<Owner> spec)
//        {
//            return await _context.Owner
//                .Where(spec.Criteria)
//                .FirstOrDefaultAsync();
//        }
//        public async Task<Page<Owner>> GetPageable(Pageable pageable)
//        {
//            var list = new List<Owner>();

//            list = await _context.Owner.ToListAsync();

//            return list.UsePageable(pageable);
//        }
//        public async Task<bool> AnyAsync(Expression<Func<Owner, bool>> predicate)
//        {
//            return await _context.Set<Owner>().AnyAsync(predicate);
//        }
//        public async Task<IReadOnlyList<Owner>> GetMostRecent()
//        {
//            return await _context.Owner
//                .OrderByDescending(v => v.CreatedDate)
//                .Take(15) // Adjust this if you need more than one recent record
//                .ToListAsync();
//        }



//        public async Task<List<Owner>> GetByVehicleRegistrationIdsAsync(List<int> vehicleRegistrationIds)
//        {
//			// Fetch all vehicle registrations from the database
//			var list = _context
//				   .Owner
//				   .AsNoTracking()
//				   .AsEnumerable()
//				   .Where(p => vehicleRegistrationIds.Contains(p.VehicleRegistrationId))
//				   .ToList();

//			return list;
//		}

//        public async Task<IEnumerable<Owner>> GetOwnersByVehicleRegistrationIdAsync(int vehicleRegistrationId)
//		{
//			return await _context.Owner
//								 .Where(o => o.VehicleRegistrationId == vehicleRegistrationId)
//								 .ToListAsync();
//		}

//        //public async Task<List<Owner>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
//        //{
//        //    var query = _context.Set<Owner>().AsQueryable();

//        //    // Apply database-level filters
//        //    if (searchDto.VehicleRegistrationId.HasValue)
//        //    {
//        //        query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
//        //    }

//        //    if (!string.IsNullOrEmpty(searchDto.KebeleName))
//        //    {
//        //        query = query.Where(v => v.KebeleName.Contains(searchDto.KebeleName));
//        //    }







//        //    if (searchDto.EntryDate.HasValue)
//        //    {
//        //        query = query.Where(v => v.CreatedDate.Date == searchDto.EntryDate.Value.Date);
//        //    }



//        //    // Apply FullName filter before executing query


//        //    // Apply pagination before executing query
//        //    query = query.Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
//        //                 .Take(searchDto.PageSize);

//        //    // Execute database query
//        //    var results = await query.ToListAsync();
//        //    // Apply normalization in memory for CreatedBy filtering
//        //    if (!string.IsNullOrEmpty(searchDto.FristName))
//        //    {
//        //        var normalizedInput = searchDto.FristName.Normalize(NormalizationForm.FormC);
//        //        results = results
//        //            .Where(v => v.FristName != null && v.FristName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
//        //            .ToList();
//        //    }

//        //    // Appl if (!string.IsNullOrEmpty(searchDto.FristName))
//        //    if (!string.IsNullOrEmpty(searchDto.LocalLanguageFristName))
//        //    {
//        //        var normalizedInput = searchDto.LocalLanguageFristName.Normalize(NormalizationForm.FormC);
//        //        results = results
//        //            .Where(v => v.LocalLanguageFristName != null && v.LocalLanguageFristName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
//        //            .ToList();
//        //    }
//        //    if (!string.IsNullOrEmpty(searchDto.CreatedBY))
//        //    {
//        //        var normalizedInput = searchDto.CreatedBY.Normalize(NormalizationForm.FormC);
//        //        results = results
//        //            .Where(v => v.CreatedBy != null && v.CreatedBy.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
//        //            .ToList();
//        //    }
//        //    // Apply Amharic normalization filtering after fetching results (in-memory)
//        //    if (!string.IsNullOrEmpty(searchDto.FullName))
//        //    {
//        //        string normalizedSearch = NormalizeAmharicText(searchDto.FullName);
//        //        results = results
//        //            .Where(v =>
//        //                NormalizeAmharicText($"{v.FristName} {v.MiddleName ?? ""} {v.LastName}")
//        //                    .Contains(normalizedSearch) ||
//        //                NormalizeAmharicText(v.OrganizationName ?? "").Contains(normalizedSearch) ||
//        //                NormalizeAmharicText(v.GroupName ?? "").Contains(normalizedSearch)
//        //            )
//        //            .ToList();
//        //    }


//        //    return results;
//        //}
//        public async Task<List<Owner>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto)
//        {
//            // Step 1: Build initial DB query with database-level filters
//            var query = _context.Set<Owner>().AsQueryable();

//            if (searchDto.VehicleRegistrationId.HasValue)
//            {
//                query = query.Where(v => v.VehicleRegistrationId == searchDto.VehicleRegistrationId.Value);
//            }

//            if (!string.IsNullOrEmpty(searchDto.KebeleName))
//            {
//                query = query.Where(v => v.KebeleName.Contains(searchDto.KebeleName));
//            }

//            if (searchDto.EntryDate.HasValue)
//            {
//                var date = searchDto.EntryDate.Value.Date;
//                query = query.Where(v => v.CreatedDate >= date && v.CreatedDate < date.AddDays(1));
//            }

//            if (!string.IsNullOrEmpty(searchDto.FristName))
//            {
//                query = query.Where(v => v.FristName.Contains(searchDto.FristName));
//            }

//            if (!string.IsNullOrEmpty(searchDto.LocalLanguageFristName))
//            {
//                query = query.Where(v => v.LocalLanguageFristName.Contains(searchDto.LocalLanguageFristName));
//            }

//            if (!string.IsNullOrEmpty(searchDto.CreatedBY))
//            {
//                query = query.Where(v => v.CreatedBy.Contains(searchDto.CreatedBY));
//            }

//            // Step 2: Apply pagination and fetch from DB
//            var filteredOwners = await query
//                .OrderBy(v => v.OwnerId)
//                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
//                .Take(searchDto.PageSize)
//                .ToListAsync();

//            // Step 3: In-memory filtering using Amharic-safe full name normalization
//            if (!string.IsNullOrWhiteSpace(searchDto.FullName))
//            {
//                var normalizedSearch = NormalizeAmharicText(searchDto.FullName);

//                filteredOwners = filteredOwners
//                    .Where(v =>
//                    {
//                        var fullName = string.Join(" ", v.FristName ?? "", v.MiddleName ?? "", v.LastName ?? "");
//                        return NormalizeAmharicText(fullName).Contains(normalizedSearch)
//                            || NormalizeAmharicText(v.OrganizationName ?? "").Contains(normalizedSearch)
//                            || NormalizeAmharicText(v.GroupName ?? "").Contains(normalizedSearch);
//                    })
//                    .ToList();
//            }
//            return filteredOwners;
//        }

//        private static string NormalizeAmharicText(string input)
//        {
//            if (string.IsNullOrWhiteSpace(input))
//                return string.Empty;

//            return input
//                .Trim()
//                .Normalize(NormalizationForm.FormC) // Normalize Unicode
//                .Replace("፡", " ")
//                .Replace("፣", " ")
//                .Replace("\u202F", " ") // Narrow no-break space
//                .Replace("\u00A0", " ") // Non-breaking space
//                .Replace("  ", " ")
//                .ToLowerInvariant(); // Optional: case-insensitive
//        }

//        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
//        {
//            try
//            {
//                return !await _context.Owner
//                    .AnyAsync(v =>  v.VehicleRegistrationId == vehicleRegistrationId);
//            }
//            catch (Exception ex)
//            {
//                // Log the exception for debugging purposes
//                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
//                throw; // Rethrow the exception to handle it higher up in the call stack
//            }
//        }
//    }
//}
