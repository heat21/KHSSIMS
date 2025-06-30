using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamDetail : Auditable
    {
        public int ExamDetailId { get; set; }
        public int? UserAnswer { get; set; }// we can use this for the question which are Jumped and to revise the question using this proporty
        // Additional time useTimer Puase and start
        public required int CorrectAnswer { get; set; }

        public int ExamId { get; set; }	
		public virtual required Exam Exam { get; set; }
        public int QuestionId { get; set; }
        public required virtual Question Question { get; set; }
      
    }

}
