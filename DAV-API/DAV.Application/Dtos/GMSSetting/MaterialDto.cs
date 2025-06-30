using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.GMS
{
    public class MaterialDto
    {
        public int MaterialId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string ListofMaterial { get; set; }
        public int Quantity { get; set; }
        public int PointFrom100 { get; set; }

    }
}
