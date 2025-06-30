namespace DAV.Domain.Models.LMS.ApplicantRegistration
{
    public class ApplicantSearchDto
    {
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? OldApplicantId { get; set; }
        public string? FullName { get; set; }

    }
}