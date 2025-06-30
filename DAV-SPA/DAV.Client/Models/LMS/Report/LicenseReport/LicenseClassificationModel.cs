namespace DAV.Client.Models.LMS.Report.LicenseReport
{
    public class LicenseClassificationModel
    {
        public string Type { get; set; } // LicenseType Name
        public string Level { get; set; } // LicenseLevel Name (or "N/A" for null)
        public int Count { get; set; } // Count of licenses
    }
}