using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Client.Models.LMS.Report.LicenseReport
{
    public class AllLicenseReadModel
    {
        public string? CreatedBy { get; set; }
        public int? LicenseId { get; set; }
        public int? LicenseTypeId { get; set; }
        public string? LicenseType { get; set; }
      //  public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        // public DateTime? PrintOn { get; set; } // Add this field
        // public DateTime? PrintDate { get; set; } // Add this property
        public RegistrationType? RegistrationType { get; set; }

    }
}
