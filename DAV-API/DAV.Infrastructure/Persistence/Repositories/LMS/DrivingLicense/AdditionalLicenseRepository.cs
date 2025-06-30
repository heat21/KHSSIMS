using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class AdditionalLicenseRepository : GenericRepository<AdditionalLicense>, IAdditionalLicenseRepository
{
    private readonly DaVDbContext _context;

    public AdditionalLicenseRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<AdditionalLicense>> GetPageable(Pageable pageable)
    {
        var list = new List<AdditionalLicense>();

        list = await _context.AdditionalLicenses.ToListAsync();

        return list.UsePageable(pageable);
    }
    public async Task<IReadOnlyList<AdditionalLicense>> GetAllByLicenseId(int licenseId)
    {
       return  await _context.AdditionalLicenses
            .AsNoTracking()
            .Where(la => la.LicenseId == licenseId)
            .ToListAsync();
    }
    public async Task<bool> AnyAsync(Expression<Func<AdditionalLicense, bool>> predicate)
    {
        return await _context.Set<AdditionalLicense>().AnyAsync(predicate);
    }
    public async Task<bool> IsRegistrationNumberUniqueAsync(int licenseId, int licenseTypeId)
    {
        try
        {
            // Check if there is any applicant that matches the given first name, middle name, last name, and phone number
            return !await _context.AdditionalLicenses
                .AnyAsync(l => l.LicenseId== licenseId  && l.LicenseTypeId == licenseTypeId);
        }
        catch (Exception ex)
        {
            // Log the exception for debugging purposes
            Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
            throw; // Rethrow the exception to handle it higher up in the call stack
        }
      
    }
}
