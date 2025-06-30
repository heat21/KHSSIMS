using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
	public class  ExamScheduleDto:AuditableDto
    {

		public int ExamScheduleId { get; set; }
        public int ExaminerId { get; set; }
        //public required string ExamPlace { get; set; }
        public required int ExamDay { get; set; }
        public required int ExamMonth { get; set; }
        public required int ExamYear { get; set; }
        public int ExamPlaceId { get; set; }
        public int? ExaminerTwoId { get; set; }
        public required DateTime ExamDate { get; set; }
		public TimeOnly? StartTime { get; set; }
		public TimeOnly? EndTime { get; set; }
		public ExamType ExamType { get; set; }
        public int ExamShiftId { get; set; }
       // public virtual required ExamShift ExamShift { get; set; }


    }
}
