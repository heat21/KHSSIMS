using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class InflationAdjustment : Auditable
    {
        public int InflationAdjustmentId { get; set; }
        public decimal ServicePeriod { get; set; }
        public decimal InflationAdjustmentPoint { get; set; }
    }
}
