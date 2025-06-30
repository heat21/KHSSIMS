using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.TMS
{
    public class EnumType
    {


        public enum WantedStatus
        {
            NotWanted,
            Wanted,
            WarrantIssued,//A warrant has been issued for the arrest of the driver.
            Apprehended,//The driver or vehicle has been apprehended by the authorities.
            Missing,
            Escapee,
            Stolen,
            ArmedAndDangerous,


        }

        public enum WantedReason
        {
            NotWanted,
            TrafficViolations,
            CriminalActivity,
            Other
        }
    }
}
