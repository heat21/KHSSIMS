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
    public class StudentBioDocumentRepository : GenericRepository<StudentBioDocument>, IStudentBioDocumentRepository
    {
        private readonly DaVDbContext _context;

        public StudentBioDocumentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<StudentBioDocument>> GetPageable(Pageable pageable)
        {
            var list = new List<StudentBioDocument>();

            list = await _context.StudentBioDocument.ToListAsync();

            return list.UsePageable(pageable);
        }


    }
}
