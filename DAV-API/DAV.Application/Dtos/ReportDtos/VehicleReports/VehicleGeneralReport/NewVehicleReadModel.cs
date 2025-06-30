using DAV.Application.Dtos.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class NewVehicleReadModel
    {
		public string? CreatedBy { get; set; }
		public int? VehicleId { get; set; }
		public DateTime? CreatedDate { get; set; }
        public VehicleSourceType? VehicleSourceType { get; set; }
        public string? ChasisNumber { get; set; }
		public string? EnginNumber { get; set; }
		public string? allowedlicense { get; set; }
		

	}
}
