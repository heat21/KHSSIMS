using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.SIMS.StudentBIo
{
    public interface IStudentRegistrationRepository : IGenericRepository<StudentRegistration>
    {
        Task<StudentRegistration> GetStudentForRegistration(int id);
		//Task<List<StudentRegistration>> GetStudentsByCourseIdAsync(int courseId);
		Task<Page<StudentRegistration>> GetPageable(Pageable pageable);
        

    }
}
