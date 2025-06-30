using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto
{
    public class ServiceReadModelDto
    {
      
      
        public DateTime? CreatedDate { get; set; }
        public string? Loadgreater11seat { get; set; }
        public string? DryLoadabove10Kg { get; set; }
        public string? MotroCycle { get; set; }
        public string? Loadglessthan12seat { get; set; }
        public string? DryLoadbelow11Kg { get; set; }
        public string? AuthoMobile { get; set; }
        public string? Umbulance { get; set; }
        public string? UniquePuller { get; set; }
        public string? Puller { get; set; }
        public string? LiquidPuller { get; set; }
        public string? Bajaj { get; set; }
        public string? other { get; set; }
        public string? With3legDary { get; set; }
        public string? DoubleService { get; set; }
        public string? Servicetype { get; set; }
        public string? UserName { get; set; }

    }
}
