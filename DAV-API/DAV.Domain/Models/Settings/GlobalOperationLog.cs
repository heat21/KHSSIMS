using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS
{
    public class GlobalOperationLog : Auditable
    {
        public int GlobalOperationLogId { get; set; }
        [DisplayName("IP Address")]
        public string IpAddress { get; set; } = string.Empty;
        [DisplayName("Mac Address")]
        public string? MacAddress { get; set; }
        public string UserName { get; set; } = string.Empty!;
        public DateTime TimeAccessed { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty!;
        public string Description { get; set; } = string.Empty!;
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