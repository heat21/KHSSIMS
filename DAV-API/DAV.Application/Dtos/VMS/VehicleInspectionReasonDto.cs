using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
	public class VehicleInspectionReasonDto
	{
		public int VehicleInspectionReasonId { get; set; }
		public int InspectionReasonCode { get; set; }
		public string? Description { get; set; }
		public string? LocalLanguageDescription { get; set; }
		//public int VehicleInspectionId { get; set; }
	}
}
