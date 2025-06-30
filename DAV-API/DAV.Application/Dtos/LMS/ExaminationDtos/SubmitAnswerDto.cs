using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamAnswerDto
    {
        public int ExamDetailId { get; set; }
        public int? UserAnswer { get; set; }
    }
}

