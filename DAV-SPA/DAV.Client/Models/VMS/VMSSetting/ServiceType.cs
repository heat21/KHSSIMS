

namespace DAV.Client.Models.VMS.VMSSetting
{
    public class ServiceType
    {
        public int ServiceTypeId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public decimal Point { get; set; }
        public int CapacityUnit { get; set; }
        public int MinCapacity { get; set; }
        public int MaxCapacity { get; set; }
        public int VehicleTypeId { get; set; }
        public virtual VehicleType? VehicleType { get; set; }

    }
}
