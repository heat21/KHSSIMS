
using System.Diagnostics;

namespace DAV.Domain.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // Foreign Keys
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        // Relationships
        public Student Student { get; set; }
        public Course Course { get; set; }
       public Grade Grade { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }
}
