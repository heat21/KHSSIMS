using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS

{
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository
    {
        private readonly DaVDbContext _context;

        public SemesterRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Semester> GetByIdAsync(int id)
        {
            return await _context.Semesters
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Semester>> GetAllSemestersAsync()
        {
            return await _context.Semesters
                .AsNoTracking()
                .OrderBy(s => s.StartDate)
                .ToListAsync();
        }

        public async Task<List<Semester>> GetActiveSemestersAsync()
        {
            var today = DateTime.Today;
            return await _context.Semesters
                .Where(s => s.RegistrationOpen != null &&
                            s.RegistrationClose != null &&
                            today >= s.RegistrationOpen &&
                            today <= s.RegistrationClose)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Semester> GetByNameAsync(string semesterName)
        {
            return await _context.Semesters
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Name == semesterName);
        }
        public async Task<Page<Semester>> GetPageable(Pageable pageable)
        {
            var list = new List<Semester>();

            list = await _context.Semesters.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}

