using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamCodeDto
    {
        public int ExamCodeId { get; set; }
        public required string Code1 { get; set; }
        public required string Code2 { get; set; }
        public bool IsExpired { get; set; }
    }
}
