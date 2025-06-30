using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.LicenseReport
{
    public class LicenseRenewalReadModel
    {
        public string? CreatedBy { get; set; }
        public int? LicenseId { get; set; }
  
        public int? LicenseTypeId { get; set; }
        public string? LicenseType { get; set; }
        public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public RegistrationType RegistrationType { get; set; }
        public RenewalReason? Reason { get; set; }
    }
}
