using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class NextQuestionDto
    {
        public int ExamDetailId { get; set; }
        public int QuestionId { get; set; }
        //public bool IsFirstQuestion { get; set; }
        //public bool IsLastQuestion { get; set; }
       /* public int ExamId { get; set; } */// Replace with actual exam identifier type
         // Replace with actual exam identifier type
        public int SelectedChoice { get; set; }
        //public string? Score { get; set; }
       // public string? originalQuestion { get; set; }


    }
}
