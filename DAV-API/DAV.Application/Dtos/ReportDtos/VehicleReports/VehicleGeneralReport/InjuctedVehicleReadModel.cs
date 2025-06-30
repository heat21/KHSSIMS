using DAV.Application.Dtos.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class InjuctedVehicleReadModel
    {
		public string CreatedBy { get; set; }
		public int VehicleId { get; set; }
		public DateTime CreatedDate { get; set; }
        public InjunctionStatus InjunctionStatus { get; set; }
       public string? InjunctionLetter { get; set; }
       public string? InjunctionLiftedLetter { get; set; }
		

	}
}
