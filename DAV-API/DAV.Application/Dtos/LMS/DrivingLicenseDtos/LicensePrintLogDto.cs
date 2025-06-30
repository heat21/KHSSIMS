using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class LicensePrintLogDto
	{

		public Guid LicensePrintLogId { get; set; }
		public string NormalizedLicensePrintLogId { get; set; } = default!;

		public PrintableLicenseType PrintableLicenseType { get; set; }
		/// <summary>
		/// Reference to License or License Renewal depending on the the value of PrintableLicenseType
		/// </summary>
		public int LicenseId { get; set; }

		public DateTime PrintedOn { get; set; }
		public string PrintedBy { get; set; } = default!;

	}
}
