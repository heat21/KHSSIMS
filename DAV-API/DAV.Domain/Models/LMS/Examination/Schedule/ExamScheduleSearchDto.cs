using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamScheduleSearchDto
    {

        public int? ApplicantId { get; set; }
        public int? ExamPlaceId { get; set; }
        public int? ExamShiftId { get; set; }
        public DateTime? ExamDate
        {
            get; set;

        }
    }
}
