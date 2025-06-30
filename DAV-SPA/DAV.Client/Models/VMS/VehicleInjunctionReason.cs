using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{ 
    public class VehicleInjunctionReason
    {
        public int VehicleInjunctionReasonId { get; set; }
        public int InjunctionReasonCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set;  }

    }
}
