using System.Security.AccessControl;

namespace DAV.Client.Models.LMS.DrivingLicese
{
    public class LicenseLevel
    {


        public int LicenseLevelId { get; set; }
        public required string Name { get; set; }
        public required string NameEnglish { get; set; }
        public string? Description { get; set; }
    }
}
