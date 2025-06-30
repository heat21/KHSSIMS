using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAV.Application.Dtos.GMS
{
    public class GarageTypeDto
    {
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string TypeofGarage { get; set; }
        public required string Category{ get; set; }
    }
}
