using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
	public class OwnerReportDto
	{
        public string ?Name { get; set; }
        public string ?Region { get; set; }
        public string ?Zone { get; set; }
        public string ?Wereda { get; set; }
        public string ?Kebele { get; set; }
        public string ?HouseNumber { get; set; }
        public string ?Phone { get; set; }
        public string? UserName { get; set; }
        public bool? OwnerStatus { get; set; }
        public int ? vehicleId { get; set; }
    public int ? certificateid { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBY { get; set; }

    }
}
