using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using System.Linq.Expressions;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.VMS;
using DAV.Domain.Specifications;
using DAV.Domain.Models.LMS.DrivingLicense;
using System.Text;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class ApplicantRepository : GenericRepository<Applicant>, IApplicantRepository
{
    private readonly DaVDbContext _context;
    private readonly DbSet<Applicant> _dbSet; // Field declaration

    public ApplicantRepository(DaVDbContext context) : base(context)
    {
        _context = context;
        _dbSet = context.Set<Applicant>(); // Initialization
    }

    public async Task<IReadOnlyList<Applicant>> GetMostRecent()
    {
        return await _context.Applicants
            .OrderByDescending(v => v.CreatedDate)
            .Take(40) // Adjust this if you need more than one recent record
            .ToListAsync();
    }

    public object GetApplicantById(int applicantId)
    {
        throw new NotImplementedException();
    }

    public async Task<Page<Applicant>> GetPageable(Pageable pageable)
    {
        var list = await _context.Applicants.ToListAsync();
        return list.UsePageable(pageable);
    }

    public async Task<Applicant> FirstOrDefaultAsync(ISpecification<Applicant> spec)
    {
        return await _context.Applicants
            .Where(spec.Criteria)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> IsRegistrationNumberUniqueAsync(string firstName, string middleName, string lastName, string phoneNumber, int licenseTypeId)
    {
        try
        {
            // Check if there is any applicant that matches the given first name, middle name, last name, and phone number
            return !await _context.Applicants
                .AnyAsync(l => l.FirstName == firstName && l.MiddleName == middleName && l.LastName == lastName && l.PhoneNumber == phoneNumber && l.LicenseTypeId == licenseTypeId);
        }
        catch (Exception ex)
        {
            // Log the exception for debugging purposes
            Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
            throw; // Rethrow the exception to handle it higher up in the call stack
        }
    }

    public async Task<bool> AnyAsync(Expression<Func<Applicant, bool>> predicate)
    {
        return await _context.Set<Applicant>().AnyAsync(predicate);
    }
    public async Task<bool> AnyAsync(Expression<Func<License, bool>> predicate)
    {
        return await _context.Set<License>().AnyAsync(predicate);
    }

    public async Task<List<Applicant>> GetFilteredAsync(ApplicantSearchDto searchDto)
    {
        var query = _context.Set<Applicant>().AsQueryable();

        // Apply filters at the database level
        if (searchDto.ApplicantId != 0)
        {
            query = query.Where(v => v.ApplicantId == searchDto.ApplicantId);
        }
      







        if (!string.IsNullOrEmpty(searchDto.PhoneNumber))
        {
            query = query.Where(v => v.PhoneNumber.StartsWith(searchDto.PhoneNumber));
        }
        if (!string.IsNullOrEmpty(searchDto.OldApplicantId))
        {
            query = query.Where(v => v.OldApplicantId.StartsWith(searchDto.OldApplicantId));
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

        // Appl if (!string.IsNullOrEmpty(searchDto.FristName))
        //if (!string.IsNullOrEmpty(searchDto.LocalLanguageFristName))
        //{
        //    var normalizedInput = searchDto.LocalLanguageFristName.Normalize(NormalizationForm.FormC);
        //    results = results
        //        .Where(v => v.LocalLanguageFristName != null && v.LocalLanguageFristName.Normalize(NormalizationForm.FormC).Contains(normalizedInput))
        //        .ToList();
        //}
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
            .Normalize(NormalizationForm.FormC)  // Standardize Unicode characters
            .Replace("  ", " ")                  // Replace double spaces
            .Replace("፡", " ")                  // Amharic colon to space
            .Replace("፣", " ")                  // Amharic comma to space
            .Replace(" ", " ")                  // Narrow no-break space
            .Replace(" ", " ");                 // Non-breaking space
    }
    //public async Task<List<Applicant>> GetFilteredAsync(ApplicantSearchDto searchDto)
    //{
    //    var query = _context.Set<Applicant>().AsQueryable();

    //    // Apply filters at the database level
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
    //    if (!string.IsNullOrEmpty(searchDto.OldApplicantId))
    //    {
    //        query = query.Where(v => v.OldApplicantId.StartsWith(searchDto.OldApplicantId));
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

    //// Utility function to normalize names
    //private static string NormalizeName(string name)
    //{
    //    if (string.IsNullOrWhiteSpace(name))
    //        return string.Empty;

    //    return name.Trim().ToLowerInvariant();
    //}
    public async Task<Applicant> GetAsync(Expression<Func<Applicant, bool>> predicate)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(predicate);
    }
    public async Task<Applicant?> FindAsync(Expression<Func<Applicant, bool>> predicate)
    {
        return await _context.Set<Applicant>().FirstOrDefaultAsync(predicate);
    }
}