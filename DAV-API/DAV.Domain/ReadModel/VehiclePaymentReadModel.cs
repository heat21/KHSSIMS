using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.ReadModel
{
	public class VehiclePaymentReadModel
	{
        public string? PlateNumber { get; set; }
        public string? OwnershipCertificateNumber { get; set; }
		public  string? ChassisNumber { get; set; }
		public  string? EngineNumber { get; set; }
		public  string? ServiceNumber { get; set; }
	}
}
