
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.TMS.EnumType;
  namespace DAV.Application.Dtos.TMS
    {
        public class WantedVehicleDto
        {
            public int WantedVehicleId { get; set; }
            public string? PlateNumber { get; set; }
            public string VehicleType { get; set; }
            public WantedStatus WantedStatus { get; set; }
            public WantedReason WantedReason { get; set; }
            public string? Description { get; set; }
        }
    }



