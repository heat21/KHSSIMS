using DAV.Client.Models.Settings;
using DAV.Domain.Models.LMS.ApplicantRegistration;

namespace DAV.Client.Models.LMS.DrivingLicese
{
    public class LicenseTransfer
    {
        public int ApplicantId { get; set; }
        public int LicenseId { get; set; }
        public string? FullNameLocal { get; set; }
        public string? PhoneNumber { get; set; }
        public BloodType Blood { get; set; }
        public Gender Gender { get; set; }
        public string? FullNameEnglish { get; set; }
        public string? LicenseNumber { get; set; }
        public string? ProfileImage { get; set; }
        public string? LicenseType { get; set; }
        public string? LicenseLevel { get; set; }
        public int Date { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirDate { get; set; }
        public int IssueDay { get; set; }
        public int IssueMonth { get; set; }
       
        public int IssueYear { get; set; }
        public int ExpirationDay { get; set; }
        public int ExpirationMonth { get; set; }
        public int ExpirationYear { get; set; }
        public string? Nationality { get; set; }
        public string? Region { get; set; }
        public string? Zone { get; set; }
        public string? Wereda { get; set; }
        public string? Kebele { get; set; }
        public string? HouseNumber { get; set; }
    }
}
