using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination.Schedule
{
    public class ExamShift:Auditable
    {
        public int ExamShiftId { get; set; }
       public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public required string Name { get; set; }
    }
}
