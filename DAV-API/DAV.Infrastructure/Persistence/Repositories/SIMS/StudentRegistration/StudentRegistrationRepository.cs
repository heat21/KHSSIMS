using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo
{
    public class StudentRegistrationRepository : GenericRepository<StudentRegistration>, IStudentRegistrationRepository
    {
        private readonly DaVDbContext _context;

        public StudentRegistrationRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<StudentRegistration>> GetPageable(Pageable pageable)
        {
            var list = new List<StudentRegistration>();

            list = await _context.StudentRegistration.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
