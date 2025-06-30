using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto
{
   public class OneApplicantScheduleDto
    {
        public int ApplicantId { get; set; }
        public int TrainingCenerId { get; set; }
        public string ? FullName { get; set; }
        public int  LicenseTypeId { get; set; }
        public ExamType ExamType { get; set; }
        public int  LicenseLevelId { get; set; }
        public int  ExamSchedulId { get; set; }
        public int  ExamShiftId { get; set; }
    }
}
