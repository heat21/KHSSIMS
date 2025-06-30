using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class PlateSizeDto
    {
        public int PlateSizeId { get; set; }
        public decimal PlateWidth { get; set; }
        public decimal PlateHeight { get; set; }
        public string? PlateDescription { get; set; }
    }
}
