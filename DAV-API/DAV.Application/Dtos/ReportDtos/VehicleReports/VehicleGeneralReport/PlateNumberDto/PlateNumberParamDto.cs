using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.PlateNumberDto
{
    public class PlateNumberParamDto
    {
		public DateTime? FromDate { get; set; }
		public DateTime? UpToDate { get; set; }
		public int? FromDay { get; set; }
		public int? FromMonth { get; set; }
		public int? FromYear { get; set; }
		public int? UpToDay { get; set; }
		public int? UpToMonth { get; set; }
		public int? UpToYear { get; set; }
        public string? UserName { get; set; }
        public string? ModifiedBY { get; set; }
        public string? allowerdlicense { get; set; }

        //public int VehicleInspectionReasonId { get; set; }
    }
}
