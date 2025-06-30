using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class VehiclePlateCategory:Auditable
    {
        public int VehiclePlateCategoryId { get; set; }
        public required string VehiclePlateCategoryCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }   
    }
}
