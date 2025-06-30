using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
    public class LicenseType
    {
        public int LicenseTypeId { get; set; }
        public int MinAge { get; set; }
        public int? PreRequest { get; set; }
        public int  Years { get; set; }
        public required string Name { get; set; }// local language
        public int EducationLevelId { get; set; }
    }
}
