
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.SIMS.StudentRegistration;

namespace DAV.Domain.Models
{
    public class UserAccount
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        // Foreign Key
        public int RoleId { get; set; }

        // Relationships
        public Role Role { get; set; }
        public StudentRegistration Student { get; set; }
        public Instructor Instructor { get; set; }
    }
}
