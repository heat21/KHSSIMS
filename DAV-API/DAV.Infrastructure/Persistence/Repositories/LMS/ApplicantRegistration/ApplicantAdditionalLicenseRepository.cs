using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using System.Linq.Expressions;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class ApplicantAdditionalLicenseRepository : GenericRepository<ApplicantAdditionalLicense>, IApplicantAdditionalLicenseRepository
{
    private readonly DaVDbContext _context;

    public ApplicantAdditionalLicenseRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IReadOnlyList<ApplicantAdditionalLicense>> GetMostRecent()
    {
        return await _context.ApplicantAdditionalLicenses
            .OrderByDescending(v => v.CreatedDate)
            .Take(40) // Adjust this if you need more than one recent record
            .ToListAsync();
    }
    public async Task<Page<ApplicantAdditionalLicense>> GetPageable(Pageable pageable)
    {
        var list = await _context.ApplicantAdditionalLicenses.ToListAsync();
        return list.UsePageable(pageable);
    }
	public async Task<IReadOnlyList<ApplicantAdditionalLicense>> GetAllByLicenseTypeId(int applicantId)
	{
		return await _context.ApplicantAdditionalLicenses
			 .AsNoTracking()
			 .Where(la => la.ApplicantId == applicantId)
			 .ToListAsync();
	}
	public async Task<bool> IsRegistrationNumberUniqueAsync(int applicantId, int licenseTypeId)
    {
        try
        {
            // Check if there is any applicant that matches the given first name, middle name, last name, and phone number
            return !await _context.ApplicantAdditionalLicenses
                .AnyAsync(l => l.ApplicantId == applicantId  && l.LicenseTypeId == licenseTypeId);
        }
        catch (Exception ex)
        {
            // Log the exception for debugging purposes
            Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
            throw; // Rethrow the exception to handle it higher up in the call stack
        }
    }

    public async Task<bool> AnyAsync(Expression<Func<ApplicantAdditionalLicense, bool>> predicate)
    {
        return await _context.Set<ApplicantAdditionalLicense>().AnyAsync(predicate);
    }

    public async Task<List<ApplicantAdditionalLicense>> GetFilteredAsync(ApplicantAddLicenseSearchDto searchDto)
    {
        var query = _context.Set<ApplicantAdditionalLicense>().AsQueryable();

        if (searchDto.ApplicantId != 0)
        {
            query = query.Where(v => v.ApplicantId == searchDto.ApplicantId);
        }
        if (searchDto.LicenseTypeId != 0)
        {
            query = query.Where(v => v.LicenseTypeId == searchDto.LicenseTypeId);
        }

        return await query.ToListAsync();
    }
    public async Task<ApplicantAdditionalLicense?> FindAsync(Expression<Func<ApplicantAdditionalLicense, bool>> predicate)
    {
        return await _context.Set<ApplicantAdditionalLicense>().FirstOrDefaultAsync(predicate);
    }
}
