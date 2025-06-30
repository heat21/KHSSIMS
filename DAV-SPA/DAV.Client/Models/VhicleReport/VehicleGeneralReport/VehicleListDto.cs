using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
	public class VehicleListDto
	{
        public string ? PlateNumber { get; set; }
        public string ? OwnerAddress { get; set; }
       
        public string ? ChasisNumber { get; set; }
        public string ? MotorNumber { get; set; }
        public string ? ServerPerson { get; set; }
        public string ? Injunction { get; set; }
        public string ? TaxiStatus { get; set; }
    }
}
