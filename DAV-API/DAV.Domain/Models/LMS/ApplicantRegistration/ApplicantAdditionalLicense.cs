using DAV.Domain.Common;

namespace DAV.Client.Models.LMS.ApplicantRegistration
{
    public class ApplicantAdditionalLicense : Auditable
    {
        public int  ApplicantAdditionalLicenseId { get; set; }
        public int ApplicantId { get; set; }
        public int LicenseTypeId { get; set; }
    }
}
