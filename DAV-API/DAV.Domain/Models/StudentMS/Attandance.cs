
namespace DAV.Domain.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }

        // Foreign Key
        public int EnrollmentId { get; set; }

        // Relationship
        public Enrollment Enrollment { get; set; }
    }
}
