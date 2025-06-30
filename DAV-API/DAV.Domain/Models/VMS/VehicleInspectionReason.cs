using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS
{
    public class VehicleInspectionReason:Auditable
    {
        public int VehicleInspectionReasonId { get; set; }
        public int InspectionReasonCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
       // public int VehicleInspectionId { get; set; }
       // public virtual VehicleInspection VehicleInspection { get; set; }      
    }
}
