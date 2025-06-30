namespace DAV.Client.Models.TMS
{
    public class WantedVehicle
    {
        public int WantedVehicleId { get; set; }
        public required string PlateNumber { get; set; }
        public required string VehicleType { get; set; }
        public WantedStatus WantedStatus { get; set; }
        public WantedReason WantedReason { get; set; }
        public string? Description { get; set; }
    }
}
