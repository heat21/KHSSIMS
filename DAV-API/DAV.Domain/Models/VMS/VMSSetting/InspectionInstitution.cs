using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class InspectionInstitution:Auditable
    {
        public int InspectionInstitutionId { get; set; }
        public required string Name { get; set; }
        public required string LocalName { get; set; }
        public required string PhysicalAddress { get; set; }
        public required string PhoneNumber { get; set; }
       
    }
}
