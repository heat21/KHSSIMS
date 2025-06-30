using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto
{
    public class PlateNumberReadModelDto
    {
        public string FullPlateNumber { get; set; }
        
        public int VehicleRegistrationId { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ChasisNumber { get; set; }
        public string? EnginNumber { get; set; }
    }
}
