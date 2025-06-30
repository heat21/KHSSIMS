using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
	public class VehicleRegistrationSearchDto
	{
		public int? VehicleRegistrationId { get; set; }
		public string? ChassisNumber { get; set; }
		public  string? EngineNumber { get; set; }
		public DateTime? EntryDate { get; set; }
		public DateTime? InspectionDate { get; set; }
        public string? FristName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? KebeleName { get; set; }
		public string? FullPlateNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? CreatedBY { get; set; }
        public string? FullName { get; set; }
        public string? MajorCode { get; set; }
        public string? PhoneNumber { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000000;
        public string? OldPlateNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        // Add other search parameters as needed
    }
}