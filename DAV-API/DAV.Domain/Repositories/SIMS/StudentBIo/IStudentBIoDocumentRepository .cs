using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.StudentBio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.SIMS.StudentBIo
{
    public interface IStudentBioDocumentRepository : IGenericRepository<StudentBioDocument>
    {

        Task<Page<StudentBioDocument>> GetPageable(Pageable pageable);
    }
}
