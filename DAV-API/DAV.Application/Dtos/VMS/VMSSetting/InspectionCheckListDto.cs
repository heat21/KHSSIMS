using DAV.Domain.Common;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class InspectionCheckListDto
    {
        public int InspectionCheckListId { get; set; }
        public decimal RollNumber { get; set; }
        public required string InspectionList { get; set; }
        public string? InspectionResultDescription { get; set; }
		public string? InspectionResultLocalLanguageDescription { get; set; }

		public bool IsChecked { get; set; }
        // public int VehicleInspectionId { get; set; }
        //public virtual required VehicleInspection VehicleInspection { get; set; }

    }
}
