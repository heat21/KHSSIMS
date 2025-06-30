using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense
{
    public class LicenseRepository : GenericRepository<License>, ILicenseRepository
    {
        private readonly DaVDbContext _context;

        public LicenseRepository(DaVDbContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IReadOnlyList<License>> GetMostRecent()
        {
            return await _context.licenses
                .AsNoTracking()
                .OrderByDescending(v => v.CreatedDate)
                .Take(15) // Adjust this if you need more than one recent record
                .ToListAsync();
        }

        public async Task<License?> GetByPhoneNumberandOldLicenceandLicenaetypeAsync(string PhoneNumber, string OldLicense, int licencType)
        {
            return await _context.licenses
                .FirstOrDefaultAsync(vr => vr.PhoneNumber == PhoneNumber && vr.OldLicenseNumber == OldLicense && vr.LicenseTypeId == licencType);
        }

        public async Task<Page<License>> GetPageable(Pageable pageable)
        {
            var list = await _context.licenses.ToListAsync();
            return list.UsePageable(pageable);
        }

        public async Task<License> FirstOrDefaultAsync(Expression<Func<License, bool>> predicate)
        {
            return await _context.licenses
                .AsNoTracking()
                .FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> IsRegistrationNumberUniqueAsync(int? applicantId, int licenseTypeId)
        {
            try
            {
                return !await _context.licenses
                    .AnyAsync(l => l.ApplicantId == applicantId && l.LicenseTypeId == licenseTypeId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<License, bool>> predicate)
        {
            return await _context.Set<License>().AnyAsync(predicate);
        }

        public async Task<List<License>> GetFilteredAsync(LicenseSearchDto searchDto)
        {
            var query = _context.Set<License>().AsQueryable();

            // Apply filters at the database level
            if (searchDto.LicenseId != 0)
            {
                query = query.Where(v => v.LicenseId == searchDto.LicenseId);
            } 
            if (searchDto.ApplicantId !=0)
            {
                query = query.Where(v => v.ApplicantId == searchDto.ApplicantId);
            }








            if (!string.IsNullOrEmpty(searchDto.PhoneNumber))
            {
                query = query.Where(v => v.PhoneNumber.StartsWith(searchDto.PhoneNumber));
            }
            if (!string.IsNullOrEmpty(searchDto.OldLicenseNumber))
            {
                query = query.Where(v => v.OldLicenseNumber.StartsWith(searchDto.OldLicenseNumber));
            }


            // Execute database query
            var results = await query.ToListAsync();
            // Apply normalization in memory for CreatedBy filtering
            if (!string.IsNullOrEmpty(searchDto.FirstName))
            {
                var normalizedInput = searchDto.FirstName.Normalize(NormalizationForm.FormC);
                results = results
                    .Where(v => v.FirstName != null && v.FirstName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
                    .ToList();
            }
            if (!string.IsNullOrEmpty(searchDto.MiddleName))
            {
                var normalizedInput = searchDto.MiddleName.Normalize(NormalizationForm.FormC);
                results = results
                    .Where(v => v.MiddleName != null && v.MiddleName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
                    .ToList();
            }
            if (!string.IsNullOrEmpty(searchDto.LastName))
            {
                var normalizedInput = searchDto.LastName.Normalize(NormalizationForm.FormC);
                results = results
                    .Where(v => v.LastName != null && v.LastName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
                    .ToList();
            }
            // Apply Amharic normalization filtering after fetching results (in-memory)
            if (!string.IsNullOrEmpty(searchDto.FullName))
            {
                string normalizedSearch = NormalizeAmharicText(searchDto.FullName);
                results = results
                    .Where(v =>
                        NormalizeAmharicText($"{v.FirstName} {v.MiddleName ?? ""} {v.LastName}")
                            .Contains(normalizedSearch) ||
                        NormalizeAmharicText(v.FirstName ?? "").Contains(normalizedSearch) ||
                        NormalizeAmharicText(v.MiddleName ?? "").Contains(normalizedSearch) ||
                          NormalizeAmharicText(v.LastName ?? "").Contains(normalizedSearch)
                    )
                    .ToList();
            }


            return results;
        }
        private static string NormalizeAmharicText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            return input
                .Trim()
                .Normalize(NormalizationForm.FormC)
                .Replace("\t", " ") // 👈 Replace tab characters
                .Replace("፡", " ")
                .Replace("፣", " ")
                .Replace("\u202F", " ") // Narrow no-break space
                .Replace("\u00A0", " ") // Non-breaking space
                .Replace("  ", " ")
                .ToLowerInvariant();
        }


        //public async Task<List<License>> GetFilteredAsync(LicenseSearchDto searchDto)
        //{
        //    var query = _context.Set<License>().AsQueryable();

        //    // Apply filters at the database level
        //    if (searchDto.LicenseId != 0)
        //    {
        //        query = query.Where(v => v.LicenseId == searchDto.LicenseId);
        //    } 
        //    if (searchDto.ApplicantId != 0)
        //    {
        //        query = query.Where(v => v.ApplicantId == searchDto.ApplicantId);
        //    }
        //    if (!string.IsNullOrEmpty(searchDto.FirstName))
        //    {
        //        query = query.Where(v => v.FirstName.StartsWith(searchDto.FirstName));
        //    }
        //    if (!string.IsNullOrEmpty(searchDto.MiddleName))
        //    {
        //        query = query.Where(v => v.MiddleName != null && v.MiddleName.StartsWith(searchDto.MiddleName));
        //    }
        //    if (!string.IsNullOrEmpty(searchDto.LastName))
        //    {
        //        query = query.Where(v => v.LastName.StartsWith(searchDto.LastName));
        //    }
        //    if (!string.IsNullOrEmpty(searchDto.PhoneNumber))
        //    {
        //        query = query.Where(v => v.PhoneNumber.StartsWith(searchDto.PhoneNumber));
        //    }
        //    if (!string.IsNullOrEmpty(searchDto.OldLicenseNumber))
        //    {
        //        query = query.Where(v => v.OldLicenseNumber.StartsWith(searchDto.OldLicenseNumber));
        //    }

        //    // Optimize Full Name Search
        //    if (!string.IsNullOrEmpty(searchDto.FullName))
        //    {
        //        string normalizedSearchTerm = NormalizeName(searchDto.FullName);

        //        // Split the search term into parts
        //        var searchParts = normalizedSearchTerm.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        //        // Build the query dynamically
        //        foreach (var part in searchParts)
        //        {
        //            query = query.Where(v =>
        //                v.FirstName.StartsWith(part) ||
        //                (v.MiddleName != null && v.MiddleName.StartsWith(part)) ||
        //                v.LastName.StartsWith(part)
        //            );
        //        }
        //    }


        //    // Execute query with tracking disabled for performance
        //    return await query.AsNoTracking().ToListAsync();
        //}

        // Utility function to normalize names
        //private static string NormalizeName(string name)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //        return string.Empty;

        //    return name.Trim().ToLowerInvariant();
        //}
        public async Task<License?> GetByIdAsync(int licenseId)
        {
            return await _context.licenses.FindAsync(licenseId);
        }
        public IQueryable<License> GetQueryable(BaseSpecification<License> spec)
        {
            return _context.licenses
                .Where(spec.Criteria)
                .AsQueryable();
        }

        public async Task<IEnumerable<License>> ListAsync(BaseSpecification<License> spec)
        {
            return await GetQueryable(spec).ToListAsync();
        }
        public async Task UpdateAsync(License license)
        {
            _context.licenses.Update(license);
            await _context.SaveChangesAsync();
        }
    }
}