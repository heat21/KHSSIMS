using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class ServiceType:Auditable
    {
        public int ServiceTypeId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public decimal Point { get; set; }
        public int CapacityUnit { get; set; }
        public int MinCapacity { get; set; }
        public int MaxCapacity { get; set; }

        public int VehicleTypeId { get; set; }
        public virtual VehicleType VehicleType { get; set; }

    }
}
