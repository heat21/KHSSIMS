using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.LicenseReports
{
    public class NewLicenseReadModel
    {
		public string? CreatedBy { get; set; }
		public int? LicenseId { get; set; }
		public int? LicenseTypeId { get; set; }
        public string? LicenseType { get; set; }
        public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? PrintOn { get; set; } // Add this field
                                               // public DateTime? PrintDate { get; set; } // Add this property
        public RegistrationType RegistrationType { get; set; }

		

	}
}
