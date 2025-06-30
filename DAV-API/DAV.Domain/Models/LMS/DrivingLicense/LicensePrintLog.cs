using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
	public class LicensePrintLog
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
