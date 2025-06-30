using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
    public class VehiclePriceEstimationReasonDto
    {
        public int VehiclePriceEstimationReasonId { get; set; }
        public string? PriceEstimationReason { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public int VehiclePriceEstimationId { get; set; }
    }
}
