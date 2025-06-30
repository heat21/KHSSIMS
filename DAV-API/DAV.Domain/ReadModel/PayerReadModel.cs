using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.ReadModel
{
	public class PayerReadModel
	{
		public string? Name { get; set; }
		public string? LicenseGrade { get; set; }
		public string? Region { get; set; }
		public string? Zone { get; set; }
		public string? Wereda { get; set; }
		public string? Kebele { get; set; }
		public string? HouseNumber { get; set; }
		public string? Email { get; set; }
		public string? PhoneNumber { get; set; }

		public string? TIN { get; set; }
		public string? GarageType { get; set; } // only for Garage related payments
		public string? IssuedLicenseType { get; set; } // only for Training Center related payments
	}
}
