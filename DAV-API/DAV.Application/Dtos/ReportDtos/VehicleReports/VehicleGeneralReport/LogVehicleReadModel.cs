using DAV.Application.Dtos.VMS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class LogVehicleReadModel
    {
		public int GlobalOperationLogId { get; set; }
		[DisplayName("IP Address")]
		public string IpAddress { get; set; }
		public string? UserName { get; set; }
		public DateTime TimeAccessed { get; set; } = DateTime.Now;
		public string Type { get; set; }
		public string Status { get; set; }
		public string Description { get; set; }
        public string? MacAddress { get; set; }
        public Modules Module { get; set; }


	}
    public enum Modules
    {
        VehicleManagment,
        GarageManagment,
        TrafficManagment,
        LicenseManagment,
        Payment,
        Setting
        
    }
}
