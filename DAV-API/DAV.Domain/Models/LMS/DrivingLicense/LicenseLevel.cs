using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
    public class LicenseLevel : Auditable
    {


        public int LicenseLevelId { get; set; }
        public required string Name { get; set; }
        public required string NameEnglish { get; set; }
        public string? Description { get; set; }

     //  public virtual ICollection<Applicant> Applicants
       
  
    }
}
