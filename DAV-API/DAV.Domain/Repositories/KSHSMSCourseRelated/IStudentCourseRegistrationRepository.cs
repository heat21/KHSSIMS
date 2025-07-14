using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IStudentCourseRegistrationRepository : IGenericRepository<StudentCourseRegistration>
    {
        Task RegisterStudentAsync(StudentCourseRegistration registration);
        Task RegisterBulkAsync(IEnumerable<StudentCourseRegistration> registrations);
        Task<bool> IsRegisteredAsync(int studentSectionId,int studentId, int courseId, int semesterId);
        Task<IEnumerable<CurriculumCourse>> GetCoursesByGradeLevelAsync(int gradeLevel);
        Task<IEnumerable<Semester>> GetActiveSemestersAsync();
        //Task RegisterBulkAsync(List<StudentCourseRegistration> registrations);
        Task<List<StudentCourseRegistration>> GetAllAsync();
        Task<StudentCourseRegistration> GetByIdAsync(int id);
        Task<List<StudentCourseRegistration>> GetByStudentAndSemesterAsync(int studentId, int semesterId);
        Task<bool> DeleteAsync(int id);
        Task AddAsync(StudentCourseRegistration registration);
        // Change return type to match implementation
        Task<StudentCourseRegistrationDto> GetRegisteredCoursesWithDetailsAsync(int studentBioId, int semesterId);
    }
    public class StudentCourseRegistrationDto
    {
        public int Id { get; set; }
        public int StudentBioId { get; set; }
        public string StudentFullName { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public List<RegisteredCourseDto> RegisteredCourses { get; set; } = new();
    }

    public class RegisteredCourseDto
    {
        public int CurriculumCourseId { get; set; }
        public string CourseName { get; set; }
        public int GradeLevel { get; set; }
        public string Status { get; set; }
    }
}
