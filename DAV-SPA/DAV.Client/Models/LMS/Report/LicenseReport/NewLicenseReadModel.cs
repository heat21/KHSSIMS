
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Client.Models.LMS.Report.LicenseReport
{
    public class NewLicenseReadModel
    {
        public string? CreatedBy { get; set; }
        public int? LicenseId { get; set; }
        public int? LicenseType { get; set; }
        public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public RegistrationType RegistrationType { get; set; }



    }
}
