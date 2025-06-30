
namespace DAV.Domain.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleNmae { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        // Relationships
        public ICollection<Course> Courses { get; set; }
        public int? UserAccountId { get; set; }
        public UserAccount UserAccount { get; set; }
    }
}
