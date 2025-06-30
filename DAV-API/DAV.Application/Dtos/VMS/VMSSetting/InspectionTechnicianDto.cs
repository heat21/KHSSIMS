using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class InspectionTechnicianDto
    {
        public int InspectionTechnicianId { get; set; }
        public required string FullName { get; set; }
        public required string FullNameLocal { get; set; }
        public Gender Gender { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Address { get; set; }
        public int InspectionInstitutionId { get; set; }

    }
}