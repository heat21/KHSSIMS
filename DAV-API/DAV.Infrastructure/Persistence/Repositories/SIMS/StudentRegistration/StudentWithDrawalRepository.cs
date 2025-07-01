using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;

namespace DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo
{
    public class StudentWithDrawalRepository : GenericRepository<StudentWithDrawal>, IStudentWithDrawalRepository
    {
        private readonly DaVDbContext _context;

        public StudentWithDrawalRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<StudentWithDrawal>> GetPageable(Pageable pageable)
        {
            var list = new List<StudentWithDrawal>();

            list = await _context.StudentWithdrawal.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
