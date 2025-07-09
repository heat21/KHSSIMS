
namespace DAV.Domain.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // Relationships
        public ICollection<Enrollment> Enrollments { get; set; }
        public int? UserAccountId { get; set; }
       public UserAccount UserAccount { get; set; }
    }
}
