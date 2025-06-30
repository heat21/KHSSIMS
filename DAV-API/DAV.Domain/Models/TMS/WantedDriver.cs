using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.TMS;
using static DAV.Domain.Models.TMS.EnumType;

namespace DAV.Domain.Models.TMS
{
    public class WantedDriver:Auditable
    {
        public int WantedDriverId { get; set; }
        public required string LicenseNumber { get; set; }

        public WantedStatus WantedStatus { get; set; }
        public WantedReason WantedReason { get; set; }
        public string? Description { get; set; }
    }
}
