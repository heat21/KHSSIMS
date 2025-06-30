using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class InflationAdjustmentDto
    {
        public int InflationAdjustmentId { get; set; }
        public decimal ServicePeriod { get; set; }
        public decimal InflationAdjustmentPoint { get; set; }
       

    }
}
