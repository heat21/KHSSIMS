using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class InspectionInstitutionDto
    {
        public int InspectionInstitutionId { get; set; }
        public required string Name { get; set; }
        public required string LocalName { get; set; }
        public required string PhysicalAddress { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
