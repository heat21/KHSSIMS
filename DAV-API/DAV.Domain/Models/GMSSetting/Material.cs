using DAV.Domain.Common;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMSSetting
{
    public class Material:Auditable
    {
        public int MaterialId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string ListofMaterial { get; set; }
        public int Quantity { get; set; }
        public int PointFrom100 { get; set; }
        public virtual InspectionInstitutionRegistration? Garage { get; set; }

    }
}
