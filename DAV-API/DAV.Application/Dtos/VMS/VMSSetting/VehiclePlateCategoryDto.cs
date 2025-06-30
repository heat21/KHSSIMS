using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class VehiclePlateCategoryDto
    {
        public int VehiclePlateCategoryId { get; set; }
        public required string VehiclePlateCategoryCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
