using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS
{
    public class VehiclePriceEstimationReason : Auditable
    {
        public int VehiclePriceEstimationReasonId { get; set; }
        public string? PriceEstimationReason { get; set; }
        public string?  Description { get; set; }
        public string? LocalLanguageDescription { get; set; }


    }
}
