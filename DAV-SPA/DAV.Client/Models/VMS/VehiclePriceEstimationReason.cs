using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
    public class VehiclePriceEstimationReason 
    {
        public int VehiclePriceEstimationReasonId { get; set; }
        public string? PriceEstimationReason { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }

    }
}
