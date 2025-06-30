using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport.EnspectionVehiclerepDto
{
    public class ByServiceTypeReportParamDto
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
        public string? MajorCode { get; set; }
        public float? LoadAmount { get; set; }
        public float? ToLoadAmount { get; set; }
        public float? LoadSize { get; set; }
        public float? ToLoadSize { get; set; }

        public string? ServiceType { get; set; }
        //public int VehicleInspectionReasonId { get; set; }
    }
}
