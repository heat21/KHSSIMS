using DAV.Client.Models.LMS.ApplicantRegistration;

namespace DAV.Client.Models.LMS.Examination
{
    public class ApplicantProfile
    {
        public int ApplicantId { get; set; }
        public Language Language { get; set; }
        public string? FullName { get; set; }
        public string? ApplicantPhoto { get; set; }
        public string LicenseType { get; set; }
        public int TimeDurationInMinute { get; set; }
        public ThoeryExamType ThoeryExamType { get; set; }
    }
}
