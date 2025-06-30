

namespace DAV.Client.Models.VMS.VMSSetting
{
    public class GlobalOperationLog 
    {
        public int GlobalOperationLogId { get; set; }
        public string? MacAddress { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime TimeAccessed { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Modules Module { get; set; }
        public string? Level { get; set; } // Error, Warning, Info

    }
    public enum Modules
    {
        VehicleManagment,
        GarageManagment,
        TrafficManagment,
        LicenseManagment,
        Payment,
        Setting
    }
}