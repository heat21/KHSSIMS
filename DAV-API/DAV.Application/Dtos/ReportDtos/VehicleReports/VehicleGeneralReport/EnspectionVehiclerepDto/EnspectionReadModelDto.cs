using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto
{
    public class EnspectionReadModelDto
    {
        public string NewPlateAssigned { get; set; }
        public string CodeChange { get; set; }
        public string PlateChange { get; set; }
        public string EngineChange { get; set; }
        public string BodyChange { get; set; }
        public string VehicleInspectionReason { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
