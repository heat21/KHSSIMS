using DAV.Domain.Common;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.TMS.EnumType;

namespace DAV.Domain.Models.TMS
{
    public class WantedVehicle:Auditable
    {
        public int WantedVehicleId { get; set; }
        public string? PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public WantedStatus WantedStatus { get; set; }
        public WantedReason WantedReason { get; set; }
        public string? Description { get; set; }
    }
    //public enum WantedStatus
    //{
    //    NotWanted,
    //    Wanted,
    //    WarrantIssued,//A warrant has been issued for the arrest of the driver.
    //    Apprehended,//The driver or vehicle has been apprehended by the authorities.
    //    Missing,
    //    Escapee,
    //    Stolen,
    //    ArmedAndDangerous,


    //}

    //public enum WantedReason
    //{
    //    NotWanted,
    //    TrafficViolations,
    //    CriminalActivity,
    //    Other
    //}

}
