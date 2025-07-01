using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.SIMS.StudentBIo
{
    public interface IStudentWithDrawalRepository : IGenericRepository<StudentWithDrawal>
    {

        Task<Page<StudentWithDrawal>> GetPageable(Pageable pageable);
    }
}
