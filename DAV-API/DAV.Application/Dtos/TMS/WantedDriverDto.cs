
using DAV.Domain.Common;
using DAV.Domain.Models.TMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.TMS.EnumType;

namespace DAV.Application.Dtos.TMS
{
	public class WantedDriverDto
    {
		public int WantedDriverId { get; set; }
		public required string LicenseNumber { get; set; }

		public WantedStatus WantedStatus { get; set; }
		public WantedReason WantedReason { get; set; }
		public string? Description { get; set; }
	}
}

