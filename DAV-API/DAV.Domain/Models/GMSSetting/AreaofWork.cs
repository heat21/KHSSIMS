using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMSSetting
{
    public class AreaofWork : Auditable
    {
        public int AreaofWorkId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string GarageAreaGeneralRoomStatus { get; set; }
        public int PointFrom100 { get; set; }
        public virtual InspectionInstitutionRegistration? Garage { get; set; }
    }
}
