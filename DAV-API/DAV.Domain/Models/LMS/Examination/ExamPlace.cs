using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamPlace
    {
        public int ExamPlaceId { get; set; }
        public required string Place { get; set; }
    }
}
