using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ApplicantRegistrationDtos
{
    public class ApplicantAdditionalLicenseDto:AuditableDto
    {
		public int ApplicantAdditionalLicenseId { get; set; }
		public int LicenseTypeId { get; set; }
		public int ApplicantId { get; set; }
	}
}
