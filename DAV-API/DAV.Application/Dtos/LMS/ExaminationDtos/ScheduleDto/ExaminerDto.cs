using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto
{
    public class ExaminerDto
    {
        public int ExaminerId { get; set; }
       
        public required string Name { get; set; }
        public required string NameEnglish { get; set; }
    }
}
