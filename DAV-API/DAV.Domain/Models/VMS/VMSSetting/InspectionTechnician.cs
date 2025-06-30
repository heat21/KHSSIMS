using DAV.Domain.Common;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class InspectionTechnician:Auditable
    {
        public int InspectionTechnicianId { get; set; }
        public required  string FullName { get; set; }
        public required  string FullNameLocal { get; set; }
       public Gender Gender { get; set; }
        public required string PhoneNumber { get; set; }
        public required string  Address { get; set; }
        public int InspectionInstitutionId { get; set; }
        public virtual required InspectionInstitution InspectionInstitution { get; set; }


    }
}
