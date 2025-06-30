using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination.Schedule
{
    public class Examiner : Auditable
    {
        public int ExaminerId { get; set; }

        public required string Name { get; set; }
        public required string NameEnglish { get; set; }
     

    }
}
