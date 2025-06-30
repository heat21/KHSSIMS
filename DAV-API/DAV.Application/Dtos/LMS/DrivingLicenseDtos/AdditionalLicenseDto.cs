using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class AdditionalLicenseDto:AuditableDto
    {
        public int AdditionalLicenseId { get; set; }
        public int LicenseId { get; set; }
        public int LicenseTypeId { get; set; }
        //public DateTime IssueDate { get; set; } = DateTime.Today;
        //public int IssueDay { get; set; }
        //public int IssueMonth { get; set; }
        //public int IssueYear { get; set; }
        //public int ExpirationDay { get; set; }
        //public int ExpirationMonth { get; set; }
        //public int ExpirationYear { get; set; }

        //public DateTime? ExpirationDate { get; set; }
    }
}
