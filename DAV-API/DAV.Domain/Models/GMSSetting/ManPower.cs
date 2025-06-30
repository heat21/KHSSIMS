using DAV.Domain.Common;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMSSetting
{
    public class ManPower : Auditable
    {
        public int ManPowerId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string WorkPositionName { get; set; }
        public required string MainWorkRole { get; set; }
        public int Quantity { get; set; }
        public required string MinimumEducationLevelRequirement { get; set; }
        public required string Experience { get; set; }
        public int PointFrom100 { get; set; }
        public virtual InspectionInstitutionRegistration? Garage { get; set; }

    }
}

