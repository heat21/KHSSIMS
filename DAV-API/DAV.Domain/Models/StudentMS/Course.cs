
namespace DAV.Domain.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        // Foreign Keys
        public int DepartmentId { get; set; }
        public int InstructorId { get; set; }

        // Relationships
       public Department Department { get; set; }
        public Instructor Instructor { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
