using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
    public class VehicleInspectionReason
    {
        public int VehicleInspectionReasonId { get; set; }
        public int InspectionReasonCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
