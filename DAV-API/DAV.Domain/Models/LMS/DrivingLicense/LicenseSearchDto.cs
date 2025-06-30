namespace DAV.Domain.Models.LMS.DrivingLicense
{
    public class LicenseSearchDto
    {
        public int LicenseId { get; set; }
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? OldLicenseNumber { get; set; }
        public string? FullName { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000000;
    }
}