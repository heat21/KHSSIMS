using DAV.Client.Models.Settings;

namespace DAV.Client.Models.SIMS.Assessment
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public required string FirstName { get; set; }
        public required string MiddleName { get; set; }
        public required string LastName { get; set; }
        public Gender Gender { get; set; }
        public required DateTime DateOfBirth { get; set; }
        //public string? NationalId { get; set; }

        // Contact Information
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();

    }
}
