using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Client.Models.LMS.Report.LicenseReport
{
    public class AllLicenseRepParam
    {
        public DateTime? FromDate { get; set; }
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int? FromYear { get; set; }
        public int? LicenseTypeId { get; set; }
       // public RegistrationType? RegistrationType { get; set; }
        public string? UserName { get; set; }
    }
}
