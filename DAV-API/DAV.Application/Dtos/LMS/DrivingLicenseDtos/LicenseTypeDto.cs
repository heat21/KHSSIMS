using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos

{ 
    public class LicenseTypeDto:AuditableDto
    {


        public int LicenseTypeId { get; set; }
        public int MinAge { get; set; }
        public int? PreRequest { get; set; }
        public int Years { get; set; }
        public required string Name { get; set; }

        public int EducationLevelId { get; set; }


    }


}
