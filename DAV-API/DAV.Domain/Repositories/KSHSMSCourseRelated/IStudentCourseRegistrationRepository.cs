using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IStudentCourseRegistrationRepository : IGenericRepository<StudentCourseRegistration>
    {
        Task RegisterStudentAsync(StudentCourseRegistration registration);
        Task RegisterBulkAsync(IEnumerable<StudentCourseRegistration> registrations);
        Task<bool> IsRegisteredAsync(int studentId, int courseId, int semesterId);
        Task<IEnumerable<CurriculumCourse>> GetCoursesByGradeLevelAsync(int gradeLevel);
        Task<IEnumerable<Semester>> GetActiveSemestersAsync();
        //Task<List<StudentCourseRegistration>> GetByStudentIdAsync(int studentId);
        // Task RegisterBulkAsync(List<StudentCourseRegistration> registrations);
        Task<List<StudentBio>> GetStudentsByAssessmentIdAsync(int assessmentId);
    }
}
