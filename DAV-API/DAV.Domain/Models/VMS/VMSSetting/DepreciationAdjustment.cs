using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class DepreciationAdjustment : Auditable
    {
        public int DepreciationAdjustmentId { get; set; } 
        public decimal ServicePeriod { get; set; }
        public decimal DepreciationAdjustmentPoint { get; set; }  
    }
}
