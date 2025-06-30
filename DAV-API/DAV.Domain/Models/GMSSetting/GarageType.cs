using DAV.Domain.Common;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMSSetting
{
    public class GarageType : Auditable
    {
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string TypeofGarage { get; set; }
        public required string Category { get; set; }
        public virtual InspectionInstitutionRegistration? Garage { get; set; }

    }
}
