using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class DepreciationAdjustmentDto
    {
        public int DepreciationAdjustmentId { get; set; }
        public decimal ServicePeriod { get; set; }
        public decimal DepreciationAdjustmentPoint { get; set; }
    }
}
