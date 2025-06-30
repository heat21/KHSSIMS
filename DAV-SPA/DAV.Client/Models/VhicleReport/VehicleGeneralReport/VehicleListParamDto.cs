using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
	public class VehicleListParamDto
	{
        public string Zone { get; set; }
        public int  FromDay { get; set; }
        public int  FromMonth { get; set; }
        public int FromYear{ get; set; }
        public int DayTo { get; set; }
        public int  MonthTo { get; set; }
        public int  YearTo { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
      
    }
}
