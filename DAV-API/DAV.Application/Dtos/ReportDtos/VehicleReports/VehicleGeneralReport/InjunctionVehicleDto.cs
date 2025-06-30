using DAV.Application.Dtos.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class InunctionVehicleDto
    {
	
		public DateTime? FromDate { get; set; }
		public DateTime? UpDate { get; set; }
		public int? UpDay { get; set; }
		public int? UpMonth { get; set; }
		public int? UpYear { get; set; }
		public int ?FromDay { get; set; }
		public int? FromMonth { get; set; }
		public int? FromYear { get; set; }
		
		public InjunctionStatus? InjunctionStatus { get; set; }
       // public  int UserId { get; set; }
        public  string ?UserName{ get; set; }


    }

}
